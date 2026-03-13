# SchadLogistics - Sistema de Gestión de Envíos

Proyecto de demostración para el curso de **Desarrollo Agentic con C# .NET 8**. Este es un proyecto simplificado de una empresa 3PL (Logística de Terceros) que gestiona envíos, transportistas y clientes.

## Descripción General

**SchadLogistics** es una aplicación ASP.NET Core que incluye:
- **API REST** para operaciones CRUD de envíos, transportistas y clientes
- **Interfaz Blazor Server** con un dashboard interactivo
- **Base de datos SQL Server** con Entity Framework Core
- **Modelos de dominio** bien estructurados

## Estructura del Proyecto

```
SchadLogistics.sln
├── src/
│   ├── SchadLogistics.Api/              # Web API + Blazor Server UI
│   │   ├── Controllers/                 # Controladores REST
│   │   ├── Pages/                       # Páginas Razor y Blazor
│   │   ├── Shared/                      # Componentes compartidos
│   │   ├── wwwroot/                     # Archivos estáticos (CSS, JS)
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── SchadLogistics.Api.csproj
│   ├── SchadLogistics.Domain/           # Modelos de dominio
│   │   ├── Entities/                    # Shipment, Carrier, Client
│   │   ├── Enums/                       # ShipmentStatus
│   │   └── SchadLogistics.Domain.csproj
│   └── SchadLogistics.Infrastructure/   # Acceso a datos con EF Core
│       ├── Data/
│       │   ├── SchadLogisticsDbContext.cs
│       │   └── DataSeeder.cs
│       └── SchadLogistics.Infrastructure.csproj
└── tests/
    └── SchadLogistics.Tests/            # Proyecto de pruebas unitarias
        ├── UnitTest1.cs
        └── SchadLogistics.Tests.csproj
```

## Requisitos Previos

- **.NET 8 SDK** o posterior
- **SQL Server Express** (instalado y ejecutándose)
- **Visual Studio 2022** o **Visual Studio Code** con extensiones C#
- **Git** (opcional, para control de versiones)

## Configuración e Instalación

### 1. Clonar o descargar el proyecto

```bash
cd C:\ruta\del\proyecto\SchadLogistics
```

### 2. Restaurar dependencias

```bash
dotnet restore
```

### 3. Configurar la base de datos

El proyecto utiliza **SQL Server Express** local con la cadena de conexión:
```
Server=.\SQLEXPRESS;Database=SchadLogisticsDb;Trusted_Connection=True;TrustServerCertificate=True;
```

Si tu instancia de SQL Server es diferente, edita `src/SchadLogistics.Api/Program.cs` y actualiza la variable `connectionString`.

### 4. Ejecutar migraciones y sembrar datos

Las migraciones se ejecutan automáticamente al iniciar la aplicación. El proyecto sembrará automáticamente 10 envíos de prueba, 3 transportistas y 4 clientes.

### 5. Ejecutar la aplicación

```bash
cd src/SchadLogistics.Api
dotnet run
```

La aplicación estará disponible en:
- **Navegador**: https://localhost:7138 (o el puerto asignado)
- **API Swagger**: https://localhost:7138/swagger

## Funcionalidades

### API REST

**Envíos (Shipments)**
- `GET /api/shipments` - Listar envíos (con filtros por estado, fecha, transportista)
- `GET /api/shipments/{id}` - Obtener envío por ID
- `POST /api/shipments` - Crear nuevo envío
- `PUT /api/shipments/{id}/status` - Actualizar estado del envío
- `DELETE /api/shipments/{id}` - Eliminar envío

**Transportistas (Carriers)**
- `GET /api/carriers` - Listar transportistas
- `GET /api/carriers/{id}` - Obtener transportista por ID
- `POST /api/carriers` - Crear nuevo transportista

**Clientes (Clients)**
- `GET /api/clients` - Listar clientes
- `GET /api/clients/{id}` - Obtener cliente por ID
- `POST /api/clients` - Crear nuevo cliente

### Dashboard Blazor

La página principal (`/`) muestra:
- **Tarjetas de resumen** con conteos:
  - Total de envíos
  - Envíos en tránsito
  - Envíos atrasados
  - Envíos entregados hoy
- **Filtros interactivos** por estado y transportista
- **Tabla de envíos** con detalles completos
- **Estilo Bootstrap 5** responsive

## Problemas Intencionales (Laboratorios)

Este proyecto contiene **errores y problemas intencionales** para que los estudiantes los encuentren y corrijan:

### 1. **Falta de validación de entrada** ❌
   - **Ubicación**: `ShipmentsController.cs` - método `CreateShipment()`
   - **Problema**: No valida TrackingNumber único, campos requeridos, pesos válidos
   - **Solución**: Añadir validación de modelos con Data Annotations o FluentValidation

### 2. **Sin manejo de errores** ❌
   - **Ubicación**: `CarriersController.cs` - método `GetCarriers()`
   - **Problema**: No tiene try-catch ni manejo de excepciones
   - **Solución**: Implementar manejo de excepciones global con middleware

### 3. **Nomenclatura inconsistente** ❌
   - **Ubicación**: Múltiples archivos (mix de English/Spanish en variables y métodos)
   - **Problema**: Inconsistencia en idioma de nombres
   - **Solución**: Estandarizar nomenclatura en un solo idioma

### 4. **Falta de async/await** ❌
   - **Ubicación**: `DataSeeder.cs` - método `Seed()` (método síncrono llamado sin await)
   - **Problema**: Método no es async pero realiza operaciones de base de datos
   - **Solución**: Hacer el método async y usar await

### 5. **Sin logging** ❌
   - **Ubicación**: Toda la aplicación
   - **Problema**: No hay ningún logging configurado
   - **Solución**: Implementar ILogger y registrar eventos importantes

### 6. **Cadena de conexión hardcodeada** ❌
   - **Ubicación**: `Program.cs`
   - **Problema**: La cadena está hardcodeada en el código
   - **Solución**: Usar `appsettings.json` y configuración de entorno

### 7. **Bug en el contador de atrasados** ❌
   - **Ubicación**: `Pages/Index.razor` - método `LoadShipments()`
   - **Problema**: Usa `.Contains("Delayed")` en lugar de comparación de fecha
   - **Solución**: Comparar `EstimatedDelivery` con la fecha actual

## Modelos de Datos

### Shipment (Envío)
```csharp
public class Shipment
{
    public int Id { get; set; }
    public string TrackingNumber { get; set; }        // Número de seguimiento
    public string Origin { get; set; }                // Origen
    public string Destination { get; set; }           // Destino
    public ShipmentStatus Status { get; set; }        // Estado
    public decimal Weight { get; set; }               // Peso en kg
    public int CarrierId { get; set; }                // ID del transportista
    public int ClientId { get; set; }                 // ID del cliente
    public DateTime CreatedAt { get; set; }           // Fecha de creación
    public DateTime? EstimatedDelivery { get; set; }  // Entrega estimada
    public DateTime? ActualDelivery { get; set; }     // Entrega real
}
```

### Carrier (Transportista)
```csharp
public class Carrier
{
    public int Id { get; set; }
    public string Name { get; set; }              // Nombre
    public string Code { get; set; }              // Código
    public bool IsActive { get; set; }            // Activo
    public string ContactEmail { get; set; }      // Email de contacto
    public DateTime CreatedAt { get; set; }
}
```

### Client (Cliente)
```csharp
public class Client
{
    public int Id { get; set; }
    public string CompanyName { get; set; }       // Nombre empresa
    public string ContactName { get; set; }       // Nombre contacto
    public string Email { get; set; }             // Email
    public string Phone { get; set; }             // Teléfono
    public DateTime CreatedAt { get; set; }
}
```

### ShipmentStatus (Enum)
```csharp
public enum ShipmentStatus
{
    Pending = 0,        // Pendiente
    InTransit = 1,      // En Tránsito
    Delivered = 2,      // Entregado
    Delayed = 3,        // Atrasado
    Cancelled = 4       // Cancelado
}
```

## Datos de Prueba

La base de datos se puebla automáticamente con:
- **3 Transportistas**: TransCaribe Express, Logística Dominicana, Caribbean Freight Lines
- **4 Clientes**: Solar Turbines LATAM, Importaciones Generales, Industrial Equipment Co., Distribuidora Caribeña
- **10 Envíos**: Variedad de estados para probar filtros y funcionalidad

## Pruebas

### Ejecutar todas las pruebas

```bash
dotnet test
```

### Ejecutar pruebas de un proyecto específico

```bash
dotnet test tests/SchadLogistics.Tests/SchadLogistics.Tests.csproj
```

**Nota**: El proyecto de pruebas es principalmente un esqueleto para que los estudiantes lo completen.

## Comandos Útiles

```bash
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar la aplicación API
dotnet run --project src/SchadLogistics.Api

# Ver información de la solución
dotnet sln SchadLogistics.sln list

# Limpiar artefactos de compilación
dotnet clean
```

## Notas para Instructores

Este proyecto está diseñado para un curso donde los estudiantes deben:

1. **Identificar y corregir los 7 problemas intencionales**
2. **Implementar validación robusta** en los endpoints
3. **Añadir logging estructurado** con Serilog o ILogger nativo
4. **Refactorizar el código** para mejorar mantenibilidad
5. **Escribir pruebas unitarias** en el proyecto de tests
6. **Documentar las correcciones** con comentarios y PR descriptions

## Recursos Adicionales

- [Documentación de ASP.NET Core](https://learn.microsoft.com/es-es/aspnet/core/)
- [Entity Framework Core](https://learn.microsoft.com/es-es/ef/core/)
- [Blazor](https://learn.microsoft.com/es-es/aspnet/core/blazor/)
- [C# .NET 8](https://learn.microsoft.com/es-es/dotnet/csharp/)

## Licencia

Proyecto educativo - Frederic Schad SAS

## Soporte

Para preguntas o problemas durante el curso, contacta a tu instructor.

---

**Fecha de creación**: Marzo 2026
**Versión de .NET**: 8.0
**Idioma principal**: Español
