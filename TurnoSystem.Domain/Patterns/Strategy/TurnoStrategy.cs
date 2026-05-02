using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Enums;

namespace TurnoSystem.Domain.Patterns.Strategy;

/// <summary>
/// PATRÓN 2 - STRATEGY (Comportamiento)
///
/// Problema resuelto: La generación del código de un turno y su prioridad varía
/// según el tipo (Normal vs Preferencial). Sin Strategy, TurnoService tendría
/// múltiples if/switch que crecerían con cada nuevo tipo de turno.
///
/// Cada TipoTurno tiene su propio algoritmo de codificación y prioridad encapsulado.
/// </summary>

// --- Interfaz Strategy ---
public interface ITurnoStrategy
{
    string GenerarCodigo(int secuencial);
    int ObtenerPrioridad();
    string ObtenerDescripcionTipo();
}

// --- Strategy concreta: Turno Normal ---
public class TurnoNormalStrategy : ITurnoStrategy
{
    public string GenerarCodigo(int secuencial)
        => $"A-{secuencial:D3}";

    public int ObtenerPrioridad() => 2;

    public string ObtenerDescripcionTipo() => "Turno Normal";
}

// --- Strategy concreta: Turno Preferencial ---
public class TurnoPreferencialStrategy : ITurnoStrategy
{
    public string GenerarCodigo(int secuencial)
        => $"P-{secuencial:D3}";

    public int ObtenerPrioridad() => 1; // Mayor prioridad (menor número)

    public string ObtenerDescripcionTipo() => "Turno Preferencial (adultos mayores, embarazadas, discapacidad)";
}

// --- Contexto que usa la Strategy ---
public class TurnoStrategyContext
{
    private ITurnoStrategy _strategy;

    public TurnoStrategyContext(TipoTurno tipo)
    {
        _strategy = tipo switch
        {
            TipoTurno.Preferencial => new TurnoPreferencialStrategy(),
            _ => new TurnoNormalStrategy()
        };
    }

    public string GenerarCodigo(int secuencial) => _strategy.GenerarCodigo(secuencial);
    public int ObtenerPrioridad() => _strategy.ObtenerPrioridad();
    public string ObtenerDescripcionTipo() => _strategy.ObtenerDescripcionTipo();
}
