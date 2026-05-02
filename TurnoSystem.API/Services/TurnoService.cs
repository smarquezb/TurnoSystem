using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Enums;
using TurnoSystem.Domain.Interfaces;
using TurnoSystem.Domain.Patterns;
using TurnoSystem.Domain.Patterns.Factory;
using TurnoSystem.Domain.Patterns.Observer;
using TurnoSystem.Domain.Patterns.Builder;

namespace TurnoSystem.API.Services;

/// <summary>
/// Servicio de aplicación para gestión de turnos.
/// Orquesta los 5 patrones GoF:
///   1. Singleton  → SecuencialTurnosManager.Instancia
///   2. Factory    → TurnoFactory.CrearTurno()
///   3. Strategy   → (usado internamente por Factory)
///   4. Observer   → TurnoEventBus.NotificarCambio()
///   5. Builder    → ReporteAtencionBuilder
/// </summary>
public class TurnoService
{
    private readonly ITurnoRepository _turnoRepo;
    private readonly IReporteRepository _reporteRepo;
    private readonly ITurnoFactory _factory;
    private readonly ITurnoSubject _eventBus;

    public TurnoService(
        ITurnoRepository turnoRepo,
        IReporteRepository reporteRepo,
        ITurnoFactory factory,
        ITurnoSubject eventBus)
    {
        _turnoRepo = turnoRepo;
        _reporteRepo = reporteRepo;
        _factory = factory;
        _eventBus = eventBus;
    }

    // ---- GENERAR TURNO (usa Singleton + Factory + Strategy) ----
    public async Task<Turno> GenerarTurnoAsync(TipoTurno tipo)
    {
        // PATRÓN SINGLETON: obtiene el secuencial único thread-safe
        var secuencial = tipo == TipoTurno.Preferencial
            ? SecuencialTurnosManager.Instancia.SiguientePreferencial()
            : SecuencialTurnosManager.Instancia.SiguienteNormal();

        // PATRÓN FACTORY + STRATEGY: crea el turno con el código correcto según tipo
        var turno = _factory.CrearTurno(tipo, secuencial);

        return await _turnoRepo.AddAsync(turno);
    }

    // ---- LLAMAR SIGUIENTE TURNO (usa Observer) ----
    public async Task<Turno?> LlamarSiguienteTurnoAsync(int empleadoId, string ventanilla)
    {
        // Preferenciales primero
        var turno = await _turnoRepo.ObtenerProximoTurnoAsync(TipoTurno.Preferencial)
                 ?? await _turnoRepo.ObtenerProximoTurnoAsync(TipoTurno.Normal);

        if (turno == null) return null;

        var estadoAnterior = turno.Estado;
        turno.Estado = EstadoTurno.EnAtencion;
        turno.FechaLlamado = DateTime.Now;
        turno.EmpleadoId = empleadoId;
        turno.VentanillaAsignada = ventanilla;

        await _turnoRepo.UpdateAsync(turno);

        // PATRÓN OBSERVER: notifica a todos los suscriptores
        _eventBus.NotificarCambio(turno, estadoAnterior, EstadoTurno.EnAtencion);

        return turno;
    }

    // ---- FINALIZAR ATENCIÓN (usa Observer) ----
    public async Task<Turno?> FinalizarAtencionAsync(int turnoId)
    {
        var turno = await _turnoRepo.GetByIdAsync(turnoId);
        if (turno == null || turno.Estado != EstadoTurno.EnAtencion) return null;

        var estadoAnterior = turno.Estado;
        turno.Estado = EstadoTurno.Atendido;
        turno.FechaFinAtencion = DateTime.Now;

        await _turnoRepo.UpdateAsync(turno);

        // PATRÓN OBSERVER: notifica finalización
        _eventBus.NotificarCambio(turno, estadoAnterior, EstadoTurno.Atendido);

        return turno;
    }

    public async Task<IEnumerable<Turno>> ObtenerTurnosPendientesAsync()
        => await _turnoRepo.ObtenerTurnosPendientesAsync();

    public async Task<IEnumerable<Turno>> ObtenerTurnosEnAtencionAsync()
        => await _turnoRepo.ObtenerTurnosEnAtencionAsync();

    public async Task<IEnumerable<Turno>> ObtenerTurnosPorFechaAsync(DateTime fecha)
        => await _turnoRepo.ObtenerTurnosPorFechaAsync(fecha);

    // ---- GENERAR REPORTE (usa Builder) ----
    public async Task<ReporteAtencion> GenerarReporteDelDiaAsync(DateTime fecha)
    {
        var turnos = await _turnoRepo.ObtenerTurnosPorFechaAsync(fecha);
        var lista = turnos.ToList();

        // PATRÓN BUILDER: construye el reporte paso a paso
        var reporte = new ReporteAtencionBuilder()
            .ConFecha(fecha)
            .CalcularTotales(lista)
            .CalcularTiempoPromedio(lista)
            .Build();

        var existente = await _reporteRepo.ObtenerPorFechaAsync(fecha);
        if (existente != null)
        {
            existente.TotalTurnosGenerados = reporte.TotalTurnosGenerados;
            existente.TotalTurnosAtendidos = reporte.TotalTurnosAtendidos;
            existente.TotalTurnosCancelados = reporte.TotalTurnosCancelados;
            existente.TotalNormales = reporte.TotalNormales;
            existente.TotalPreferenciales = reporte.TotalPreferenciales;
            existente.TiempoPromedioAtencionMinutos = reporte.TiempoPromedioAtencionMinutos;
            await _reporteRepo.UpdateAsync(existente);
            return existente;
        }

        return await _reporteRepo.AddAsync(reporte);
    }

    public async Task<IEnumerable<ReporteAtencion>> ObtenerReportesAsync(DateTime inicio, DateTime fin)
        => await _reporteRepo.ObtenerPorRangoFechaAsync(inicio, fin);
}
