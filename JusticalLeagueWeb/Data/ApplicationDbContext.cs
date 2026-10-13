using JusticalLeagueWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JusticalLeagueWeb.Data;

public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<LawyerProfile> LawyerProfiles => Set<LawyerProfile>();
    public DbSet<VictimProfile> VictimProfiles => Set<VictimProfile>();
    public DbSet<AssistanceRequest> AssistanceRequests => Set<AssistanceRequest>();
    public DbSet<DocumentReviewRecord> DocumentReviewRecords => Set<DocumentReviewRecord>();
    public DbSet<AssistanceRequestAttachment> AssistanceRequestAttachments => Set<AssistanceRequestAttachment>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LawyerProfile>()
            .HasIndex(profile => profile.UserId)
            .IsUnique();

        modelBuilder.Entity<AssistanceRequest>()
            .HasIndex(request => new { request.UserId, request.CreatedAt });

        modelBuilder.Entity<DocumentReviewRecord>()
            .HasIndex(review => new { review.UserId, review.CreatedAt });

        modelBuilder.Entity<AssistanceRequestAttachment>()
            .HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(attachment => attachment.AssistanceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AssistanceRequestAttachment>()
            .HasIndex(attachment => new { attachment.UserId, attachment.AssistanceRequestId });
    }
}