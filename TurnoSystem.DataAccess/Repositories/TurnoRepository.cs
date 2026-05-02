using Microsoft.EntityFrameworkCore;
using TurnoSystem.DataAccess.Context;
using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Enums;
using TurnoSystem.Domain.Interfaces;

namespace TurnoSystem.DataAccess.Repositories;

public class TurnoRepository : Repository<Turno>, ITurnoRepository
{
    public TurnoRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Turno?> ObtenerProximoTurnoAsync(TipoTurno tipo)
    {
        return await _context.Turnos
            .Where(t => t.TipoTurno == tipo && t.Estado == EstadoTurno.Pendiente)
            .OrderBy(t => t.FechaCreacion)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Turno>> ObtenerTurnosPendientesAsync()
    {
        return await _context.Turnos
            .Where(t => t.Estado == EstadoTurno.Pendiente)
            .OrderBy(t => t.TipoTurno) // Preferenciales primero (valor enum 1)
            .ThenBy(t => t.FechaCreacion)
            .ToListAsync();
    }

    public async Task<IEnumerable<Turno>> ObtenerTurnosEnAtencionAsync()
    {
        return await _context.Turnos
            .Include(t => t.Empleado)
            .Where(t => t.Estado == EstadoTurno.EnAtencion)
            .ToListAsync();
    }

    public async Task<IEnumerable<Turno>> ObtenerTurnosPorFechaAsync(DateTime fecha)
    {
        return await _context.Turnos
            .Include(t => t.Empleado)
            .Where(t => t.FechaCreacion.Date == fecha.Date)
            .OrderBy(t => t.FechaCreacion)
            .ToListAsync();
    }

    public async Task<int> ContarTurnosHoyAsync(TipoTurno tipo)
    {
        return await _context.Turnos
            .CountAsync(t => t.TipoTurno == tipo && t.FechaCreacion.Date == DateTime.Today);
    }
}
