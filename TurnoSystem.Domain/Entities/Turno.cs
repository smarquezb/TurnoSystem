using TurnoSystem.Domain.Enums;

namespace TurnoSystem.Domain.Entities;

/// <summary>
/// Entidad principal que representa un turno en el sistema.
/// </summary>
public class Turno
{
    public int Id { get; set; }

    /// <summary>
    /// Código legible del turno (ej: A-023, P-001)
    /// </summary>
    public string Codigo { get; set; } = string.Empty;

    public TipoTurno TipoTurno { get; set; }

    public EstadoTurno Estado { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaLlamado { get; set; }

    public DateTime? FechaFinAtencion { get; set; }

    /// <summary>
    /// Ventanilla o empleado que atiende el turno
    /// </summary>
    public string? VentanillaAsignada { get; set; }

    public int? EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
}
