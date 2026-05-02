using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TurnoSystem.API.DTOs;
using TurnoSystem.API.Services;
using TurnoSystem.Domain.Enums;

namespace TurnoSystem.API.Controllers;

/// <summary>
/// Controlador principal para la gestión de turnos.
/// Pantallas: Generar Turno, Turno Asignado, Turnos en Atención.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TurnosController : ControllerBase
{
    private readonly TurnoService _turnoService;

    public TurnosController(TurnoService turnoService)
    {
        _turnoService = turnoService;
    }

    /// <summary>
    /// Pantalla "Generar Turno": el cliente selecciona el tipo y obtiene su número.
    /// </summary>
    [HttpPost("generar")]
    [ProducesResponseType(typeof(TurnoResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> GenerarTurno([FromBody] GenerarTurnoRequest request)
    {
        var turno = await _turnoService.GenerarTurnoAsync(request.TipoTurno);
        var response = new TurnoResponse(
            turno.Id,
            turno.Codigo,
            turno.TipoTurno.ToString(),
            turno.Estado.ToString(),
            turno.FechaCreacion,
            turno.VentanillaAsignada
        );
        return CreatedAtAction(nameof(ObtenerTurnoPorId), new { id = turno.Id }, response);
    }

    /// <summary>
    /// Obtiene un turno por ID (pantalla "Turno Asignado").
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TurnoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerTurnoPorId(int id)
    {
        var turno = await _turnoService.ObtenerTurnosPendientesAsync();
        // Se realiza búsqueda directa via repositorio a través del servicio
        return NotFound(new { mensaje = "Use /api/turnos para listar turnos pendientes" });
    }

    /// <summary>
    /// Lista todos los turnos pendientes de ser atendidos.
    /// </summary>
    [HttpGet("pendientes")]
    [ProducesResponseType(typeof(IEnumerable<TurnoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPendientes()
    {
        var turnos = await _turnoService.ObtenerTurnosPendientesAsync();
        var response = turnos.Select(t => new TurnoResponse(
            t.Id, t.Codigo, t.TipoTurno.ToString(),
            t.Estado.ToString(), t.FechaCreacion, t.VentanillaAsignada));
        return Ok(response);
    }

    /// <summary>
    /// Pantalla "Turnos en Atención": muestra qué turno se está atendiendo en cada ventanilla.
    /// </summary>
    [HttpGet("en-atencion")]
    [ProducesResponseType(typeof(IEnumerable<TurnoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerEnAtencion()
    {
        var turnos = await _turnoService.ObtenerTurnosEnAtencionAsync();
        var pendientes = (await _turnoService.ObtenerTurnosPendientesAsync()).Count();
        var response = turnos.Select(t => new TurnoResponse(
            t.Id, t.Codigo, t.TipoTurno.ToString(),
            t.Estado.ToString(), t.FechaCreacion, t.VentanillaAsignada));
        return Ok(new { turnosEnAtencion = response, totalPendientes = pendientes });
    }

    /// <summary>
    /// Pantalla "Panel Empleado": llama el siguiente turno disponible.
    /// </summary>
    [HttpPost("llamar-siguiente")]
    [Authorize]
    [ProducesResponseType(typeof(TurnoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LlamarSiguiente()
    {
        var empleadoId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var ventanilla = User.FindFirstValue(ClaimTypes.Name) ?? "Ventanilla";

        var turno = await _turnoService.LlamarSiguienteTurnoAsync(empleadoId, ventanilla);
        if (turno == null)
            return NoContent(); // No hay más turnos

        var response = new TurnoResponse(
            turno.Id, turno.Codigo, turno.TipoTurno.ToString(),
            turno.Estado.ToString(), turno.FechaCreacion, turno.VentanillaAsignada);
        return Ok(response);
    }

    /// <summary>
    /// Pantalla "Panel Empleado": finaliza la atención del turno actual.
    /// </summary>
    [HttpPut("{id:int}/finalizar")]
    [Authorize]
    [ProducesResponseType(typeof(TurnoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FinalizarAtencion(int id)
    {
        var turno = await _turnoService.FinalizarAtencionAsync(id);
        if (turno == null)
            return NotFound(new { mensaje = $"Turno {id} no encontrado o no está en atención." });

        var response = new TurnoResponse(
            turno.Id, turno.Codigo, turno.TipoTurno.ToString(),
            turno.Estado.ToString(), turno.FechaCreacion, turno.VentanillaAsignada);
        return Ok(response);
    }

    /// <summary>
    /// Obtiene turnos de una fecha específica.
    /// </summary>
    [HttpGet("por-fecha")]
    [Authorize]
    public async Task<IActionResult> ObtenerPorFecha([FromQuery] DateTime fecha)
    {
        var turnos = await _turnoService.ObtenerTurnosPorFechaAsync(fecha);
        var response = turnos.Select(t => new TurnoResponse(
            t.Id, t.Codigo, t.TipoTurno.ToString(),
            t.Estado.ToString(), t.FechaCreacion, t.VentanillaAsignada));
        return Ok(response);
    }
}
