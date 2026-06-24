using CesarAirbnbBackend.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CesarAirbnbBackend.Data;

public static class DbInitializer
{
    private const string DefaultAdminEmail = "admin@admin.com";
    private const string DefaultAdminPassword = "admin123!";
    private const string LegacyAdminUserName = "cesar";
    private const string LegacyAdminEmail = "cesar@admin.local";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<Usuario>>();
        var db = services.GetRequiredService<AppDbContext>();

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await DeleteUserIfExistsAsync(userManager, "owner@demo.com");
        await DeleteUserIfExistsAsync(userManager, "guest@demo.com");

        var owner = await EnsureDefaultAdminAsync(userManager);

        if (!await db.Propiedades.AnyAsync() && owner is not null)
        {
            db.Propiedades.AddRange(
                new Propiedad
                {
                    Titulo = "Loft moderno en Bogotá",
                    Ubicacion = "Bogotá",
                    Descripcion = "Loft céntrico con escritorio, WiFi y acceso autónomo.",
                    PrecioNoche = 240000,
                    Capacidad = 2,
                    ImagenUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=1200&q=80",
                    UsuarioId = owner.Id
                },
                new Propiedad
                {
                    Titulo = "Casa familiar en Medellín",
                    Ubicacion = "Medellín",
                    Descripcion = "Espacio amplio para familias, con terraza y parqueadero.",
                    PrecioNoche = 360000,
                    Capacidad = 6,
                    ImagenUrl = "https://images.unsplash.com/photo-1494526585095-c41746248156?auto=format&fit=crop&w=1200&q=80",
                    UsuarioId = owner.Id
                },
                new Propiedad
                {
                    Titulo = "Cabaña cerca al lago",
                    Ubicacion = "Guatapé",
                    Descripcion = "Ideal para escapadas cortas con vista natural.",
                    PrecioNoche = 420000,
                    Capacidad = 4,
                    ImagenUrl = "https://images.unsplash.com/photo-1448630360428-65456885c650?auto=format&fit=crop&w=1200&q=80",
                    UsuarioId = owner.Id
                });

            await db.SaveChangesAsync();
        }
    }

    private static async Task<Usuario> EnsureDefaultAdminAsync(UserManager<Usuario> userManager)
    {
        var admin = await userManager.Users.FirstOrDefaultAsync(x =>
            x.Email == DefaultAdminEmail ||
            x.UserName == DefaultAdminEmail ||
            x.Email == LegacyAdminEmail ||
            x.UserName == LegacyAdminUserName);

        if (admin is null)
        {
            admin = new Usuario
            {
                UserName = DefaultAdminEmail,
                Email = DefaultAdminEmail,
                EmailConfirmed = true,
                NombreCompleto = "Administrador principal"
            };

            var createResult = await userManager.CreateAsync(admin, DefaultAdminPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo crear el usuario admin: {string.Join(", ", createResult.Errors.Select(x => x.Description))}");
            }
        }
        else
        {
            admin.UserName = DefaultAdminEmail;
            admin.Email = DefaultAdminEmail;
            admin.EmailConfirmed = true;
            admin.NombreCompleto = string.IsNullOrWhiteSpace(admin.NombreCompleto) ? "Administrador principal" : admin.NombreCompleto;

            var updateResult = await userManager.UpdateAsync(admin);
            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo actualizar el usuario admin: {string.Join(", ", updateResult.Errors.Select(x => x.Description))}");
            }

            await EnsurePasswordAsync(userManager, admin, DefaultAdminPassword);
        }

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
        {
            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        }

        return admin;
    }

    private static async Task EnsurePasswordAsync(UserManager<Usuario> userManager, Usuario user, string password)
    {
        if (await userManager.CheckPasswordAsync(user, password))
        {
            return;
        }

        if (await userManager.HasPasswordAsync(user))
        {
            var removeResult = await userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo limpiar la contraseña del admin: {string.Join(", ", removeResult.Errors.Select(x => x.Description))}");
            }
        }

        var addResult = await userManager.AddPasswordAsync(user, password);
        if (!addResult.Succeeded)
        {
            throw new InvalidOperationException($"No se pudo establecer la contraseña del admin: {string.Join(", ", addResult.Errors.Select(x => x.Description))}");
        }
    }

    private static async Task DeleteUserIfExistsAsync(UserManager<Usuario> userManager, string email)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(x => x.Email == email);
        if (user is not null)
        {
            await userManager.DeleteAsync(user);
        }
    }
}
