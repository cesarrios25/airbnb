using CesarAirbnbBackend.Data;
using CesarAirbnbBackend.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CesarAirbnbBackend.Controllers;

[Authorize]
public class NotificacionesController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<Usuario> _userManager;

    public NotificacionesController(AppDbContext context, UserManager<Usuario> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var notifications = await _context.Notificaciones
            .Where(x => x.UsuarioId == user.Id)
            .OrderByDescending(x => x.CreadaEn)
            .ToListAsync();

        return View(notifications);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarLeidas()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var notifications = await _context.Notificaciones
            .Where(x => x.UsuarioId == user.Id && !x.Leida)
            .ToListAsync();

        foreach (var notification in notifications)
        {
            notification.Leida = true;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
