using CesarAirbnbBackend.Models;

namespace CesarAirbnbBackend.ViewModels;

public class OwnerDashboardViewModel
{
    public List<Propiedad> Properties { get; set; } = [];
    public List<Reservacion> Reservations { get; set; } = [];
    public int TotalReservas { get; set; }
    public decimal IngresosTotales { get; set; }
    public double TasaOcupacion { get; set; }
    public string? SelectedLocation { get; set; }
}
