using System.ComponentModel.DataAnnotations;
namespace UTB.Casino.Application.ViewModels;
public class LoginViewModel
{
 [Required] public string? Username { get; set; }
 [Required, DataType(DataType.Password)] public string? Password { get; set; }
 [Display(Name="Zapamatovat přihlášení")] public bool RememberMe { get; set; }
}
