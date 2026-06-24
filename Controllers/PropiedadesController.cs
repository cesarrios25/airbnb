using CesarAirbnbBackend.Data;
using CesarAirbnbBackend.Models;
using CesarAirbnbBackend.ViewModels;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CesarAirbnbBackend.Controllers;

public class PropiedadesController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<Usuario> _userManager;

    public PropiedadesController(AppDbContext context, UserManager<Usuario> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? ubicacion, DateTime? fechaIngreso, DateTime? fechaSalida)
    {
        var query = _context.Propiedades
            .Include(x => x.Usuario)
            .Where(x => x.Activa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(ubicacion))
        {
            query = query.Where(x => x.Ubicacion.Contains(ubicacion));
        }

        if (fechaIngreso.HasValue && fechaSalida.HasValue && fechaIngreso < fechaSalida)
        {
            query = query.Where(x => !x.Reservaciones.Any(r =>
                r.FechaIngreso < fechaSalida.Value.Date.AddHours(12) &&
                r.FechaSalida > fechaIngreso.Value.Date.AddHours(14)));
        }

        var vm = new PropertyFilterViewModel
        {
            Ubicacion = ubicacion,
            FechaIngreso = fechaIngreso,
            FechaSalida = fechaSalida,
            Propiedades = await query
                .OrderBy(x => x.Ubicacion)
                .ThenBy(x => x.PrecioNoche)
                .ToListAsync()
        };

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is not null)
        {
            vm.FavoriteIds = await _context.Favoritos
                .Where(x => x.UsuarioId == currentUser.Id)
                .Select(x => x.PropiedadId)
                .ToHashSetAsync();
        }

        return View(vm);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Propiedad());
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Propiedad model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.UsuarioId = user.Id;
        _context.Propiedades.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Propiedad creada correctamente.";
        return RedirectToAction("Dashboard", "Owner");
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var property = await _context.Propiedades.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == user.Id);
        if (property is null)
        {
            return NotFound();
        }

        return View(property);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Propiedad model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var property = await _context.Propiedades.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == user.Id);
        if (property is null)
        {
            return NotFound();
        }

        property.Titulo = model.Titulo;
        property.Ubicacion = model.Ubicacion;
        property.Descripcion = model.Descripcion;
        property.PrecioNoche = model.PrecioNoche;
        property.Capacidad = model.Capacidad;
        property.ImagenUrl = model.ImagenUrl;
        property.Activa = model.Activa;

        await _context.SaveChangesAsync();
        TempData["Success"] = "Propiedad actualizada.";
        return RedirectToAction("Dashboard", "Owner");
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var property = await _context.Propiedades.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == user.Id);
        if (property is null)
        {
            return NotFound();
        }

        property.Activa = false;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Propiedad desactivada.";
        return RedirectToAction("Dashboard", "Owner");
    }
}
