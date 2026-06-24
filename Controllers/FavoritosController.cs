using CesarAirbnbBackend.Data;
using CesarAirbnbBackend.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CesarAirbnbBackend.Controllers;

[Authorize(Roles = AppRoles.Guest)]
public class FavoritosController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<Usuario> _userManager;

    public FavoritosController(AppDbContext context, UserManager<Usuario> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int propiedadId, string? returnUrl = null)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var favorite = await _context.Favoritos
            .FirstOrDefaultAsync(x => x.UsuarioId == user.Id && x.PropiedadId == propiedadId);

        if (favorite is null)
        {
            _context.Favoritos.Add(new Favorito
            {
                UsuarioId = user.Id,
                PropiedadId = propiedadId
            });
        }
        else
        {
            _context.Favoritos.Remove(favorite);
        }

        await _context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Propiedades");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var favorites = await _context.Favoritos
            .Include(x => x.Propiedad)
            .Where(x => x.UsuarioId == user.Id && x.Propiedad != null && x.Propiedad.Activa)
            .OrderBy(x => x.Propiedad!.Ubicacion)
            .ToListAsync();

        return View(favorites);
    }
}
