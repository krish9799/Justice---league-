using System.ComponentModel.DataAnnotations;

namespace JusticalLeagueWeb.Models;

public class DocumentReviewRecord
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string ContentType { get; set; } = string.Empty;

    [Required]
    public byte[] ProtectedDocument { get; set; } = [];

    [Required]
    public byte[] ProtectedReview { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}