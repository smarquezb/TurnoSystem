using Microsoft.EntityFrameworkCore;
using TurnoSystem.Domain.Entities;

namespace TurnoSystem.DataAccess.Context;

/// <summary>
/// DbContext principal del sistema.
/// Registrado como Scoped en DI (una instancia por petición HTTP).
/// El patrón Singleton se aplica al SecuencialTurnosManager del Dominio,
/// no al DbContext (que debe ser Scoped por diseño de EF Core).
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<ReporteAtencion> ReportesAtencion => Set<ReporteAtencion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Turno ----
        modelBuilder.Entity<Turno>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Codigo).IsRequired().HasMaxLength(10);
            entity.Property(t => t.TipoTurno).IsRequired();
            entity.Property(t => t.Estado).IsRequired();
            entity.Property(t => t.FechaCreacion).IsRequired();
            entity.HasOne(t => t.Empleado)
                  .WithMany(e => e.TurnosAtendidos)
                  .HasForeignKey(t => t.EmpleadoId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ---- Empleado ----
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Ventanilla).IsRequired().HasMaxLength(20);
        });

        // ---- ReporteAtencion ----
        modelBuilder.Entity<ReporteAtencion>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.Fecha).IsUnique();
        });

        // ---- Seed Data ----
        modelBuilder.Entity<Empleado>().HasData(
            new Empleado
            {
                Id = 1,
                Nombre = "Admin Sistema",
                Email = "admin@turnos.com",
                // Contraseña: Admin123! (BCrypt hash de ejemplo - reemplazar en producción)
                PasswordHash = "$2b$11$tIyl1x4VnQxleuXrfvNxjO0pQ7pio3lpaxabqUMe7UqQpvO.XfKKy",
                Ventanilla = "Ventanilla 1",
                Activo = true
            },
            new Empleado
            {
                Id = 2,
                Nombre = "Maria García",
                Email = "maria@turnos.com",
                PasswordHash = "$2b$11$tIyl1x4VnQxleuXrfvNxjO0pQ7pio3lpaxabqUMe7UqQpvO.XfKKy",
                Ventanilla = "Ventanilla 2",
                Activo = true
            }
        );
    }
}
