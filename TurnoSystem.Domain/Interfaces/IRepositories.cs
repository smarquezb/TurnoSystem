using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Enums;

namespace TurnoSystem.Domain.Interfaces;

/// <summary>
/// Contrato genérico del repositorio (Patrón Repository).
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}

/// <summary>
/// Repositorio específico para Turnos.
/// </summary>
public interface ITurnoRepository : IRepository<Turno>
{
    Task<Turno?> ObtenerProximoTurnoAsync(TipoTurno tipo);
    Task<IEnumerable<Turno>> ObtenerTurnosPendientesAsync();
    Task<IEnumerable<Turno>> ObtenerTurnosEnAtencionAsync();
    Task<IEnumerable<Turno>> ObtenerTurnosPorFechaAsync(DateTime fecha);
    Task<int> ContarTurnosHoyAsync(TipoTurno tipo);
}

/// <summary>
/// Repositorio específico para Empleados.
/// </summary>
public interface IEmpleadoRepository : IRepository<Empleado>
{
    Task<Empleado?> ObtenerPorEmailAsync(string email);
}

/// <summary>
/// Repositorio para reportes de atención.
/// </summary>
public interface IReporteRepository : IRepository<ReporteAtencion>
{
    Task<IEnumerable<ReporteAtencion>> ObtenerPorRangoFechaAsync(DateTime inicio, DateTime fin);
    Task<ReporteAtencion?> ObtenerPorFechaAsync(DateTime fecha);
}
