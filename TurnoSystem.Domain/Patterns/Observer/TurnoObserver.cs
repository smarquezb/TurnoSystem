using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Enums;

namespace TurnoSystem.Domain.Patterns.Observer;

/// <summary>
/// PATRÓN 1 - OBSERVER (Comportamiento)
/// 
/// Problema resuelto: Cuando un turno cambia de estado (pendiente → en atención → atendido),
/// múltiples componentes del sistema deben reaccionar (log, pantalla de turnos en atención,
/// reporte de métricas). Sin Observer, TurnoService estaría acoplado a todos ellos.
///
/// El Subject (TurnoSubject) notifica a todos los Observer registrados sin conocerlos en detalle.
/// </summary>

// --- Interfaz Observer ---
public interface ITurnoObserver
{
    void OnTurnoActualizado(Turno turno, EstadoTurno estadoAnterior, EstadoTurno estadoNuevo);
}

// --- Interfaz Subject ---
public interface ITurnoSubject
{
    void Suscribir(ITurnoObserver observer);
    void Desuscribir(ITurnoObserver observer);
    void NotificarCambio(Turno turno, EstadoTurno estadoAnterior, EstadoTurno estadoNuevo);
}

// --- Implementación Subject ---
public class TurnoEventBus : ITurnoSubject
{
    private readonly List<ITurnoObserver> _observers = new();

    public void Suscribir(ITurnoObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Desuscribir(ITurnoObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotificarCambio(Turno turno, EstadoTurno estadoAnterior, EstadoTurno estadoNuevo)
    {
        foreach (var observer in _observers)
            observer.OnTurnoActualizado(turno, estadoAnterior, estadoNuevo);
    }
}

// --- Observer 1: Log de auditoría ---
public class AuditLogObserver : ITurnoObserver
{
    private readonly List<string> _log = new();

    public IReadOnlyList<string> Log => _log.AsReadOnly();

    public void OnTurnoActualizado(Turno turno, EstadoTurno estadoAnterior, EstadoTurno estadoNuevo)
    {
        var entrada = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Turno {turno.Codigo}: {estadoAnterior} → {estadoNuevo}";
        _log.Add(entrada);
        Console.WriteLine(entrada);
    }
}

// --- Observer 2: Notificador de pantalla (simula WebSocket / SignalR) ---
public class PantallaTurnosObserver : ITurnoObserver
{
    public string TurnoEnAtencionActual { get; private set; } = string.Empty;

    public void OnTurnoActualizado(Turno turno, EstadoTurno estadoAnterior, EstadoTurno estadoNuevo)
    {
        if (estadoNuevo == EstadoTurno.EnAtencion)
        {
            TurnoEnAtencionActual = turno.Codigo;
            Console.WriteLine($"[PANTALLA] Llamando turno: {turno.Codigo} - Ventanilla: {turno.VentanillaAsignada}");
        }
        else if (estadoNuevo == EstadoTurno.Atendido)
        {
            Console.WriteLine($"[PANTALLA] Turno {turno.Codigo} finalizado.");
        }
    }
}
