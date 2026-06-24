using Microsoft.AspNetCore.Identity;

using System.ComponentModel.DataAnnotations;

namespace CesarAirbnbBackend.Models;

public class Usuario : IdentityUser
{
    [Required]
    [MaxLength(150)]
    public string NombreCompleto { get; set; } = string.Empty;

    public ICollection<Propiedad> Propiedades { get; set; } = [];
    public ICollection<Reservacion> Reservaciones { get; set; } = [];
    public ICollection<Favorito> Favoritos { get; set; } = [];
    public ICollection<Notificacion> Notificaciones { get; set; } = [];
}
