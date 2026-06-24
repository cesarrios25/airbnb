namespace CesarAirbnbBackend.Models;

public class Favorito
{
    public int Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public Usuario? Usuario { get; set; }
    public int PropiedadId { get; set; }
    public Propiedad? Propiedad { get; set; }
}
