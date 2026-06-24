using System.ComponentModel.DataAnnotations;

namespace CesarAirbnbBackend.Models;

public class Propiedad
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Ubicacion { get; set; } = string.Empty;

    [MaxLength(1200)]
    public string? Descripcion { get; set; }

    [Range(1, 1000000000)]
    public decimal PrecioNoche { get; set; }

    [Range(1, 20)]
    public int Capacidad { get; set; }

    [Url]
    public string? ImagenUrl { get; set; }

    public bool Activa { get; set; } = true;

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public Usuario? Usuario { get; set; }
    public ICollection<Reservacion> Reservaciones { get; set; } = [];
    public ICollection<Favorito> Favoritos { get; set; } = [];
}
