using Microsoft.EntityFrameworkCore;
using TurnoSystem.DataAccess.Context;
using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Interfaces;

namespace TurnoSystem.DataAccess.Repositories;

public class EmpleadoRepository : Repository<Empleado>, IEmpleadoRepository
{
    public EmpleadoRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Empleado?> ObtenerPorEmailAsync(string email)
    {
        return await _context.Empleados
            .FirstOrDefaultAsync(e => e.Email == email && e.Activo);
    }
}

public class ReporteRepository : Repository<ReporteAtencion>, IReporteRepository
{
    public ReporteRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<ReporteAtencion>> ObtenerPorRangoFechaAsync(DateTime inicio, DateTime fin)
    {
        return await _context.ReportesAtencion
            .Where(r => r.Fecha >= inicio.Date && r.Fecha <= fin.Date)
            .OrderByDescending(r => r.Fecha)
            .ToListAsync();
    }

    public async Task<ReporteAtencion?> ObtenerPorFechaAsync(DateTime fecha)
    {
        return await _context.ReportesAtencion
            .FirstOrDefaultAsync(r => r.Fecha == fecha.Date);
    }
}
