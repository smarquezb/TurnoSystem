using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Enums;
using TurnoSystem.Domain.Patterns.Strategy;

namespace TurnoSystem.Domain.Patterns.Factory;

/// <summary>
/// PATRÓN 3 - FACTORY METHOD (Creacional)
///
/// Problema resuelto: La creación de un Turno no es trivial — involucra generar el
/// código correcto según el tipo, asignar fecha, estado inicial, etc.
/// Sin Factory Method, cada servicio que crea turnos repetiría esta lógica.
///
/// TurnoFactory centraliza y desacopla la creación de objetos Turno del resto del sistema.
/// </summary>

// --- Interfaz creadora (Factory Method) ---
public interface ITurnoFactory
{
    Turno CrearTurno(TipoTurno tipo, int secuencial);
}

// --- Implementación concreta del factory ---
public class TurnoFactory : ITurnoFactory
{
    public Turno CrearTurno(TipoTurno tipo, int secuencial)
    {
        var strategyCtx = new TurnoStrategyContext(tipo);

        return new Turno
        {
            Codigo = strategyCtx.GenerarCodigo(secuencial),
            TipoTurno = tipo,
            Estado = EstadoTurno.Pendiente,
            FechaCreacion = DateTime.Now
        };
    }
}
