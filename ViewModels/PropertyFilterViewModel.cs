using CesarAirbnbBackend.Models;

namespace CesarAirbnbBackend.ViewModels;

public class PropertyFilterViewModel
{
    public string? Ubicacion { get; set; }
    public DateTime? FechaIngreso { get; set; }
    public DateTime? FechaSalida { get; set; }
    public List<Propiedad> Propiedades { get; set; } = [];
    public HashSet<int> FavoriteIds { get; set; } = [];
}
