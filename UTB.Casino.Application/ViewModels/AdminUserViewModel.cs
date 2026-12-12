using System.ComponentModel.DataAnnotations;

namespace UTB.Casino.Application.ViewModels;

public class AdminUserViewModel
{
    public int Id { get; set; }

    [Required, StringLength(30, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(50)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    public string? LastName { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }

    [Required]
    public string Role { get; set; } = "Player";
}