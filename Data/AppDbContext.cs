using CesarAirbnbBackend.Models;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CesarAirbnbBackend.Data;

public class AppDbContext : IdentityDbContext<Usuario>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Propiedad> Propiedades => Set<Propiedad>();
    public DbSet<Reservacion> Reservaciones => Set<Reservacion>();
    public DbSet<Favorito> Favoritos => Set<Favorito>();
    public DbSet<Notificacion> Notificaciones => Set<Notificacion>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Propiedad>()
            .Property(x => x.PrecioNoche)
            .HasColumnType("decimal(18,2)");

        builder.Entity<Reservacion>()
            .Property(x => x.TotalPagado)
            .HasColumnType("decimal(18,2)");

        builder.Entity<Favorito>()
            .HasIndex(x => new { x.UsuarioId, x.PropiedadId })
            .IsUnique();

        builder.Entity<Reservacion>()
            .HasOne(x => x.Usuario)
            .WithMany(x => x.Reservaciones)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservacion>()
            .HasOne(x => x.Propiedad)
            .WithMany(x => x.Reservaciones)
            .HasForeignKey(x => x.PropiedadId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Favorito>()
            .HasOne(x => x.Usuario)
            .WithMany(x => x.Favoritos)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Favorito>()
            .HasOne(x => x.Propiedad)
            .WithMany(x => x.Favoritos)
            .HasForeignKey(x => x.PropiedadId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Notificacion>()
            .HasOne(x => x.Usuario)
            .WithMany(x => x.Notificaciones)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
