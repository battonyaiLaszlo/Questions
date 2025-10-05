using System.ComponentModel.DataAnnotations;

namespace Questions.Blazor.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Felhasználónév szükséges!")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "Jelszó megadása szükséges!")]
    public string Password { get; set; } = null!;

    public bool FromAdminPortal { get; set; } = true;
}