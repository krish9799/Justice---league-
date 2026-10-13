using System.ComponentModel.DataAnnotations;

namespace JusticalLeagueWeb.Models;

public class VictimProfile
{
public int Id { get; set; }

// Link this profile to the existing authenticated user.
[Required]
public string UserId { get; set; } = string.Empty;

[Required]
[StringLength(100)]
public string PreferredLanguage { get; set; } = "English";

[StringLength(100)]
public string State { get; set; } = string.Empty;

[StringLength(100)]
public string District { get; set; } = string.Empty;

[StringLength(100)]
public string City { get; set; } = string.Empty;

[Required]
[StringLength(50)]
public string AssistanceFor { get; set; } = "Myself";

[StringLength(100)]
public string PreferredLawyerLanguage { get; set; } = string.Empty;

public bool NeedsFreeLegalAid { get; set; }

[StringLength(500)]
public string AssistancePreferences { get; set; } = string.Empty;

public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

}