using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TurnoSystem.API.Services;
using TurnoSystem.DataAccess.Context;
using TurnoSystem.DataAccess.Repositories;
using TurnoSystem.Domain.Interfaces;
using TurnoSystem.Domain.Patterns.Factory;
using TurnoSystem.Domain.Patterns.Observer;

var builder = WebApplication.CreateBuilder(args);

// 1. BASE DE DATOS
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. REPOSITORIOS
builder.Services.AddScoped<ITurnoRepository, TurnoRepository>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();

// 3. PATRONES GoF en DI
// Factory Method
builder.Services.AddScoped<ITurnoFactory, TurnoFactory>();

// Observer - Singleton para que los observadores persistan entre peticiones
var eventBus = new TurnoEventBus();
eventBus.Suscribir(new AuditLogObserver());
eventBus.Suscribir(new PantallaTurnosObserver());
builder.Services.AddSingleton<ITurnoSubject>(eventBus);

// 4. SERVICIOS
builder.Services.AddScoped<TurnoService>();
builder.Services.AddScoped<AuthService>();

// 5. JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "TurnoSystem_SuperSecretKey_2024_!@#$";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// 6. CONTROLADORES Y SWAGGER
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Sistema de Gestion de Turnos API",
        Version = "v1",
        Description = "API REST - 5 patrones GoF: Singleton, Factory Method, Strategy, Observer, Builder"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Ingrese: Bearer {token}",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TurnoSystem API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Migraciones automáticas al iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        db.Database.Migrate();
        Console.WriteLine("Base de datos lista y migrada correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al migrar: {ex.Message}");
        Console.WriteLine("   Verifica la cadena de conexion en appsettings.json");
    }
}

app.Run();
