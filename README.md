# Sistema de Gestión de Turnos — API REST en C#

## Arquitectura en Capas

```
TurnoSystem/
├── TurnoSystem.Domain/          ← Entidades, Enums, Interfaces, Patrones GoF
│   ├── Entities/
│   │   ├── Turno.cs
│   │   ├── Empleado.cs
│   │   └── ReporteAtencion.cs
│   ├── Enums/
│   │   ├── TipoTurno.cs         (Normal, Preferencial)
│   │   └── EstadoTurno.cs       (Pendiente, EnAtencion, Atendido, Cancelado)
│   ├── Interfaces/
│   │   └── IRepositories.cs     (ITurnoRepository, IEmpleadoRepository, IReporteRepository)
│   └── Patterns/
│       ├── SecuencialTurnosManager.cs   ← PATRÓN 1: SINGLETON
│       ├── Observer/TurnoObserver.cs    ← PATRÓN 4: OBSERVER
│       ├── Strategy/TurnoStrategy.cs    ← PATRÓN 3: STRATEGY
│       ├── Factory/TurnoFactory.cs      ← PATRÓN 2: FACTORY METHOD
│       └── Builder/ReporteBuilder.cs    ← PATRÓN 5: BUILDER
│
├── TurnoSystem.DataAccess/      ← EF Core, Repositorios, Migraciones
│   ├── Context/ApplicationDbContext.cs
│   ├── Repositories/
│   │   ├── Repository.cs        (Genérico)
│   │   ├── TurnoRepository.cs
│   │   ├── EmpleadoRepository.cs
│   │   └── ReporteRepository.cs
│   └── Migrations/              ← Migraciones EF Core listas
│
└── TurnoSystem.API/             ← Controllers, Services, DTOs
    ├── Controllers/
    │   ├── AuthController.cs    (POST /api/auth/login)
    │   ├── TurnosController.cs  (CRUD + flujo de turnos)
    │   ├── EmpleadosController.cs
    │   └── ReportesController.cs
    ├── Services/
    │   ├── TurnoService.cs      (orquesta los 5 patrones)
    │   └── AuthService.cs       (JWT)
    ├── DTOs/TurnoDTOs.cs
    └── Program.cs               (DI, JWT, Swagger, auto-migrate)
```

---

## 5 Patrones GoF Implementados

| # | Patrón | Categoría | Dónde se aplica |
|---|--------|-----------|-----------------|
| 1 | **Singleton** | Creacional | `SecuencialTurnosManager` — contador único thread-safe de turnos |
| 2 | **Factory Method** | Creacional | `TurnoFactory.CrearTurno()` — crea Turno desacoplado del servicio |
| 3 | **Strategy** | Comportamiento | `TurnoNormalStrategy` / `TurnoPreferencialStrategy` — algoritmo de código y prioridad |
| 4 | **Observer** | Comportamiento | `TurnoEventBus` — notifica cambios de estado a `AuditLogObserver` y `PantallaTurnosObserver` |
| 5 | **Builder** | Creacional | `ReporteAtencionBuilder` — construye el reporte paso a paso |

---

## Requisitos

- **.NET 8 SDK** → https://dotnet.microsoft.com/download/dotnet/8
- **SQL Server** (Express, Developer, o LocalDB)
- **Visual Studio 2022** (o VS Code con extensión C#)

---

## Pasos para ejecutar

### 1. Restaurar paquetes NuGet
```bash
cd TurnoSystem
dotnet restore
```

### 2. Configurar la cadena de conexión

Editar `TurnoSystem.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TurnoSystemDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**Opciones comunes:**
- SQL Server local con Windows Auth: `Server=localhost;Database=TurnoSystemDB;Trusted_Connection=True;TrustServerCertificate=True;`
- SQL Server con usuario/contraseña: `Server=localhost;Database=TurnoSystemDB;User Id=sa;Password=TuPassword;TrustServerCertificate=True;`
- LocalDB: `Server=(localdb)\\mssqllocaldb;Database=TurnoSystemDB;Trusted_Connection=True;`

### 3. Aplicar migraciones (si no se aplican automáticamente)

```bash
cd TurnoSystem.API
dotnet ef database update --project ../TurnoSystem.DataAccess
```

O desde la Package Manager Console en Visual Studio:
```
Update-Database
```

### 4. Ejecutar la API

```bash
cd TurnoSystem.API
dotnet run
```

La API abre en: `http://localhost:5000`  
Swagger UI en: `http://localhost:5000` (raíz)

---

## Flujo completo de prueba en Swagger

### Pantalla 1 — Generar Turno (sin autenticación)
```
POST /api/turnos/generar
Body: { "tipoTurno": 1 }   ← 1=Normal, 2=Preferencial
```
Respuesta: `{ "codigo": "A-001", "estado": "Pendiente", ... }`

### Pantalla 2 — Turno Asignado
```
GET /api/turnos/pendientes
```

### Pantalla 3 — Turnos en Atención
```
GET /api/turnos/en-atencion
```

### Pantalla 4 — Login Empleado (obtener token)
```
POST /api/auth/login
Body: { "email": "admin@turnos.com", "password": "Admin123!" }
```
⚠️ Copiar el `token` de la respuesta y pegarlo en Swagger → Authorize → `Bearer {token}`

### Pantalla 5 — Panel Empleado: Llamar siguiente turno
```
POST /api/turnos/llamar-siguiente   [requiere token]
```

### Panel Empleado: Finalizar atención
```
PUT /api/turnos/{id}/finalizar      [requiere token]
```

### Pantalla 6 — Reportes
```
GET /api/reportes/dia?fecha=2024-01-15   [requiere token]
GET /api/reportes/rango?inicio=2024-01-01&fin=2024-01-31   [requiere token]
```

---

## Credenciales de prueba (Seed Data)

| Email | Contraseña | Ventanilla |
|-------|-----------|------------|
| admin@turnos.com | Admin123! | Ventanilla 1 |
| maria@turnos.com | Admin123! | Ventanilla 2 |

> ⚠️ Los hashes en el Seed Data son de ejemplo. Para regenerarlos con BCrypt:
> ```csharp
> string hash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
> ```
> Pegar el resultado en `ApplicationDbContext.cs` → `HasData(...)`.

---

## Regenerar migraciones (si modificas el modelo)

```bash
# Desde la raíz de la solución
dotnet ef migrations add NombreMigracion \
  --project TurnoSystem.DataAccess \
  --startup-project TurnoSystem.API

dotnet ef database update \
  --project TurnoSystem.DataAccess \
  --startup-project TurnoSystem.API
```

---

## Principios SOLID aplicados

| Principio | Dónde |
|-----------|-------|
| **S** - Responsabilidad Única | Cada clase tiene un solo propósito (TurnoFactory solo crea, ReporteBuilder solo construye reportes) |
| **O** - Abierto/Cerrado | Agregar un nuevo TipoTurno = nueva Strategy, sin tocar código existente |
| **L** - Sustitución de Liskov | `TurnoNormalStrategy` y `TurnoPreferencialStrategy` son sustituibles por `ITurnoStrategy` |
| **I** - Segregación de Interfaces | `ITurnoRepository` extiende `IRepository<T>` sin obligar métodos innecesarios |
| **D** - Inversión de Dependencias | `TurnoService` depende de `ITurnoRepository`, `ITurnoFactory`, `ITurnoSubject` (interfaces, no concretas) |
