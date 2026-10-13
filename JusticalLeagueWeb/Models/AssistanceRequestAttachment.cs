using System.ComponentModel.DataAnnotations;

namespace JusticalLeagueWeb.Models;

public class AssistanceRequestAttachment
{
    public int Id { get; set; }

    public int AssistanceRequestId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string ContentType { get; set; } = string.Empty;

    [Required]
    public byte[] ProtectedContents { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}