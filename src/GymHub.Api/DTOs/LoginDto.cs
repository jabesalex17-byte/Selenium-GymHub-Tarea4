using System.ComponentModel.DataAnnotations;

namespace GymHub.Api.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Usuario es obligatorio")]
    [StringLength(50, ErrorMessage = "Usuario no puede pasar de 50 caracteres")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Contraseña es obligatoria")]
    [StringLength(100, ErrorMessage = "Contraseña no puede pasar de 100 caracteres")]
    public string Password { get; set; } = "";
}
