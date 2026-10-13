using System.ComponentModel.DataAnnotations;

namespace JusticalLeagueWeb.Models;

public class AssistanceRequest
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string RequestType { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string PreferredContactMethod { get; set; } = "Email";

    [Required]
    [StringLength(30)]
    public string Urgency { get; set; } = "Standard";

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = AssistanceRequestStatuses.Submitted;

    [StringLength(500)]
    public string StatusUpdate { get; set; } = string.Empty;

    public string? AssignedLawyerUserId { get; set; }

    public DateTime? AssignedAt { get; set; }

    [StringLength(4000)]
    public string DeclinedByLawyerUserIds { get; set; } = "[]";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public static class AssistanceRequestStatuses
{
    public const string Submitted = "Submitted";
    public const string InReview = "In review";
    public const string Contacted = "Contacted";
    public const string Closed = "Closed";

    public static readonly string[] All = [Submitted, InReview, Contacted, Closed];
}