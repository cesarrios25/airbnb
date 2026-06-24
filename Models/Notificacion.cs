using System.ComponentModel.DataAnnotations;

namespace CesarAirbnbBackend.Models;

public class Notificacion
{
    public int Id { get; set; }

    [Required, MaxLength(160)]
    public string Titulo { get; set; } = string.Empty;

    [Required, MaxLength(600)]
    public string Mensaje { get; set; } = string.Empty;

    public bool Leida { get; set; }
    public DateTime CreadaEn { get; set; } = DateTime.UtcNow;

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public Usuario? Usuario { get; set; }
}
