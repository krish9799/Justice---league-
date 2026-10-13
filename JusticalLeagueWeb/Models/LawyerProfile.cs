using System.ComponentModel.DataAnnotations;

namespace JusticalLeagueWeb.Models;

public class LawyerProfile
{
public int Id { get; set; }

[Required]
public string UserId { get; set; } = string.Empty;

[Required]
[StringLength(100)]
public string FullName { get; set; } = string.Empty;

[Required]
[StringLength(100)]
public string BarCouncilEnrollmentNumber { get; set; } = string.Empty;

[Required]
public string StateBarCouncil { get; set; } = string.Empty;

[Required]
public string Qualifications { get; set; } = string.Empty;

[Required]
public string Specialization { get; set; } = string.Empty;

[Required]
[StringLength(200)]
public string UniversityOrInstitution { get; set; } = string.Empty;

public string AdditionalLegalQualifications { get; set; } = string.Empty;

public string ProfessionalMemberships { get; set; } = string.Empty;

public string PracticeAreas { get; set; } = string.Empty;

[Required]
[StringLength(3000, MinimumLength = 30)]
public string ProfessionalBiography { get; set; } = string.Empty;

[Range(0, 80)]
public int YearsOfExperience { get; set; }

public string Languages { get; set; } = string.Empty;

public string Location { get; set; } = string.Empty;

public decimal ConsultationFee { get; set; }

public bool OffersFreeAssistance { get; set; }

public string? ProfilePhotoPath { get; set; }

public string? VerificationDocumentPath { get; set; }

public string? VerificationDocumentFileName { get; set; }

public LawyerVerificationStatus VerificationStatus { get; set; }
    = LawyerVerificationStatus.Pending;

public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}

public enum LawyerVerificationStatus
{
Pending,
Verified,
Rejected
}