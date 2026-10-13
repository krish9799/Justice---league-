using JusticalLeagueWeb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JusticalLeagueWeb.Data;

public static class DemoDataSeeder
{
    public const string DemoLawyerEmail = "demo.lawyer@justiceleague.local";
    public const string DemoLawyerPassword = "DemoLawyer123!";
    public const string DemoAdminEmail = "demo.admin@justiceleague.local";
    public const string DemoAdminPassword = "AdminDemo123!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var demoAdmin = await userManager.FindByEmailAsync(DemoAdminEmail);
        if (demoAdmin is null)
        {
            demoAdmin = new ApplicationUser
            {
                UserName = DemoAdminEmail,
                Email = DemoAdminEmail,
                FullName = "Justice League Admin",
                EmailConfirmed = true
            };

            var adminCreateResult = await userManager.CreateAsync(demoAdmin, DemoAdminPassword);
            if (!adminCreateResult.Succeeded)
            {
                var errors = string.Join("; ", adminCreateResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not create demo admin account: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(demoAdmin, ApplicationRoles.Admin))
        {
            var adminRoleResult = await userManager.AddToRoleAsync(demoAdmin, ApplicationRoles.Admin);
            if (!adminRoleResult.Succeeded)
            {
                var errors = string.Join("; ", adminRoleResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not assign demo admin role: {errors}");
            }
        }

        var demoUser = await userManager.FindByEmailAsync(DemoLawyerEmail);
        if (demoUser is null)
        {
            demoUser = new ApplicationUser
            {
                UserName = DemoLawyerEmail,
                Email = DemoLawyerEmail,
                FullName = "Aarav Sharma",
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(demoUser, DemoLawyerPassword);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not create demo lawyer account: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(demoUser, ApplicationRoles.Lawyer))
        {
            var roleResult = await userManager.AddToRoleAsync(demoUser, ApplicationRoles.Lawyer);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join("; ", roleResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not assign demo lawyer role: {errors}");
            }
        }

        var existingProfile = await dbContext.LawyerProfiles
            .SingleOrDefaultAsync(profile => profile.UserId == demoUser.Id);

        if (existingProfile is not null)
        {
            return;
        }

        var demoProfile = new LawyerProfile
        {
            UserId = demoUser.Id,
            FullName = demoUser.FullName,
            BarCouncilEnrollmentNumber = "MH-2024-78421",
            StateBarCouncil = "Maharashtra Bar Council",
            Qualifications = "LL.M. in Human Rights Law, B.A. LL.B.",
            Specialization = "Family Law and Legal Advocacy",
            YearsOfExperience = 12,
            Languages = "English, Hindi, Marathi",
            Location = "Mumbai, Maharashtra",
            ConsultationFee = 1500m,
            OffersFreeAssistance = true,
            VerificationStatus = LawyerVerificationStatus.Verified,
            CreatedAt = DateTime.UtcNow,
            VerificationDocumentFileName = "demo-lawyer-verification.pdf"
        };

        dbContext.LawyerProfiles.Add(demoProfile);
        await dbContext.SaveChangesAsync();
    }
}
