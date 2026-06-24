using System.ComponentModel.DataAnnotations;

namespace CesarAirbnbBackend.Models;

public class Reservacion
{
    public int Id { get; set; }

    public DateTime FechaIngreso { get; set; }
    public DateTime FechaSalida { get; set; }
    public decimal TotalPagado { get; set; }

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public Usuario? Usuario { get; set; }

    public int PropiedadId { get; set; }
    public Propiedad? Propiedad { get; set; }
}
