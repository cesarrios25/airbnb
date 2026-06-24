using CesarAirbnbBackend.Models;

namespace CesarAirbnbBackend.Services;

public interface IExcelReportService
{
    byte[] BuildReservationsReport(IReadOnlyCollection<Reservacion> reservations);
}
