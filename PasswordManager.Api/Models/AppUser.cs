using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PasswordManager.Api.Models;

public class AppUser : IdentityUser
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string? FullName { get; set; }

    [JsonIgnore]
    ICollection<Credentials>? Credentials { get; set; }
}
