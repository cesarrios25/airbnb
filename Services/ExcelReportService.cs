using CesarAirbnbBackend.Models;

using ClosedXML.Excel;

namespace CesarAirbnbBackend.Services;

public class ExcelReportService : IExcelReportService
{
    public byte[] BuildReservationsReport(IReadOnlyCollection<Reservacion> reservations)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Reservas");

        sheet.Cell(1, 1).Value = "Propiedad";
        sheet.Cell(1, 2).Value = "Ubicación";
        sheet.Cell(1, 3).Value = "Fecha ingreso";
        sheet.Cell(1, 4).Value = "Fecha salida";
        sheet.Cell(1, 5).Value = "Precio pagado";
        sheet.Cell(1, 6).Value = "Huésped";
        sheet.Cell(1, 7).Value = "Correo";

        var row = 2;
        foreach (var reservation in reservations)
        {
            sheet.Cell(row, 1).Value = reservation.Propiedad?.Titulo;
            sheet.Cell(row, 2).Value = reservation.Propiedad?.Ubicacion;
            sheet.Cell(row, 3).Value = reservation.FechaIngreso;
            sheet.Cell(row, 4).Value = reservation.FechaSalida;
            sheet.Cell(row, 5).Value = reservation.TotalPagado;
            sheet.Cell(row, 6).Value = reservation.Usuario?.NombreCompleto;
            sheet.Cell(row, 7).Value = reservation.Usuario?.Email;
            row++;
        }

        sheet.Columns().AdjustToContents();
        sheet.Column(3).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
        sheet.Column(4).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
        sheet.Column(5).Style.NumberFormat.Format = "$#,##0.00";
        sheet.Row(1).Style.Font.Bold = true;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
