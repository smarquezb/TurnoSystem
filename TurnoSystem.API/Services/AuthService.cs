using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TurnoSystem.Domain.Interfaces;

namespace TurnoSystem.API.Services;

public class AuthService
{
    private readonly IEmpleadoRepository _empleadoRepo;
    private readonly IConfiguration _config;

    public AuthService(IEmpleadoRepository empleadoRepo, IConfiguration config)
    {
        _empleadoRepo = empleadoRepo;
        _config = config;
    }

    public async Task<(bool exito, string? token, string? nombre, string? ventanilla, int empleadoId)>
        LoginAsync(string email, string password)
    {
        var empleado = await _empleadoRepo.ObtenerPorEmailAsync(email);
        if (empleado == null) return (false, null, null, null, 0);

        // Verificar contraseña con BCrypt
        bool passwordValido = BCrypt.Net.BCrypt.Verify(password, empleado.PasswordHash);
        if (!passwordValido) return (false, null, null, null, 0);

        var token = GenerarToken(empleado.Id, empleado.Email, empleado.Nombre);
        return (true, token, empleado.Nombre, empleado.Ventanilla, empleado.Id);
    }

    private string GenerarToken(int id, string email, string nombre)
    {
        var jwtKey = _config["Jwt:Key"] ?? "TurnoSystemSecretKey2024DefaultKey!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, nombre),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "TurnoSystem",
            audience: _config["Jwt:Audience"] ?? "TurnoSystemUsers",
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
