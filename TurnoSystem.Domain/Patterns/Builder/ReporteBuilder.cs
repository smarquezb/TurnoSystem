using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Enums;

namespace TurnoSystem.Domain.Patterns.Builder;

/// <summary>
/// PATRÓN 4 - BUILDER (Creacional)
///
/// Problema resuelto: El ReporteAtencion requiere calcular varios campos complejos
/// (totales por tipo, cancelados, tiempo promedio) a partir de una lista de turnos.
/// Sin Builder, los servicios armarían el reporte con múltiples pasos dispersos.
///
/// ReporteBuilder construye el objeto paso a paso, con cada método aplicando 
/// una porción de la lógica, y Build() devuelve el objeto completado.
/// </summary>

// --- Interfaz Builder ---
public interface IReporteBuilder
{
    IReporteBuilder ConFecha(DateTime fecha);
    IReporteBuilder CalcularTotales(IEnumerable<Turno> turnos);
    IReporteBuilder CalcularTiempoPromedio(IEnumerable<Turno> turnos);
    ReporteAtencion Build();
}

// --- Builder Concreto ---
public class ReporteAtencionBuilder : IReporteBuilder
{
    private readonly ReporteAtencion _reporte = new();

    public IReporteBuilder ConFecha(DateTime fecha)
    {
        _reporte.Fecha = fecha.Date;
        return this;
    }

    public IReporteBuilder CalcularTotales(IEnumerable<Turno> turnos)
    {
        var lista = turnos.ToList();
        _reporte.TotalTurnosGenerados = lista.Count;
        _reporte.TotalTurnosAtendidos = lista.Count(t => t.Estado == EstadoTurno.Atendido);
        _reporte.TotalTurnosCancelados = lista.Count(t => t.Estado == EstadoTurno.Cancelado);
        _reporte.TotalNormales = lista.Count(t => t.TipoTurno == TipoTurno.Normal);
        _reporte.TotalPreferenciales = lista.Count(t => t.TipoTurno == TipoTurno.Preferencial);
        return this;
    }

    public IReporteBuilder CalcularTiempoPromedio(IEnumerable<Turno> turnos)
    {
        var atendidos = turnos
            .Where(t => t.Estado == EstadoTurno.Atendido
                     && t.FechaLlamado.HasValue
                     && t.FechaFinAtencion.HasValue)
            .ToList();

        if (atendidos.Any())
        {
            _reporte.TiempoPromedioAtencionMinutos = atendidos
                .Average(t => (t.FechaFinAtencion!.Value - t.FechaLlamado!.Value).TotalMinutes);
        }

        return this;
    }

    public ReporteAtencion Build()
    {
        return _reporte;
    }
}
