namespace TurnoSystem.Domain.Entities;

/// <summary>
/// Entidad para registrar reportes de atención diaria.
/// </summary>
public class ReporteAtencion
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; }

    public int TotalTurnosGenerados { get; set; }

    public int TotalTurnosAtendidos { get; set; }

    public int TotalTurnosCancelados { get; set; }

    public int TotalNormales { get; set; }

    public int TotalPreferenciales { get; set; }

    public double TiempoPromedioAtencionMinutos { get; set; }
}
