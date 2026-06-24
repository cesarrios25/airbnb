namespace CesarAirbnbBackend.Services;

public interface INotificationService
{
    Task CreateAsync(string userId, string title, string message);
}
