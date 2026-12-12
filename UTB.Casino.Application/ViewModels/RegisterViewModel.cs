using System.ComponentModel.DataAnnotations;
namespace UTB.Casino.Application.ViewModels;
public class RegisterViewModel
{
 [Required, StringLength(30,MinimumLength=3)] public string? Username { get; set; }
 [StringLength(50)] public string? FirstName { get; set; }
 [StringLength(50)] public string? LastName { get; set; }
 [Required, EmailAddress, StringLength(256)] public string? Email { get; set; }
 [Phone] public string? Phone { get; set; }
 [Required, DataType(DataType.Password), MinLength(8)] public string? Password { get; set; }
 [Required, DataType(DataType.Password), Compare(nameof(Password),ErrorMessage="Hesla se neshodují.")] public string? RepeatedPassword { get; set; }
}
