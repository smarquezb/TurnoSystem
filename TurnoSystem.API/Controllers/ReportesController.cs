using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurnoSystem.API.DTOs;
using TurnoSystem.API.Services;

namespace TurnoSystem.API.Controllers;

/// <summary>
/// Controlador de reportes de atención.
/// Pantalla: "Reportes" del prototipo.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportesController : ControllerBase
{
    private readonly TurnoService _turnoService;

    public ReportesController(TurnoService turnoService)
    {
        _turnoService = turnoService;
    }

    /// <summary>
    /// Genera y retorna el reporte del día indicado.
    /// Usa PATRÓN BUILDER internamente.
    /// </summary>
    [HttpGet("dia")]
    [ProducesResponseType(typeof(ReporteResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReporteDelDia([FromQuery] DateTime? fecha)
    {
        var fechaConsulta = fecha?.Date ?? DateTime.Today;
        var reporte = await _turnoService.GenerarReporteDelDiaAsync(fechaConsulta);

        return Ok(new ReporteResponse(
            reporte.Fecha,
            reporte.TotalTurnosGenerados,
            reporte.TotalTurnosAtendidos,
            reporte.TotalTurnosCancelados,
            reporte.TotalNormales,
            reporte.TotalPreferenciales,
            Math.Round(reporte.TiempoPromedioAtencionMinutos, 2)
        ));
    }

    /// <summary>
    /// Obtiene reportes en un rango de fechas.
    /// </summary>
    [HttpGet("rango")]
    [ProducesResponseType(typeof(IEnumerable<ReporteResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReportesPorRango(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fin)
    {
        if (inicio > fin)
            return BadRequest(new { mensaje = "La fecha de inicio debe ser anterior a la fecha fin." });

        var reportes = await _turnoService.ObtenerReportesAsync(inicio, fin);
        var response = reportes.Select(r => new ReporteResponse(
            r.Fecha, r.TotalTurnosGenerados, r.TotalTurnosAtendidos,
            r.TotalTurnosCancelados, r.TotalNormales, r.TotalPreferenciales,
            Math.Round(r.TiempoPromedioAtencionMinutos, 2)));
        return Ok(response);
    }
}
