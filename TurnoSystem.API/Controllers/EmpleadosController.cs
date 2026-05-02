using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurnoSystem.API.DTOs;
using TurnoSystem.Domain.Entities;
using TurnoSystem.Domain.Interfaces;

namespace TurnoSystem.API.Controllers;

/// <summary>
/// CRUD de empleados. Solo accesible con autenticación.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmpleadosController : ControllerBase
{
    private readonly IEmpleadoRepository _repo;

    public EmpleadosController(IEmpleadoRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmpleadoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var empleados = await _repo.GetAllAsync();
        return Ok(empleados.Select(Map));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmpleadoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var empleado = await _repo.GetByIdAsync(id);
        if (empleado == null) return NotFound();
        return Ok(Map(empleado));
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmpleadoResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Crear([FromBody] CrearEmpleadoRequest request)
    {
        var empleado = new Empleado
        {
            Nombre = request.Nombre,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Ventanilla = request.Ventanilla,
            Activo = true
        };

        var creado = await _repo.AddAsync(empleado);
        return CreatedAtAction(nameof(GetById), new { id = creado.Id }, Map(creado));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _repo.DeleteAsync(id);
        return NoContent();
    }

    private static EmpleadoResponse Map(Empleado e)
        => new(e.Id, e.Nombre, e.Email, e.Ventanilla, e.Activo);
}

public record CrearEmpleadoRequest(string Nombre, string Email, string Password, string Ventanilla);
