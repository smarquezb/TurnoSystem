namespace TurnoSystem.Domain.Patterns;

/// <summary>
/// PATRÓN 5 - SINGLETON (Creacional)
///
/// Problema resuelto: El contador secuencial de turnos (A-001, A-002...) debe ser único
/// en todo el sistema. Si múltiples servicios o peticiones simultáneas generan números
/// de forma independiente, se producirían duplicados o inconsistencias.
///
/// SecuencialTurnosManager garantiza una única instancia thread-safe del contador.
/// </summary>
public sealed class SecuencialTurnosManager
{
    private static readonly Lazy<SecuencialTurnosManager> _instancia =
        new(() => new SecuencialTurnosManager());

    private int _contadorNormal = 0;
    private int _contadorPreferencial = 0;
    private readonly object _lock = new();

    // Constructor privado — nadie puede instanciar externamente
    private SecuencialTurnosManager() { }

    /// <summary>
    /// Única instancia global del manager.
    /// </summary>
    public static SecuencialTurnosManager Instancia => _instancia.Value;

    /// <summary>
    /// Genera el siguiente número secuencial para turno normal, thread-safe.
    /// </summary>
    public int SiguienteNormal()
    {
        lock (_lock)
        {
            return ++_contadorNormal;
        }
    }

    /// <summary>
    /// Genera el siguiente número secuencial para turno preferencial, thread-safe.
    /// </summary>
    public int SiguientePreferencial()
    {
        lock (_lock)
        {
            return ++_contadorPreferencial;
        }
    }

    /// <summary>
    /// Reinicia los contadores (útil al inicio de cada día).
    /// </summary>
    public void ReiniciarContadores()
    {
        lock (_lock)
        {
            _contadorNormal = 0;
            _contadorPreferencial = 0;
        }
    }

    public int ContadorNormalActual => _contadorNormal;
    public int ContadorPreferencialActual => _contadorPreferencial;
}
