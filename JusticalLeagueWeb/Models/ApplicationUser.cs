using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace JusticalLeagueWeb.Models;

public sealed class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;
}