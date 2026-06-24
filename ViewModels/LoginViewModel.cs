using System.ComponentModel.DataAnnotations;

namespace CesarAirbnbBackend.ViewModels;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Usuario o correo")]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
