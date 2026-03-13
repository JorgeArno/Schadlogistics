# CLAUDE.md - SchadLogistics

Proyecto educativo de logística 3PL en C# .NET 8, usado en un curso de **Desarrollo Agentic con C# .NET 8**.

## Descripción del proyecto

Aplicación simplificada para gestionar envíos, transportistas y clientes. Contiene **7 bugs intencionales** para que los estudiantes los identifiquen y corrijan.

## Stack tecnológico

- **Runtime:** .NET 8 / C# 12
- **API:** ASP.NET Core 8 + Swagger
- **UI:** Blazor Server + Bootstrap 5
- **ORM:** Entity Framework Core 8
- **Base de datos:** SQL Server Express (local)
- **Tests:** xUnit

## Arquitectura

Arquitectura en capas:
- `SchadLogistics.Domain` — Entidades POCO puras, sin dependencias externas
- `SchadLogistics.Infrastructure` — DbContext y DataSeeder con EF Core
- `SchadLogistics.Api` — Controladores REST, páginas Blazor, DI
- `SchadLogistics.Tests` — Proyecto de pruebas unitarias con xUnit

## Comandos principales

```bash
dotnet restore                                          # Restaurar dependencias
dotnet build                                            # Compilar solución
dotnet run --project src/SchadLogistics.Api             # Ejecutar la API
dotnet test                                             # Correr todas las pruebas
dotnet clean                                            # Limpiar artefactos
```

URL local: `https://localhost:7138`
Swagger: `https://localhost:7138/swagger`

## Base de datos

- SQL Server Express local
- Cadena de conexión: `Server=.\SQLEXPRESS;Database=SchadLogisticsDb;Trusted_Connection=True;TrustServerCertificate=True;`
- Las migraciones y el seeding se aplican automáticamente al iniciar la app
- Datos de prueba: 3 transportistas, 4 clientes, 10 envíos

## Bugs intencionales (educativos)

1. **Validación faltante** — `ShipmentsController.cs` no valida unicidad de TrackingNumber
2. **Sin manejo de errores** — `CarriersController.cs` GetCarriers() sin try-catch
3. **Nomenclatura inconsistente** — Mezcla de español/inglés en variables y métodos
4. **Async incorrecto** — `DataSeeder.cs` Seed() es síncrono pero llama SaveChanges() (no async)
5. **Sin logging** — No hay ILogger ni Serilog configurado
6. **Connection string hardcodeado** — En `Program.cs` en vez de leerlo de appsettings.json
7. **Bug de conteo en UI** — `Index.razor` línea 174 usa `.Contains("Delayed")` en vez de `s.Status == ShipmentStatus.Delayed`

## Convenciones del proyecto

- Documentación y comentarios en **español**
- Código en **inglés** (aunque hay mezcla intencional como bug #3)
- Async/await para operaciones de base de datos
- Inyección de dependencias via constructor

## Archivos clave

| Archivo | Propósito |
|---|---|
| `src/SchadLogistics.Api/Program.cs` | Configuración de la app y DI |
| `src/SchadLogistics.Api/Controllers/ShipmentsController.cs` | Endpoints de envíos (bug #1) |
| `src/SchadLogistics.Api/Controllers/CarriersController.cs` | Endpoints de transportistas (bug #2) |
| `src/SchadLogistics.Api/Controllers/ClientsController.cs` | Endpoints de clientes |
| `src/SchadLogistics.Infrastructure/Data/DataSeeder.cs` | Seeding de datos de prueba (bug #4) |
| `src/SchadLogistics.Infrastructure/Data/SchadLogisticsDbContext.cs` | DbContext con EF Core |
| `src/SchadLogistics.Api/Pages/Index.razor` | Dashboard principal Blazor (bug #7) |
| `src/SchadLogistics.Domain/Entities/` | Entidades: Shipment, Carrier, Client |
| `src/SchadLogistics.Domain/Enums/ShipmentStatus.cs` | Enum: Pending, InTransit, Delivered, Delayed, Cancelled |
| `tests/SchadLogistics.Tests/UnitTest1.cs` | Placeholder para tests de estudiantes |

## Notas importantes

- Los bugs son **intencionales** — no los corrijas a menos que el estudiante lo solicite explícitamente
- El proyecto compila y corre correctamente a pesar de los bugs
- No existe `appsettings.json` — el connection string está hardcodeado en `Program.cs` (bug #6)
