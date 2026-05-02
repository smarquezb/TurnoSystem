using TurnoSystem.Domain.Enums;

namespace TurnoSystem.API.DTOs;

// ---- Request DTOs ----

public record GenerarTurnoRequest(TipoTurno TipoTurno);

public record LoginRequest(string Email, string Password);

// ---- Response DTOs ----

public record TurnoResponse(
    int Id,
    string Codigo,
    string TipoTurno,
    string Estado,
    DateTime FechaCreacion,
    string? VentanillaAsignada
);

public record TurnosEnAtencionResponse(
    string TurnoActual,
    string Ventanilla,
    int TurnosPendientes
);

public record LoginResponse(
    int EmpleadoId,
    string Nombre,
    string Ventanilla,
    string Token
);

public record EmpleadoResponse(
    int Id,
    string Nombre,
    string Email,
    string Ventanilla,
    bool Activo
);

public record ReporteResponse(
    DateTime Fecha,
    int TotalGenerados,
    int TotalAtendidos,
    int TotalCancelados,
    int TotalNormales,
    int TotalPreferenciales,
    double TiempoPromedioMinutos
);
