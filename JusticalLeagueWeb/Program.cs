using JusticalLeagueWeb.Components;
using JusticalLeagueWeb.Data;
using JusticalLeagueWeb.Models;
using JusticalLeagueWeb.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

var dataProtectionKeyDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys");
Directory.CreateDirectory(dataProtectionKeyDirectory);
if (!OperatingSystem.IsWindows())
{
    File.SetUnixFileMode(dataProtectionKeyDirectory, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
}

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("The DefaultConnection connection string is missing.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireDigit = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredUniqueChars = 1;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/login";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization();
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "JusticeLeague.Antiforgery";
});
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient<DocumentReviewService>();
builder.Services.AddDataProtection()
    .SetApplicationName("JusticeLeague")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeyDirectory));
builder.Services.AddScoped<DocumentReviewStorageService>();
builder.Services.AddScoped<AssistanceRequestAttachmentStorageService>();

var app = builder.Build();

app.MapGet("/admin/lawyers/{profileId:int}/verification-document", async (
    int profileId,
    IWebHostEnvironment environment,
    ApplicationDbContext dbContext) =>
{
    var profile = await dbContext.LawyerProfiles.FindAsync(profileId);
    if (profile is null || string.IsNullOrWhiteSpace(profile.VerificationDocumentPath))
    {
        return Results.NotFound();
    }

    var storedName = profile.VerificationDocumentPath;
    var safeName = Path.GetFileName(storedName);
    var extension = Path.GetExtension(safeName).ToLowerInvariant();
    var contentType = extension switch
    {
        ".pdf" => "application/pdf",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        _ => null
    };

    if (safeName != storedName || contentType is null)
    {
        return Results.NotFound();
    }

    var path = Path.Combine(environment.ContentRootPath, "App_Data", "LawyerVerificationDocuments", safeName);
    if (!File.Exists(path))
    {
        return Results.NotFound();
    }

    return Results.File(path, contentType, profile.VerificationDocumentFileName ?? safeName);
}).RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin));

app.MapGet("/document-review/{reviewId:int}/download", async (
    int reviewId,
    HttpContext context,
    DocumentReviewStorageService storage) =>
{
    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrWhiteSpace(userId))
    {
        return Results.NotFound();
    }

    var document = await storage.GetDocumentAsync(reviewId, userId);
    return document is null
        ? Results.NotFound()
        : Results.File(document.Contents, document.ContentType, document.FileName);
}).RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Victim, ApplicationRoles.Family));

    if (app.Environment.IsDevelopment())
    {
        var fictionalTestDocuments = new HashSet<string>(StringComparer.Ordinal)
        {
            "01-fictional-family-assistance-request.pdf",
            "02-fictional-supporting-evidence.pdf",
            "03-fictional-identity-sample.pdf",
            "04-fictional-lawyer-profile.pdf",
            "05-fictional-lawyer-enrollment-sample.pdf"
        };

        app.MapGet("/dev/test-documents/{fileName}", (string fileName, IWebHostEnvironment environment) =>
        {
            if (!fictionalTestDocuments.Contains(fileName))
            {
                return Results.NotFound();
            }

            var path = Path.Combine(environment.ContentRootPath, "App_Data", "TestDocuments", fileName);
            return File.Exists(path)
                ? Results.File(path, "application/pdf", fileName)
                : Results.NotFound();
        }).RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Victim, ApplicationRoles.Family, ApplicationRoles.Lawyer));
    }

app.MapGet("/assistance-requests/attachments/{attachmentId:int}/download", async (
    int attachmentId,
    HttpContext context,
    AssistanceRequestAttachmentStorageService storage) =>
{
    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrWhiteSpace(userId))
    {
        return Results.NotFound();
    }

    var administrator = context.User.IsInRole(ApplicationRoles.Admin);
    var attachment = await storage.GetAsync(attachmentId, userId, administrator);
    return attachment is null
        ? Results.NotFound()
        : Results.File(attachment.Contents, attachment.ContentType, attachment.FileName);
})
.RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Victim, ApplicationRoles.Family, ApplicationRoles.Admin));

app.MapPost("/account/register", async (
    HttpContext context,
    IAntiforgery antiforgery,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext dbContext) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(context);
    }
    catch (AntiforgeryValidationException)
    {
        return Results.BadRequest();
    }

    var form = await context.Request.ReadFormAsync();
    var role = form["Role"].ToString();
    var fullName = form["FullName"].ToString().Trim();
    var email = form["Email"].ToString().Trim();
    var password = form["Password"].ToString();
    var confirmPassword = form["ConfirmPassword"].ToString();

    if (role is not (ApplicationRoles.Victim or ApplicationRoles.Family or ApplicationRoles.Lawyer))
    {
        return Results.Redirect("/register?error=invalid-role");
    }

    if (string.IsNullOrWhiteSpace(fullName) || !System.Net.Mail.MailAddress.TryCreate(email, out _))
    {
        return Results.Redirect("/register?error=invalid-details");
    }

    if (password.Length < 8 || password != confirmPassword)
    {
        return Results.Redirect("/register?error=invalid-password");
    }

    if (await userManager.FindByEmailAsync(email) is not null)
    {
        return Results.Redirect("/register?error=email-exists");
    }

    var user = new ApplicationUser
    {
        UserName = email,
        Email = email,
        FullName = fullName,
        EmailConfirmed = true
    };

    var createResult = await userManager.CreateAsync(user, password);
    if (!createResult.Succeeded)
    {
        var errorCodes = createResult.Errors.Select(error => error.Code).ToArray();

        if (errorCodes.Any(code => code.StartsWith("Password", StringComparison.Ordinal)))
        {
            return Results.Redirect("/register?error=password-policy");
        }

        if (errorCodes.Any(code => code is "DuplicateEmail" or "DuplicateUserName"))
        {
            return Results.Redirect("/register?error=email-exists");
        }

        if (errorCodes.Any(code => code is "InvalidEmail" or "InvalidUserName"))
        {
            return Results.Redirect("/register?error=invalid-details");
        }

        return Results.Redirect("/register?error=registration-failed");
    }

    var roleResult = await userManager.AddToRoleAsync(user, role);
    if (!roleResult.Succeeded)
    {
        await userManager.DeleteAsync(user);
        return Results.Redirect("/register?error=role-assignment-failed");
    }

    await signInManager.SignInAsync(user, isPersistent: true);
    if (role == ApplicationRoles.Lawyer)
    {
        var hasProfile = await dbContext.LawyerProfiles.AnyAsync(profile => profile.UserId == user.Id);
        return Results.Redirect(hasProfile ? "/lawyer-dashboard" : "/lawyer-profile");
    }

    if (role == ApplicationRoles.Admin)
    {
        return Results.Redirect("/admin");
    }

    var hasVictimProfile = await dbContext.VictimProfiles.AnyAsync(profile => profile.UserId == user.Id);
    if (!hasVictimProfile)
    {
        return Results.Redirect("/victim-profile");
    }

    return Results.Redirect("/victim-dashboard");
});

app.MapPost("/account/logout", async (
    HttpContext context,
    IAntiforgery antiforgery,
    SignInManager<ApplicationUser> signInManager) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(context);
    }
    catch (AntiforgeryValidationException)
    {
        return Results.BadRequest();
    }

    await signInManager.SignOutAsync();
    return Results.Redirect("/");
}).RequireAuthorization();

app.MapPost("/account/login", async (
    HttpContext context,
    IAntiforgery antiforgery,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext dbContext) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(context);
    }
    catch (AntiforgeryValidationException)
    {
        return Results.BadRequest();
    }

    var form = await context.Request.ReadFormAsync();
    var email = form["Email"].ToString().Trim();
    var password = form["Password"].ToString();
    var result = await signInManager.PasswordSignInAsync(
        email,
        password,
        isPersistent: true,
        lockoutOnFailure: true);

    if (!result.Succeeded)
    {
        var error = result.IsLockedOut ? "locked-out" : "invalid-credentials";
        return Results.Redirect($"/login?error={error}");
    }

    var user = await userManager.FindByEmailAsync(email);
    var roles = user is null ? [] : await userManager.GetRolesAsync(user);
    var role = roles.FirstOrDefault() ?? ApplicationRoles.Victim;

    if (user is not null && role == ApplicationRoles.Lawyer)
    {
        var hasProfile = await dbContext.LawyerProfiles.AnyAsync(profile => profile.UserId == user.Id);
        return Results.Redirect(hasProfile ? "/lawyer-dashboard" : "/lawyer-profile");
    }

    if (user is not null && role == ApplicationRoles.Admin)
    {
        return Results.Redirect("/admin");
    }

    if (user is not null && (role == ApplicationRoles.Victim || role == ApplicationRoles.Family))
    {
        var hasVictimProfile = await dbContext.VictimProfiles.AnyAsync(profile => profile.UserId == user.Id);
        return Results.Redirect(hasVictimProfile ? "/victim-dashboard" : "/victim-profile");
    }

    return Results.Redirect("/victim-dashboard");
});

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

await IdentityRoleSeeder.SeedAsync(app.Services);
if (app.Environment.IsDevelopment())
{
    await DemoDataSeeder.SeedAsync(app.Services);
}

// Configure the HTTP request pipeline.
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

    if (context.Request.Path.StartsWithSegments("/document-review", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Headers.CacheControl = "no-store";
        context.Response.Headers.Pragma = "no-cache";
    }

    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
