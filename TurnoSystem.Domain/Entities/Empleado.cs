using TurnoSystem.Domain.Entities;

namespace TurnoSystem.Domain.Entities;

/// <summary>
/// Entidad que representa un empleado que atiende turnos.
/// </summary>
public class Empleado
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Ventanilla { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public ICollection<Turno> TurnosAtendidos { get; set; } = new List<Turno>();
}
