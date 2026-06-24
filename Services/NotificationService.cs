using CesarAirbnbBackend.Data;
using CesarAirbnbBackend.Models;

namespace CesarAirbnbBackend.Services;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _context;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(AppDbContext context, ILogger<NotificationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CreateAsync(string userId, string title, string message)
    {
        _context.Notificaciones.Add(new Notificacion
        {
            UsuarioId = userId,
            Titulo = title,
            Mensaje = message
        });

        _logger.LogInformation("Notificacion enviada a {UserId}: {Title} - {Message}", userId, title, message);
        await _context.SaveChangesAsync();
    }
}
