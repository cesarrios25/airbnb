using System.ComponentModel.DataAnnotations;

namespace CesarAirbnbBackend.ViewModels;

public class ReservationCreateViewModel
{
    public int PropiedadId { get; set; }
    public string PropiedadTitulo { get; set; } = string.Empty;
    public decimal PrecioNoche { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de ingreso")]
    public DateTime? FechaIngreso { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de salida")]
    public DateTime? FechaSalida { get; set; }
}
