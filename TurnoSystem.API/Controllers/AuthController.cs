using Microsoft.AspNetCore.Mvc;
using TurnoSystem.API.DTOs;
using TurnoSystem.API.Services;

namespace TurnoSystem.API.Controllers;

/// <summary>
/// Controlador de autenticación para empleados.
/// Pantalla: "Iniciar Sesión" del prototipo.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Inicio de sesión del empleado con email y contraseña.
    /// Devuelve JWT Bearer token para las demás peticiones autenticadas.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var (exito, token, nombre, ventanilla, empleadoId) =
            await _authService.LoginAsync(request.Email, request.Password);

        if (!exito)
            return Unauthorized(new { mensaje = "Email o contraseña incorrectos." });

        return Ok(new LoginResponse(empleadoId, nombre!, ventanilla!, token!));
    }
}
