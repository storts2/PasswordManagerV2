using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace PasswordManager.Api.Models;

public class Credentials
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string? Name { get; set; }

    [StringLength(100, MinimumLength = 1)]
    public string? Username { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string? Password { get; set; }

    [Required]
    public string? AppUserId { get; set; }

    public AppUser? AppUser { get; set; }
}
