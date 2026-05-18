using GestorSolicitudes.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace GestorSolicitudes.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<SolicitudHistorial> SolicitudesHistorial => Set<SolicitudHistorial>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.HasIndex(x => x.Codigo).IsUnique();

            entity.Property(x => x.Area)
                .HasConversion<string>();

            entity.Property(x => x.Prioridad)
                .HasConversion<string>();

            entity.Property(x => x.Estado)
                .HasConversion<string>();
        });

        modelBuilder.Entity<SolicitudHistorial>(entity =>
        {
            entity.Property(x => x.EstadoAnterior)
                .HasConversion<string>();

            entity.Property(x => x.EstadoNuevo)
                .HasConversion<string>();

            entity.HasOne(x => x.Solicitud)
                .WithMany(x => x.Historial)
                .HasForeignKey(x => x.SolicitudId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}