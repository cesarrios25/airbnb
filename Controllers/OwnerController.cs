using CesarAirbnbBackend.Data;
using CesarAirbnbBackend.Models;
using CesarAirbnbBackend.Services;
using CesarAirbnbBackend.ViewModels;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CesarAirbnbBackend.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class OwnerController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<Usuario> _userManager;
    private readonly IExcelReportService _excelReportService;

    public OwnerController(AppDbContext context, UserManager<Usuario> userManager, IExcelReportService excelReportService)
    {
        _context = context;
        _userManager = userManager;
        _excelReportService = excelReportService;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var properties = await _context.Propiedades
            .Where(x => x.UsuarioId == user.Id)
            .OrderBy(x => x.Titulo)
            .ToListAsync();

        var reservations = await _context.Reservaciones
            .Include(x => x.Propiedad)
            .Include(x => x.Usuario)
            .Where(x => x.Propiedad != null && x.Propiedad.UsuarioId == user.Id)
            .OrderByDescending(x => x.FechaIngreso)
            .ToListAsync();

        var totalProperties = properties.Count == 0 ? 1 : properties.Count;
        var totalReservedNights = reservations.Sum(x => (x.FechaSalida.Date - x.FechaIngreso.Date).Days);
        var occupancyBase = totalProperties * 30d;

        var vm = new OwnerDashboardViewModel
        {
            Properties = properties,
            Reservations = reservations.Take(10).ToList(),
            TotalReservas = reservations.Count,
            IngresosTotales = reservations.Sum(x => x.TotalPagado),
            TasaOcupacion = occupancyBase == 0 ? 0 : Math.Round((totalReservedNights / occupancyBase) * 100, 2)
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> ExportarReservas(int? propiedadId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var reservationsQuery = _context.Reservaciones
            .Include(x => x.Propiedad)
            .Include(x => x.Usuario)
            .Where(x => x.Propiedad != null && x.Propiedad.UsuarioId == user.Id);

        if (propiedadId.HasValue)
        {
            reservationsQuery = reservationsQuery.Where(x => x.PropiedadId == propiedadId.Value);
        }

        var reservations = await reservationsQuery
            .OrderByDescending(x => x.FechaIngreso)
            .ToListAsync();

        var content = _excelReportService.BuildReservationsReport(reservations);
        var fileName = propiedadId.HasValue ? $"reporte-propiedad-{propiedadId.Value}.xlsx" : "reporte-portafolio.xlsx";
        return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    [HttpGet]
    public IActionResult CrearAdmin()
    {
        return View(new CreateAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearAdmin(CreateAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new Usuario
        {
            UserName = model.Email,
            Email = model.Email,
            NombreCompleto = model.NombreCompleto,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await _userManager.AddToRoleAsync(user, AppRoles.Admin);
        TempData["Success"] = "Administrador creado correctamente.";
        return RedirectToAction(nameof(CrearAdmin));
    }
}
