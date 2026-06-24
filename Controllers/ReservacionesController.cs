using CesarAirbnbBackend.Data;
using CesarAirbnbBackend.Models;
using CesarAirbnbBackend.Services;
using CesarAirbnbBackend.ViewModels;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CesarAirbnbBackend.Controllers;

[Authorize(Roles = AppRoles.Guest)]
public class ReservacionesController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<Usuario> _userManager;
    private readonly INotificationService _notificationService;

    public ReservacionesController(
        AppDbContext context,
        UserManager<Usuario> userManager,
        INotificationService notificationService)
    {
        _context = context;
        _userManager = userManager;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> Crear(int propiedadId)
    {
        var property = await _context.Propiedades.FirstOrDefaultAsync(x => x.Id == propiedadId && x.Activa);
        if (property is null)
        {
            return NotFound();
        }

        return View(new ReservationCreateViewModel
        {
            PropiedadId = property.Id,
            PropiedadTitulo = property.Titulo,
            PrecioNoche = property.PrecioNoche
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ReservationCreateViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var property = await _context.Propiedades
            .Include(x => x.Usuario)
            .FirstOrDefaultAsync(x => x.Id == model.PropiedadId && x.Activa);

        if (property is null)
        {
            return NotFound();
        }

        model.PropiedadTitulo = property.Titulo;
        model.PrecioNoche = property.PrecioNoche;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.FechaIngreso >= model.FechaSalida)
        {
            ModelState.AddModelError(string.Empty, "La fecha de salida debe ser posterior a la de ingreso.");
            return View(model);
        }

        var checkIn = model.FechaIngreso!.Value.Date.AddHours(14);
        var checkOut = model.FechaSalida!.Value.Date.AddHours(12);

        var overlap = await _context.Reservaciones.AnyAsync(x =>
            x.PropiedadId == property.Id &&
            x.FechaIngreso < checkOut &&
            x.FechaSalida > checkIn);

        if (overlap)
        {
            ModelState.AddModelError(string.Empty, "Ya existe una reserva en ese rango de fechas para este inmueble.");
            return View(model);
        }

        var nights = (model.FechaSalida.Value.Date - model.FechaIngreso.Value.Date).Days;
        var total = nights * property.PrecioNoche;

        var reservation = new Reservacion
        {
            PropiedadId = property.Id,
            UsuarioId = user.Id,
            FechaIngreso = checkIn,
            FechaSalida = checkOut,
            TotalPagado = total
        };

        _context.Reservaciones.Add(reservation);
        await _context.SaveChangesAsync();

        await _notificationService.CreateAsync(
            user.Id,
            "Reserva confirmada",
            $"Tu reserva para {property.Titulo} fue confirmada. Check-in: {checkIn:yyyy-MM-dd HH:mm}, check-out: {checkOut:yyyy-MM-dd HH:mm}.");

        if (!string.IsNullOrWhiteSpace(property.UsuarioId))
        {
            await _notificationService.CreateAsync(
                property.UsuarioId,
                "Nueva reserva recibida",
                $"{user.NombreCompleto} reservó {property.Titulo} del {checkIn:yyyy-MM-dd} al {checkOut:yyyy-MM-dd}.");
        }

        TempData["Success"] = "Reserva creada con éxito.";
        return RedirectToAction(nameof(MisReservas));
    }

    [HttpGet]
    public async Task<IActionResult> MisReservas()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var reservations = await _context.Reservaciones
            .Include(x => x.Propiedad)
            .Where(x => x.UsuarioId == user.Id)
            .OrderByDescending(x => x.FechaIngreso)
            .ToListAsync();

        return View(reservations);
    }
}
