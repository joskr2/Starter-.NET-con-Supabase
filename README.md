# StoreDemoApiSupabase - .NET 10 Minimal API with Clean Architecture

> **Una API REST moderna construida con .NET 10, Clean Architecture, y Supabase**
> Este proyecto es un starter template para crear APIs escalables, mantenibles y testeables.

---

## Tabla de Contenidos

1. [Project Overview](#1-project-overview)
2. [Architecture - Full Explanation](#2-architecture---full-explanation)
3. [Clean Architecture Diagram](#3-clean-architecture-diagram)
4. [Each File - Purpose and Why](#4-each-file---purpose-and-why)
5. [Supabase Integration](#5-supabase-integration)
6. [Authentication Flow](#6-authentication-flow)
7. [Minimal APIs Pattern](#7-minimal-apis-pattern)
8. [FluentValidation](#8-fluentvalidation)
9. [Error Handling](#9-error-handling)
10. [Logging with Serilog](#10-logging-with-serilog)
11. [Configuration](#11-configuration)
12. [Project Structure Tree](#12-project-structure-tree)
13. [Getting Started](#13-getting-started)
14. [API Endpoints Reference](#14-api-endpoints-reference)
15. [Testing the API](#15-testing-the-api)
16. [Scalar API Reference](#16-scalar-api-reference)
17. [Supabase Dashboard Setup](#17-supabase-dashboard-setup)
18. [Key Concepts for Learning](#18-key-concepts-for-learning)
19. [Extending the Project](#19-extending-the-project)
20. [Packages Used](#20-packages-used)
21. [Troubleshooting](#21-troubleshooting)

---

## 1. Project Overview

### What This Project Is

**StoreDemoApiSupabase** es una API RESTful construida con .NET 10 que demuestra las mejores prácticas de arquitectura de software usando:

- **Clean Architecture** (Arquitectura Limpia) - Separación clara de responsabilidades
- **Minimal APIs** - Endpoints limpios y performant
- **Supabase** - Backend-as-a-Service para autenticación y base de datos PostgreSQL
- **FluentValidation** - Validación declarativa de requests
- **Serilog** - Logging estructurado

### What It Does

Esta API proporciona un sistema de gestión de productos (CRUD completo) con autenticación de usuarios:

```
✅ Registro y Login de usuarios (JWT)
✅ CRUD completo de productos
✅ Validación automática de requests
✅ Manejo centralizado de errores
✅ Logging estructurado
✅ Documentación automática OpenAPI
```

### Why Use This as a Starter

| Característica | Beneficio |
|---------------|-----------|
| **Clean Architecture** | Fácil de entender, testear y extender |
| **.NET 10** | Última versión con C# 14, primary constructors |
| **Supabase** | Backend listo para producción sin escribir SQL |
| **Minimal APIs** | Código mínimo, máximo rendimiento |
| **FluentValidation** | Validación robusta y mantenible |
| **Unit Tests** | 6 tests de ejemplo con xUnit y Moq |

> **Note:** The test project requires `dotnet restore` before running tests.

---

## 2. Architecture - Full Explanation

### Clean Architecture Layers

Clean Architecture es un patrón de diseño que organiza el código en capas concéntricas, donde cada capa tiene responsabilidades específicas y dependencias que solo apuntan hacia adentro.

```
┌─────────────────────────────────────────────────────────────┐
│                      API LAYER                              │
│   (Controllers, Endpoints, Middleware, Extensions)           │
│                                                             │
│  ┌───────────────────────────────────────────────────────┐  │
│  │                  APPLICATION LAYER                     │  │
│  │    (Services, DTOs, Interfaces, Validators)          │  │
│  │                                                        │  │
│  │  ┌─────────────────────────────────────────────────┐  │  │
│  │  │              DOMAIN LAYER                        │  │  │
│  │  │          (Entities - Pure POCOs)                │  │  │
│  │  └─────────────────────────────────────────────────┘  │  │
│  │                                                        │  │
│  └───────────────────────────────────────────────────────┘  │
│                                                             │
│  ┌───────────────────────────────────────────────────────┐  │
│  │               INFRASTRUCTURE LAYER                    │  │
│  │          (Supabase Implementation)                    │  │
│  └───────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

### Domain Layer (`Domain/Entities/`)

**¿Qué contiene?**
- `Product.cs` - Entidad de producto
- `User.cs` - Entidad de usuario

**¿Por qué es pura POCO?**
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Características clave:**
- **Sin dependencias de frameworks** - No hereda de ninguna clase base
- **Sin atributos de serialization** - Solo plain C# objects
- **Representa el modelo de negocio** - No está acoplada a Supabase, API, ni nada externo
- **Testeable** - Puedes crear instancias sin ningún setup

**¿Por qué es importante?**
El Domain Layer es el núcleo de tu aplicación. Si pudieras borrar todo excepto esta capa, deberías poder entender qué hace tu negocio.

### Application Layer (`Application/`)

**¿Qué contiene?**

| Carpeta | Contenido | Propósito |
|---------|-----------|-----------|
| `DTOs/` | RegisterRequest, LoginRequest, ProductResponse, etc. | Data Transfer Objects para comunicar capas |
| `Interfaces/` | IProductService, IProductRepository, IAuthService | Contratos que definen qué operaciones existen |
| `Services/` | ProductService, AuthService | Implementación de la lógica de negocio |
| `Validators/` | CreateProductRequestValidator, etc. | Reglas de validación declarativas |

**¿Por qué existe esta capa?**
```
┌─────────────────────────────────────┐
│         APPLICATION LAYER           │
├─────────────────────────────────────┤
│                                     │
│  DTOs ──────► Services ──────► Interfaces
│    │              │                │
│    │              │                │
│  Request    Lógica de        Contratos
│  Response   negocio          (abstracciones)
│                                     │
└─────────────────────────────────────┘
```

**El patrón de flujo:**
1. El endpoint recibe un DTO (Request)
2. Lo pasa al Service junto con interfaces
3. El Service ejecuta la lógica de negocio
4. El Service retorna un DTO (Response)

### Infrastructure Layer (`Infrastructure/`)

**¿Qué contiene?**
- `SupabaseProductRepository.cs` - Implementación del repositorio usando Supabase

**¿Por qué está separada?**
```
┌──────────────────────────────────────────────────┐
│            APPLICATION LAYER                      │
│   IProductRepository (interface)                 │
└──────────────────────────────────────────────────┘
                        │
                        │ implements
                        ▼
┌──────────────────────────────────────────────────┐
│           INFRASTRUCTURE LAYER                  │
│   SupabaseProductRepository (implementation)    │
└──────────────────────────────────────────────────┘
```

**Beneficio**: Si mañana quieres cambiar Supabase por Firebase, solo modificas Infrastructure. El resto de la aplicación no se entera.

### Api Layer (`Api/`)

**¿Qué contiene?**

| Carpeta | Contenido | Propósito |
|---------|-----------|-----------|
| `Endpoints/` | AuthEndpoints, ProductEndpoints | Definición de rutas HTTP |
| `Extensions/` | ServiceCollectionExtensions | Configuración de DI |
| `Middleware/` | ExceptionMiddleware | Manejo centralizado de errores |

**Responsabilidades:**
- Recibir HTTP requests
- Parsear y validar inputs
- Delegar a servicios de Application
- Retornar HTTP responses

---

## 3. Clean Architecture Diagram

### Request/Response Flow

```
╔═══════════════════════════════════════════════════════════════════╗
║                        REQUEST FLOW                                 ║
╠═══════════════════════════════════════════════════════════════════╣
║                                                                    ║
║   HTTP Request                                                      ║
║        │                                                            ║
║        ▼                                                            ║
║   ┌─────────────┐                                                  ║
║   │ API Layer   │  Endpoint recibe request                        ║
║   │ Endpoints   │  Aplica filtros (validation)                     ║
║   └──────┬──────┘                                                  ║
║          │                                                         ║
║          ▼                                                         ║
║   ┌─────────────┐                                                  ║
║   │ Application │  Service ejecuta lógica                          ║
║   │  Service    │  Mapea DTO → Domain Entity                      ║
║   └──────┬──────┘                                                  ║
║          │                                                         ║
║          ▼                                                         ║
║   ┌─────────────┐                                                  ║
║   │ Application │  Interface define contrato                       ║
║   │ Interface   │  (IProductRepository)                           ║
║   └──────┬──────┘                                                  ║
║          │                                                         ║
║          ▼                                                         ║
║   ┌─────────────┐                                                  ║
║   │Infrastructure│ Repository implementa acceso a datos            ║
║   │ Repository   │  Usa Supabase SDK                              ║
║   └──────┬──────┘                                                  ║
║          │                                                         ║
║          ▼                                                         ║
║   ┌─────────────┐                                                  ║
║   │  Supabase   │  PostgreSQL Database                             ║
║   │  Database   │  Auth & Storage                                 ║
║   └─────────────┘                                                  ║
║                                                                    ║
╚═══════════════════════════════════════════════════════════════════╝

╔═══════════════════════════════════════════════════════════════════╗
║                        RESPONSE FLOW                                ║
╠═══════════════════════════════════════════════════════════════════╣
║                                                                    ║
║   Supabase ◄── Repository retorna Domain Entity                    ║
║       │                                                            ║
║       ▼                                                            ║
║   Repository ◄── Mapea Model → Domain                            ║
║       │                                                            ║
║       ▼                                                            ║
║   Service ◄── Ejecuta lógica, mapea Domain → DTO                    ║
║       │                                                            ║
║       ▼                                                            ║
║   Endpoint ◄── Retorna DTO usando TypedResults                      ║
║       │                                                            ║
║       ▼                                                            ║
║   HTTP Response (JSON)                                              ║
║                                                                    ║
╚═══════════════════════════════════════════════════════════════════╝
```

### Dependency Rule

```
┌─────────────────────────────────────────────────────────────┐
│                     DEPENDENCY RULE                           │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│   API ──────────────► Application ──────────────► Domain     │
│      │                        │                     ▲        │
│      │                        │                     │        │
│      │                        └─────────────────────┘        │
│      │                                  │                    │
│      │                        (solo depende de interfaces)   │
│      ▼                                                      │
│   Infrastructure ──────────────────────────────────────────►│
│                                                              │
│   ▲                                                         │
│   │                                                         │
│   └──────────────────────────────────────┐                  │
│                                          │                  │
│         ( Infrastructure implementa      │                  │
│           las interfaces de Application  │                  │
│           pero NO importa Application )   │                  │
└─────────────────────────────────────────────────────────────┘
```

---

## 4. Each File - Purpose and Why

### Program.cs

**Ubicación**: `src/StoreDemoApiSupabase/Program.cs`

**¿Qué hace?**
```csharp
using Serilog;
using StoreDemoApiSupabase.Api.Endpoints;
using StoreDemoApiSupabase.Api.Extensions;
using StoreDemoApiSupabase.Api.Middleware;
using StoreDemoApiSupabase.Application.Services;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapProductEndpoints();
app.MapAuthEndpoints();

app.Run();
```

**¿Por qué existe?**
- Es el **punto de entrada** de toda la aplicación
- Configura el logging con Serilog ANTES de cualquier cosa
- Registra todos los servicios en el DI container
- Configura el middleware de excepciones
- Mapea todos los endpoints
- Inicia el servidor

**Conceptos clave:**
- `WebApplication.CreateBuilder()` - Pattern de configuración centralizado
- `builder.Host.UseSerilog()` - Reemplaza el logging default con Serilog
- `app.UseMiddleware<ExceptionMiddleware>()` - Middleware global para errores
- `app.MapXxxEndpoints()` - Extension methods para agrupar endpoints

---

### Domain/Entities/Product.cs

**Ubicación**: `src/StoreDemoApiSupabase/Domain/Entities/Product.cs`

```csharp
namespace StoreDemoApiSupabase.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**¿Por qué existe?**
- **Representa el modelo de dominio** - Cómo piensa tu negocio sobre un producto
- **POCO puro** - Sin atributos de Supabase, JSON, ni dependencias
- **Separación de concerns** - La entidad existe independientemente de cómo se almacena

**¿Por qué esta estructura?**
- `Id` - Identificador único
- `Name` - Requerido para el negocio
- `Price` - Decimal para precisión financiera
- `Description` - Opcional, permite null
- `CreatedAt` - Timestamps son estándar en domain entities

---

### Domain/Entities/User.cs

**Ubicación**: `src/StoreDemoApiSupabase/Domain/Entities/User.cs`

```csharp
namespace StoreDemoApiSupabase.Domain.Entities;

public class User
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

**¿Por qué existe?**
- **Modelo de dominio para usuario** - Info mínima que necesita el negocio
- **No contiene password** - El auth se maneja en Supabase, no en nuestra app
- **Id es string** - Supabase usa UUIDs como strings

---

### Application/DTOs/Auth/RegisterRequest.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/DTOs/Auth/RegisterRequest.cs`

```csharp
namespace StoreDemoApiSupabase.Application.DTOs.Auth;

public record RegisterRequest(
    string Email,
    string Password,
    string? Name = null
);
```

**¿Qué hace?**
- **Record type** - Inmutable por defecto, excelente para DTOs
- **Representa el request** de registro enviado por el cliente

**¿Por qué es un record?**
```csharp
// Un record es inmutable:
var request = new RegisterRequest("test@email.com", "password123");
request.Email = "other@email.com"; // ❌ Error de compilación!

// Pero puedes crear uno nuevo con "with":
var modified = request with { Email = "other@email.com" }; // ✅ Válido
```

**¿Por qué Name es opcional?**
- Supabase Auth no requiere name para registrar
- El `= null` lo hace nullable con valor por defecto null

---

### Application/DTOs/Auth/LoginRequest.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/DTOs/Auth/LoginRequest.cs`

```csharp
namespace StoreDemoApiSupabase.Application.DTOs.Auth;

public record LoginRequest(
    string Email,
    string Password
);
```

**¿Qué hace?**
- DTO para el endpoint de login
- Solo requiere Email y Password
- Inmutable como todos los records

---

### Application/DTOs/Auth/AuthResponse.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/DTOs/Auth/AuthResponse.cs`

```csharp
namespace StoreDemoApiSupabase.Application.DTOs.Auth;

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    string TokenType,
    int ExpiresIn,
    UserDto User
);

public record UserDto(
    string Id,
    string Email
);
```

**¿Qué hace?**
- **Respuesta estándar OAuth/JWT** - Lo que retorna Supabase Auth
- Incluye tokens para que el cliente se autentique en requests futuros
- Incluye info del usuario

**Estructura:**
- `AccessToken` - JWT para autenticación (usado en headers `Authorization: Bearer`)
- `RefreshToken` - Token para renovar el access token cuando expire
- `TokenType` - Siempre "Bearer"
- `ExpiresIn` - Segundos hasta que expire el access token
- `User` - DTO anidado con info del usuario

---

### Application/DTOs/Auth/UserResponse.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/DTOs/Auth/UserResponse.cs`

```csharp
namespace StoreDemoApiSupabase.Application.DTOs.Auth;

public record UserResponse(
    string Id,
    string Email,
    DateTime CreatedAt
);
```

**¿Qué hace?**
- DTO para retornar info del usuario actual (`/auth/me`)
- Incluye el timestamp de creación

---

### Application/DTOs/ProductResponse.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/DTOs/ProductResponse.cs`

```csharp
namespace StoreDemoApiSupabase.Application.DTOs;

public record ProductResponse(
    int Id,
    string Name,
    decimal Price,
    string? Description,
    DateTime CreatedAt
);
```

**¿Qué hace?**
- DTO para retornar productos al cliente
- Coincide con la estructura de la entidad Product

---

### Application/DTOs/CreateProductRequest.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/DTOs/CreateProductRequest.cs`

```csharp
namespace StoreDemoApiSupabase.Application.DTOs;

public record CreateProductRequest(
    string Name,
    decimal Price,
    string? Description
);
```

**¿Qué hace?**
- DTO para crear un nuevo producto
- `Name` y `Price` son requeridos
- `Description` es opcional

---

### Application/DTOs/UpdateProductRequest.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/DTOs/UpdateProductRequest.cs`

```csharp
namespace StoreDemoApiSupabase.Application.DTOs;

public record UpdateProductRequest(
    string Name,
    decimal Price,
    string? Description
);
```

**¿Qué hace?**
- DTO para actualizar un producto existente
- Misma estructura que CreateProductRequest
- En un sistema real, el ID vendría en la URL, no en el body

---

### Application/Interfaces/IProductService.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Interfaces/IProductService.cs`

```csharp
using StoreDemoApiSupabase.Application.DTOs;

namespace StoreDemoApiSupabase.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
```

**¿Qué hace?**
- **Contrato/Interface** - Define qué operaciones puede hacer la capa de API
- **Abstracción** - La API no sabe cómo está implementado el servicio
- **Testeabilidad** - Puedes hacer mock de esta interfaz en tests

**¿Por qué existe?**
```
┌─────────────┐         ┌─────────────────┐
│   Endpoint  │ ──────► │ IProductService │ ──────► Implementation
│             │         │   (interface)   │
└─────────────┘         └─────────────────┘
                              ▲
                              │
                    ┌─────────┴─────────┐
                    │ ProductService    │
                    │ (la impl real)   │
                    └───────────────────┘
```

Sin la interfaz, el Endpoint tendría una dependencia directa a ProductService. Con la interfaz:
1. El Endpoint depende de la abstracción (IProductService)
2. El Service implementa la abstracción
3. En tests, puedes inyectar un mock

---

### Application/Interfaces/IProductRepository.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Interfaces/IProductRepository.cs`

```csharp
using StoreDemoApiSupabase.Domain.Entities;

namespace StoreDemoApiSupabase.Application.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Product> CreateAsync(Product product, CancellationToken ct = default);
    Task<Product?> UpdateAsync(int id, Product product, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
```

**¿Qué hace?**
- **Contrato para acceso a datos** - Define operaciones CRUD
- **Usa Domain Entities** - Trabaja con Product, no con DTOs
- **Separación de concerns** - El Service no sabe cómo se persisten los datos

**Patrón Repository:**
```
┌──────────────┐    ┌───────────────────┐    ┌──────────────────┐
│   Service    │───►│ IProductRepository│───►│ Implementation   │
│              │    │   (interface)     │    │ SupabaseProduct  │
└──────────────┘    └───────────────────┘    │ Repository       │
                                             └──────────────────┘
                                                    │
                                                    ▼
                                              ┌──────────┐
                                              │ Supabase │
                                              └──────────┘
```

---

### Application/Interfaces/IAuthService.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Interfaces/IAuthService.cs`

```csharp
using StoreDemoApiSupabase.Application.DTOs.Auth;

namespace StoreDemoApiSupabase.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task LogoutAsync(CancellationToken ct = default);
    Task<UserResponse?> GetCurrentUserAsync(CancellationToken ct = default);
}
```

**¿Qué hace?**
- **Contrato para autenticación** - Define operaciones de auth
- **Register/Login/Logout/GetCurrentUser** - Operaciones CRUD para usuarios

---

### Application/Services/AuthService.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Services/AuthService.cs`

```csharp
using StoreDemoApiSupabase.Application.DTOs.Auth;
using StoreDemoApiSupabase.Application.Interfaces;
using Supabase;

namespace StoreDemoApiSupabase.Application.Services;

public class AuthService(Client client, ILogger<AuthService> logger) : IAuthService
{
    private readonly ILogger<AuthService> _logger = logger;

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Registering user {Email}", request.Email);

        var session = await client.Auth.SignUp(request.Email, request.Password);

        return new AuthResponse(
            session.AccessToken,
            session.RefreshToken,
            session.TokenType,
            (int)session.ExpiresIn,
            new UserDto(session.User!.Id, session.User.Email!)
        );
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Logging in user {Email}", request.Email);

        var session = await client.Auth.SignIn(request.Email, request.Password);

        return new AuthResponse(
            session.AccessToken,
            session.RefreshToken,
            session.TokenType,
            (int)session.ExpiresIn,
            new UserDto(session.User!.Id, session.User.Email!)
        );
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Logging out user");
        await client.Auth.SignOut();
    }

    public async Task<UserResponse?> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var session = client.Auth.CurrentSession;
        if (session?.User == null) return null;

        return new UserResponse(
            session.User.Id,
            session.User.Email!,
            session.User.CreatedAt
        );
    }
}
```

**¿Qué hace?**
- **Implementa IAuthService** - Lógica de negocio para autenticación
- **Usa Supabase Client** - Para interactuar con Supabase Auth
- **Primary Constructor** - C# 12 feature, injected dependencies

**Primary Constructor:**
```csharp
// Esta sintaxis:
public class AuthService(Client client, ILogger<AuthService> logger) : IAuthService

// Es equivalente a:
public class AuthService : IAuthService
{
    private readonly Client _client;
    private readonly ILogger<AuthService> _logger;
    
    public AuthService(Client client, ILogger<AuthService> logger)
    {
        _client = client;
        _logger = logger;
    }
}
```

---

### Application/Services/ProductService.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Services/ProductService.cs`

```csharp
using StoreDemoApiSupabase.Application.DTOs;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Domain.Entities;

namespace StoreDemoApiSupabase.Application.Services;

public class ProductService(ILogger<ProductService> logger, IProductRepository repository) : IProductService
{
    private readonly ILogger<ProductService> _logger = logger;
    private readonly IProductRepository _repository = repository;

    public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Getting all products");
        var products = await _repository.GetAllAsync(ct);
        return products.Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Description, p.CreatedAt));
    }

    public async Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting product {ProductId}", id);
        var product = await _repository.GetByIdAsync(id, ct);
        if (product is null) return null;
        return new ProductResponse(product.Id, product.Name, product.Price, product.Description, product.CreatedAt);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Creating product {ProductName}", request.Name);
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };
        var created = await _repository.CreateAsync(product, ct);
        return new ProductResponse(created.Id, created.Name, created.Price, created.Description, created.CreatedAt);
    }

    public async Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating product {ProductId}", id);
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description
        };
        var updated = await _repository.UpdateAsync(id, product, ct);
        if (updated is null) return null;
        return new ProductResponse(updated.Id, updated.Name, updated.Price, updated.Description, updated.CreatedAt);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Deleting product {ProductId}", id);
        return await _repository.DeleteAsync(id, ct);
    }
}
```

**¿Qué hace?**
- **Orquesta el flujo** entre DTOs y Domain Entities
- **Loggea operaciones** para debugging
- **Mapea datos** entre capas

**Patrón de mapping:**
```csharp
// Request (DTO) → Domain Entity → Repository → Domain Entity → Response (DTO)
CreateProductRequest (DTO)
    ↓
Product (Domain)
    ↓
repository.CreateAsync(Product)
    ↓
Product (Domain回来)
    ↓
ProductResponse (DTO)
```

---

### Application/Validators/RegisterRequestValidator.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Validators/RegisterRequestValidator.cs`

```csharp
using FluentValidation;
using StoreDemoApiSupabase.Application.DTOs.Auth;

namespace StoreDemoApiSupabase.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");
    }
}
```

**¿Qué hace?**
- **Reglas de validación declarativas** para RegisterRequest
- **Chain de validaciones** - FluentValidation permite encadenar reglas

**¿Por qué FluentValidation y no Data Annotations?**
```
Data Annotations:
    [Required]
    [EmailAddress]
    public string Email { get; set; }

FluentValidation:
    RuleFor(x => x.Email)
        .NotEmpty().WithMessage("Email is required")
        .EmailAddress().WithMessage("Invalid email format");
```

| Aspecto | Data Annotations | FluentValidation |
|---------|------------------|------------------|
| Reusabilidad | Difícil | Fácil |
| Testing | Difícil | Fácil |
| Mensajes | Atributos | Métodos fluidos |
| Validación compleja | If/else | Encadenable, composable |
| Separation of Concerns | ❌ | ✅ |

---

### Application/Validators/LoginRequestValidator.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Validators/LoginRequestValidator.cs`

```csharp
using FluentValidation;
using StoreDemoApiSupabase.Application.DTOs.Auth;

namespace StoreDemoApiSupabase.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
```

**¿Qué hace?**
- Valida LoginRequest
- Email con formato válido
- Password no vacío

---

### Application/Validators/CreateProductRequestValidator.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Validators/CreateProductRequestValidator.cs`

```csharp
using FluentValidation;
using StoreDemoApiSupabase.Application.DTOs;

namespace StoreDemoApiSupabase.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(255);
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0");
    }
}
```

**¿Qué hace?**
- `Name` - Requerido, máximo 255 caracteres
- `Price` - Mayor a 0 (no precios negativos ni gratis)

---

### Application/Validators/UpdateProductRequestValidator.cs

**Ubicación**: `src/StoreDemoApiSupabase/Application/Validators/UpdateProductRequestValidator.cs`

```csharp
using FluentValidation;
using StoreDemoApiSupabase.Application.DTOs;

namespace StoreDemoApiSupabase.Application.Validators;

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(255);
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0");
    }
}
```

**¿Qué hace?**
- Mismas reglas que CreateProductRequestValidator
- Reutilización posible pero intencionalmente separadas para independiencia

---

### Infrastructure/Data/Repositories/SupabaseProductRepository.cs

**Ubicación**: `src/StoreDemoApiSupabase/Infrastructure/Data/Repositories/SupabaseProductRepository.cs`

```csharp
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Domain.Entities;

namespace StoreDemoApiSupabase.Infrastructure.Data.Repositories;

[Table("products")]
public class ProductModel : BaseModel
{
    [PrimaryKey("id", false)]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("price")]
    public decimal Price { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}

public static class ProductMapper
{
    public static Product ToDomain(this ProductModel m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        Price = m.Price,
        Description = m.Description,
        CreatedAt = m.CreatedAt
    };

    public static ProductModel ToModel(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Price = p.Price,
        Description = p.Description,
        CreatedAt = p.CreatedAt
    };
}

public class SupabaseProductRepository(Supabase.Client client) : IProductRepository
{
    private readonly Supabase.Client _client = client;

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default)
    {
        var response = await _client.From<ProductModel>().Select("*").Get();
        return response.Models.Select(m => m.ToDomain());
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var response = await _client.From<ProductModel>().Where(m => m.Id == id).Single();
        return response?.ToDomain();
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken ct = default)
    {
        var model = product.ToModel();
        var response = await _client.From<ProductModel>().Insert(model);
        return response.Models.First().ToDomain();
    }

    public async Task<Product?> UpdateAsync(int id, Product product, CancellationToken ct = default)
    {
        var response = await _client.From<ProductModel>().Where(m => m.Id == id).Single();
        if (response == null) return null;

        response.Name = product.Name;
        response.Price = product.Price;
        response.Description = product.Description;

        var updated = await response.Update<ProductModel>();
        return updated.Models.First().ToDomain();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await _client.From<ProductModel>().Where(m => m.Id == id).Single();
        if (response == null) return false;

        await response.Delete<ProductModel>();
        return true;
    }
}
```

**¿Qué hace?**
- **ProductModel** - Modelo de Supabase con atributos de mapping
- **ProductMapper** - Extensiones para convertir entre ProductModel y Product (Domain)
- **SupabaseProductRepository** - Implementación concreta de IProductRepository

**¿Por qué la separación ProductModel vs Product?**

```
┌─────────────────────────────────────────────────────────────┐
│                     PRODUCT MODEL (Supabase)                 │
│  [Table("products")]                                         │
│  [PrimaryKey("id", false)]                                   │
│  - Attributes de Supabase                                    │
│  - Acoplado al SDK de Supabase                               │
└─────────────────────────────────────────────────────────────┘
                            │
                            │ ToDomain() / ToModel()
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                     PRODUCT (Domain)                         │
│  - POCO puro                                                  │
│  - Sin dependencias                                           │
│  - Representa el negocio                                      │
└─────────────────────────────────────────────────────────────┘
```

**Patrones usados:**
1. **Repository Pattern** - Abstrae el acceso a datos
2. **Mapper Pattern** - Convierte entre modelos
3. **Extension Methods** - `ToDomain()`, `ToModel()`

---

### Api/Endpoints/AuthEndpoints.cs

**Ubicación**: `src/StoreDemoApiSupabase/Api/Endpoints/AuthEndpoints.cs`

```csharp
using StoreDemoApiSupabase.Application.DTOs.Auth;
using StoreDemoApiSupabase.Application.Interfaces;

namespace StoreDemoApiSupabase.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/auth")
            .WithTags("Authentication");

        group.MapPost("/register", async (RegisterRequest request, IAuthService authService, CancellationToken ct) =>
        {
            var response = await authService.RegisterAsync(request, ct);
            return Results.Created($"/auth/me", response);
        })
        .WithName("Register")
        .AddFluentValidationFilter<RegisterRequest>();

        group.MapPost("/login", async (LoginRequest request, IAuthService authService, CancellationToken ct) =>
        {
            var response = await authService.LoginAsync(request, ct);
            return Results.Ok(response);
        })
        .WithName("Login")
        .AddFluentValidationFilter<LoginRequest>();

        group.MapPost("/logout", async (IAuthService authService, CancellationToken ct) =>
        {
            await authService.LogoutAsync(ct);
            return Results.NoContent();
        })
        .WithName("Logout");

        group.MapGet("/me", async (IAuthService authService, CancellationToken ct) =>
        {
            var user = await authService.GetCurrentUserAsync(ct);
            return user is null ? Results.Unauthorized() : Results.Ok(user);
        })
        .WithName("GetCurrentUser");
    }
}
```

**¿Qué hace?**
- **Extension Method** - `MapAuthEndpoints(this WebApplication app)` permite encadenar en Program.cs
- **MapGroup** - Agrupa endpoints bajo `/auth`
- **MapPost/MapGet** - Define métodos HTTP y rutas
- **Results.Created/Ok/NoContent** - TypedResults para respuestas tipadas

**¿Por qué extension method?**
```csharp
// En Program.cs:
app.MapAuthEndpoints(); // Limpio y legible
app.MapProductEndpoints();

// En lugar de:
AuthEndpoints.MapAuthEndpoints(app);
ProductEndpoints.MapProductEndpoints(app);
```

---

### Api/Endpoints/ProductEndpoints.cs

**Ubicación**: `src/StoreDemoApiSupabase/Api/Endpoints/ProductEndpoints.cs`

```csharp
using StoreDemoApiSupabase.Application.DTOs;
using StoreDemoApiSupabase.Application.Interfaces;

namespace StoreDemoApiSupabase.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/products")
            .WithTags("Products");

        group.MapGet("/", async (IProductService service, CancellationToken ct) =>
        {
            var products = await service.GetAllAsync(ct);
            return products.Any() ? Results.Ok(products) : Results.NoContent();
        })
        .WithName("GetProducts");

        group.MapGet("/{id:int}", async (int id, IProductService service, CancellationToken ct) =>
        {
            var product = await service.GetByIdAsync(id, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        })
        .WithName("GetProductById");

        group.MapPost("/", async (CreateProductRequest request, IProductService service, CancellationToken ct) =>
        {
            var product = await service.CreateAsync(request, ct);
            return Results.Created($"/products/{product.Id}", product);
        })
        .WithName("CreateProduct")
        .AddFluentValidationFilter<CreateProductRequest>();

        group.MapPut("/{id:int}", async (int id, UpdateProductRequest request, IProductService service, CancellationToken ct) =>
        {
            var product = await service.UpdateAsync(id, request, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        })
        .WithName("UpdateProduct")
        .AddFluentValidationFilter<UpdateProductRequest>();

        group.MapDelete("/{id:int}", async (int id, IProductService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteProduct");
    }
}
```

**¿Qué hace?**
- **CRUD completo** para productos
- **/{id:int}** - Constraint de tipo, solo acepta enteros
- **AddFluentValidationFilter** - Valida requests automáticamente

---

### Api/Endpoints/FluentValidationFilter.cs

**Ubicación**: `src/StoreDemoApiSupabase/Api/Endpoints/FluentValidationFilter.cs`

```csharp
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace StoreDemoApiSupabase.Api.Endpoints;

public class FluentValidationFilter<TRequest> : IEndpointFilter where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (context.HttpContext.RequestServices.GetService(typeof(IValidator<TRequest>)) is not IValidator<TRequest> validator) 
            return await next(context);

        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();
        if (request == null) return await next(context);

        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
            return Results.BadRequest(result.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        return await next(context);
    }
}

public static class FluentValidationFilterExtensions
{
    public static RouteHandlerBuilder AddFluentValidationFilter<TRequest>(this RouteHandlerBuilder builder) where TRequest : class
    {
        builder.AddEndpointFilter<FluentValidationFilter<TRequest>>();
        return builder;
    }
}
```

**¿Qué hace?**
- **IEndpointFilter** - Interface de ASP.NET Core para filtros de endpoints
- **Intercepta antes de ejecutar** el handler del endpoint
- **Valida el request** usando FluentValidation
- **Retorna 400 Bad Request** si la validación falla

**¿Cómo funciona?**
```
Request arrives
      │
      ▼
┌─────────────────────────────────┐
│ FluentValidationFilter          │
│ 1. Get validator from DI         │
│ 2. Get request from arguments    │
│ 3. Validate                      │
│ 4. If invalid → 400 Bad Request │
│ 5. If valid → next()             │
└─────────────────────────────────┘
      │
      ▼
┌─────────────────────────────────┐
│ Endpoint Handler                │
│ (la lógica real)                 │
└─────────────────────────────────┘
```

**Extension method para sintaxis limpia:**
```csharp
// Sin extension:
builder.AddEndpointFilter<FluentValidationFilter<CreateProductRequest>>();

// Con extension:
builder.AddFluentValidationFilter<CreateProductRequest>();
```

---

### Api/Middleware/ExceptionMiddleware.cs

**Ubicación**: `src/StoreDemoApiSupabase/Api/Middleware/ExceptionMiddleware.cs`

```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StoreDemoApiSupabase.Api.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var (statusCode, title) = exception switch
        {
            ArgumentException => (400, "Bad Request"),
            KeyNotFoundException => (404, "Not Found"),
            _ => (500, "Internal Server Error")
        };

        context.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message
        };
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
```

**¿Qué hace?**
- **Middleware global** - Catchea TODAS las excepciones no manejadas
- **Loggea el error** - Para debugging
- **Mapea a HTTP status codes** según el tipo de excepción
- **Retorna ProblemDetails** - Formato estándar RFC 7807

**Patrón Exception → HTTP Status:**
```csharp
ArgumentException → 400 Bad Request
KeyNotFoundException → 404 Not Found  
Exception (other) → 500 Internal Server Error
```

**ProblemDetails (RFC 7807):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Email is required",
  "traceId": "00-abc123-def456-00"
}
```

---

### Api/Extensions/ServiceCollectionExtensions.cs

**Ubicación**: `src/StoreDemoApiSupabase/Api/Extensions/ServiceCollectionExtensions.cs`

```csharp
using FluentValidation;
using StoreDemoApiSupabase.Application.DTOs.Auth;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Application.Services;
using StoreDemoApiSupabase.Application.Validators;
using StoreDemoApiSupabase.Infrastructure.Data.Repositories;

namespace StoreDemoApiSupabase.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var supabaseUrl = configuration["Supabase:Url"]!;
        var supabaseKey = configuration["Supabase:Key"]!;

        var client = new Supabase.Client(supabaseUrl, supabaseKey);
        client.InitializeAsync().GetAwaiter().GetResult();

        services.AddSingleton(client);

        services.AddScoped<IProductRepository, SupabaseProductRepository>();
        services.AddScoped<IProductService, ProductService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();

        return services;
    }
}
```

**¿Qué hace?**
- **Extension method** para IServiceCollection
- **Inicializa Supabase Client** - Con URL y Key de config
- **Registra servicios** con sus lifetimes:
  - `Singleton` - Supabase Client (uno solo para toda la app)
  - `Scoped` - Services y Repositories (uno por request)

**Patrón Singleton vs Scoped:**
```
Singleton: Una instancia para TODA la vida de la app
Scoped: Una instancia por REQUEST HTTP
```

**¿Por qué Supabase Client es Singleton?**
- La conexión se mantiene abierta
- Mantiene el estado de autenticación
- Es thread-safe

---

### appsettings.json

**Ubicación**: `src/StoreDemoApiSupabase/appsettings.json`

```json
{
  "Supabase": {
    "Url": "http://127.0.0.1:54321",
    "Key": "sb_publishable_ACJWlzQHlZjBrEguHvfOxg_3BJgxAaH"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**¿Qué contiene?**
- `Supabase:Url` - URL del proyecto Supabase
- `Supabase:Key` - Publishable key (segura para usar en cliente)
- `Logging` - Configuración de log levels
- `AllowedHosts` - Para CORS en producción

---

### appsettings.Development.json

**Ubicación**: `src/StoreDemoApiSupabase/appsettings.Development.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  }
}
```

**¿Qué hace?**
- **Sobreescribe appsettings.json** solo en Development
- **LogLevel.Debug** - Más detalles para development
- Merge automático: los valores se sobreescriben, los otros se heredan

---

### StoreDemoApiSupabase.http

**Ubicación**: `src/StoreDemoApiSupabase/StoreDemoApiSupabase.http`

```http
### ============================================
### AUTH - REGISTER
### ============================================
POST http://localhost:5000/auth/register
Content-Type: application/json

{
  "email": "test@example.com",
  "password": "Test123!",
  "name": "Test User"
}
```

**¿Qué hace?**
- **VS Code REST Client** - Permite probar endpoints desde el editor
- Click derecho → "Send Request" o usar extensión REST Client
- **No requiere Postman/Insomnia**

---

### .csproj File

**Ubicación**: `src/StoreDemoApiSupabase/StoreDemoApiSupabase.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RootNamespace>StoreDemoApiSupabase</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="FluentValidation" Version="11.9.0" />
    <PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.0" />
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.5" />
    <PackageReference Include="Serilog.AspNetCore" Version="8.0.1" />
    <PackageReference Include="Serilog.Sinks.Console" Version="6.0.0" />
    <PackageReference Include="Serilog.Sinks.File" Version="6.0.0" />
    <PackageReference Include="Supabase" Version="1.1.1" />
  </ItemGroup>
</Project>
```

**¿Qué hace?**
- **SDK Web** - Microsoft.NET.Sdk.Web incluye ASP.NET Core
- **TargetFramework net10.0** - .NET 10
- **Nullable enable** - Nullable reference types
- **ImplicitUsings** - Global using statements automáticas

---

## 5. Supabase Integration

### What is Supabase?

**Supabase** es una alternativa open-source a Firebase que proporciona:

| Servicio | Descripción |
|----------|-------------|
| **PostgreSQL** | Base de datos relacional potente |
| **Auth** | Autenticación con email, OAuth, JWT |
| **Realtime** | Subscriptions a cambios en datos |
| **Storage** | Almacenamiento de archivos |
| **Edge Functions** | Serverless functions |

**Analogía simple:**
```
Firebase = BaaS (Backend as a Service) de Google
Supabase = BaaS pero con PostgreSQL (relacional, SQL potente)
```

### How This Project Connects to Supabase

**Configuración en ServiceCollectionExtensions:**
```csharp
var supabaseUrl = configuration["Supabase:Url"]!;
var supabaseKey = configuration["Supabase:Key"]!;

var client = new Supabase.Client(supabaseUrl, supabaseKey);
client.InitializeAsync().GetAwaiter().GetResult();

services.AddSingleton(client);
```

**¿Por qué InitializeAsync().GetAwaiter().GetResult()?**
```csharp
// InitializeAsync es async pero no tenemos acceso a async en Startup
// GetAwaiter().GetResult() bloquea hasta que termine

// Alternativas:
// 1. Sync initialization (como aquí)
// 2. Lazy initialization en cada request
// 3. Background initialization con semaphore
```

### ProductModel vs Domain Entity Separation

**Problema:** Supabase necesita atributos para mapear a tablas:
```csharp
[Table("products")]
[PrimaryKey("id", false)]
public class ProductModel : BaseModel { ... }
```

**Pero** el Domain Layer no debería depender de Supabase.

**Solución:** Dos modelos separados con Mapper:

```
┌─────────────────────────────────────────────────────────────┐
│  API Layer                                                    │
│  - Recibe CreateProductRequest (DTO)                         │
│  - Pasa al Service                                           │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│  Service Layer                                               │
│  - Convierte DTO → Product (Domain)                         │
│  - Pasa al Repository                                        │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│  Repository Layer                                            │
│  - Convierte Product (Domain) → ProductModel (Supabase)     │
│  - Operations con Supabase client                           │
│  - Convierte ProductModel → Product (Domain)                │
└─────────────────────────────────────────────────────────────┘
```

### Supabase Auth Flow

**Registro:**
```
Cliente → POST /auth/register → AuthService → client.Auth.SignUp()
                                            ↓
                                    Supabase crea usuario
                                            ↓
                                    Retorna Session (JWT)
                                            ↓
Cliente ← 201 Created + AuthResponse (JWT)
```

**Login:**
```
Cliente → POST /auth/login → AuthService → client.Auth.SignIn()
                                          ↓
                                  Supabase valida credenciales
                                          ↓
                                  Retorna Session (JWT)
                                          ↓
Cliente ← 200 OK + AuthResponse (JWT)
```

**Usar el JWT en requests autenticadas:**
```
GET /products (Endpoint requiere auth)
Headers: Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
                      │
                      ▼
              Supabase valida JWT
                      │
                      ▼
              Si válido → Ejecuta endpoint
              Si inválido → 401 Unauthorized
```

### Configure for Local Supabase vs Cloud

**Local (Supabase CLI):**
```json
{
  "Supabase": {
    "Url": "http://127.0.0.1:54321",
    "Key": "sb_publishable_ACJWlzQHlZjBrEguHvfOxg_3BJgxAaH"
  }
}
```

**Cloud (supabase.com):**
```json
{
  "Supabase": {
    "Url": "https://xxxxx.supabase.co",
    "Key": "eyJhbGciOiJIUzI1NiIs..." (tu anon key de dashboard)
  }
}
```

---

## 6. Authentication Flow

### How Register Works

```
1. Cliente envía POST /auth/register
   Body: { "email": "user@test.com", "password": "password123" }

2. FluentValidationFilter valida el request
   - Email no vacío y formato válido
   - Password mínimo 6 caracteres

3. Endpoint handler llama authService.RegisterAsync(request)

4. AuthService llama client.Auth.SignUp(email, password)
   - Supabase crea usuario en auth.users
   - Supabase genera JWT (access_token)
   - Supabase genera refresh_token

5. AuthService retorna AuthResponse
   {
     "accessToken": "eyJhbGciOiJIUzI1NiIs...",
     "refreshToken": "abc123...",
     "tokenType": "Bearer",
     "expiresIn": 3600,
     "user": { "id": "uuid", "email": "user@test.com" }
   }

6. Cliente almacena accessToken para futuras requests
```

### How Login Works

```
1. Cliente envía POST /auth/login
   Body: { "email": "user@test.com", "password": "password123" }

2. Endpoint handler llama authService.LoginAsync(request)

3. AuthService llama client.Auth.SignIn(email, password)
   - Supabase valida email + password
   - Si válido, genera nueva Session

4. AuthService retorna AuthResponse (mismo formato que register)

5. Cliente recibe JWT
```

### How JWT Tokens Are Returned

Supabase usa OAuth 2.0 con JWT:

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "abc123-def456-ghi789",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

**El JWT contiene:**
```json
{
  "sub": "user-uuid",
  "email": "user@test.com",
  "iat": 1234567890,
  "exp": 1234571490
}
```

### How the Client Uses the Access Token

**Para requests autenticadas, el cliente envía:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**El servidor valida:**
1. Firma del JWT (usando la key de Supabase)
2. Expiración (exp claim)
3. Emisor (supabase project)

### Logout Flow

```
1. Cliente envía POST /auth/logout
   Headers: Authorization: Bearer <token>

2. Endpoint llama authService.LogoutAsync()

3. AuthService llama client.Auth.SignOut()
   - Invalida la sesión en Supabase
   - El token deja de ser válido

4. Retorna 204 No Content
```

### Getting Current User

```
1. Cliente envía GET /auth/me
   Headers: Authorization: Bearer <token>

2. AuthService accede client.Auth.CurrentSession
   - Lee la sesión activa del Supabase Client

3. Si existe sesión → retorna UserResponse
   Si no existe → retorna 401 Unauthorized
```

---

## 7. Minimal APIs Pattern

### Why Minimal APIs (vs Controllers)

**Controladores MVC tradicionales:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        var products = await _service.GetAllAsync();
        return Ok(products);
    }
}
```

**Minimal APIs:**
```csharp
app.MapGet("/products", async (IProductService service) =>
{
    var products = await service.GetAllAsync();
    return products.Any() ? Results.Ok(products) : Results.NoContent();
})
.WithName("GetProducts");
```

**Comparación:**

| Aspecto | Controllers | Minimal APIs |
|---------|-------------|--------------|
| Código boilerplate | Más | Menos |
| Archivos | Más (1 por controlador) | Menos (endpoints agrupados) |
| Attributes | Muchos | Pocos o ninguno |
| Routing | Conventions + Attributes | Explicit |
| Performance | Igual | Ligéramente mejor |
| Testabilidad | Fácil | Fácil |

### MapGroup Usage

```csharp
var group = app.MapGroup("/products")
    .WithTags("Products");

group.MapGet("/", ...);      // GET /products
group.MapGet("/{id:int}", ...); // GET /products/1
group.MapPost("/", ...);     // POST /products
```

**Beneficios:**
- **Agrupación** - Routes comparten prefijo y tags
- **DRY** - No repetimos `/products` en cada endpoint
- **Filtros compartidos** - Se pueden aplicar a todo el grupo

### RouteHandlerBuilder and Fluent Chaining

```csharp
group.MapPost("/", async (CreateProductRequest request, IProductService service, CancellationToken ct) =>
{
    var product = await service.CreateAsync(request, ct);
    return Results.Created($"/products/{product.Id}", product);
})
.WithName("CreateProduct")
.WithTags("Products")
.AddFluentValidationFilter<CreateProductRequest>();
```

**Chain de métodos:**
```
MapPost() returns RouteHandlerBuilder
    │
    ├──► WithName() - Nombre para OpenAPI
    ├──► WithTags() - Tags para documentación
    ├──► AddFluentValidationFilter() - Filtro de validación
    │
    └──► (implicit) → route handler
```

### Why TypedResults Instead of Results

```csharp
// ❌ Results (no tipado)
return Results.Ok(products);

// ✅ TypedResults (tipado)
return Results.Ok(products); // También typed!
```

**TypedResults vs Results:**
```csharp
// Ambos son "typed", pero:

// Results - factory methods
IActionResult MyEndpoint() => Results.Ok(data);

// TypedResults -返回值 específico
IResult MyEndpoint() => TypedResults.Ok(data);
```

**¿Por qué importa?**
- `TypedResults` implementa `IResult` directamente
- Mejor rendimiento (menos abstracción)
- OpenAPI genera schemas más precisos

---

## 8. FluentValidation

### How It Works

**Flujo de validación:**
```
Request llega al endpoint
        │
        ▼
FluentValidationFilter.InvokeAsync()
        │
        ├──► Obtiene IValidator<T> del DI
        │
        ├──►Llama validator.ValidateAsync(request)
        │
        ├──► Si IsValid = false
        │         │
        │         ▼
        │    Results.BadRequest(errors)
        │
        └──► Si IsValid = true
                  │
                  ▼
             next(context) → Endpoint handler
```

### The Validator Pattern

```csharp
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");
    }
}
```

**Chaining:**
```csharp
RuleFor(x => x.Email)
    .NotEmpty()           // 1. No vacío
    .WithMessage("...")   // 2. Mensaje personalizado
    .EmailAddress()       // 3. Formato válido
    .WithMessage("...");  // 4. Mensaje personalizado
```

### IEndpointFilter for Automatic Validation

```csharp
public class FluentValidationFilter<TRequest> : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context, 
        EndpointFilterDelegate next)
    {
        // 1. Obtener validador del DI
        var validator = context.HttpContext.RequestServices
            .GetService(typeof(IValidator<TRequest>)) as IValidator<TRequest>;
        
        if (validator == null) return await next(context);

        // 2. Obtener request de los argumentos
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();
        if (request == null) return await next(context);

        // 3. Validar
        var result = await validator.ValidateAsync(request);
        
        // 4. Si inválido, retornar 400
        if (!result.IsValid)
            return Results.BadRequest(result.Errors.Select(...));

        // 5. Si válido, continuar
        return await next(context);
    }
}
```

**Registrar en DI:**
```csharp
services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
```

### Why FluentValidation over Data Annotations

| Aspecto | Data Annotations | FluentValidation |
|---------|------------------|------------------|
| Ubicación | En el modelo | En validators separados |
| Reusabilidad | Difícil | Fácil |
| Testing | Mezclado | Unit test fácil |
| Mensajes | Atributos | Métodos fluidos |
| Validación compleja | If/else | Encadenable, composable |
| Performance | Runtime | Compile-time (partial) |
| Separation of Concerns | ❌ | ✅ |

**Ejemplo de validación compleja en FluentValidation:**
```csharp
RuleFor(x => x.Password)
    .NotEmpty()
    .MinimumLength(8)
    .WithMessage("Password must be at least 8 characters")
    .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter")
    .Matches("[a-z]").WithMessage("Password must contain a lowercase letter")
    .Matches("[0-9]").WithMessage("Password must contain a number")
    .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain a special character");
```

---

## 9. Error Handling

### ExceptionMiddleware Explained

```csharp
public class ExceptionMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // Ejecuta el siguiente middleware
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }
}
```

**¿Por qué try/catch a nivel middleware?**
- **Global** - Catchea cualquier excepción no manejada
- **Centralizado** - Un solo lugar para logging y response
- **Consistente** - Siempre retorna el mismo formato de error

### ProblemDetails (RFC 7807) Explained

RFC 7807 define un formato estándar para errores:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Email is required",
  "traceId": "00-abc123-def456-00"
}
```

**Campos:**
- `type` - Link a documentación del error
- `title` - Título corto del problema
- `status` - HTTP status code
- `detail` - Mensaje específico
- `traceId` - Para correlacionar logs

### How Errors Map to HTTP Status Codes

```csharp
var (statusCode, title) = exception switch
{
    ArgumentException => (400, "Bad Request"),
    KeyNotFoundException => (404, "Not Found"),
    _ => (500, "Internal Server Error")
};
```

**Mapeo semántico:**

| Exception | Status | Cuándo ocurre |
|-----------|--------|---------------|
| ArgumentException | 400 | Parámetros inválidos |
| KeyNotFoundException | 404 | Recurso no encontrado |
| UnauthorizedAccessException | 401 | No autenticado |
| InvalidOperationException | 409 | Conflicto (ej: duplicado) |
| Exception | 500 | Error interno |

### Why This Pattern Is Better

**❌ Sin middleware global:**
```csharp
// En cada endpoint:
try {
    var product = await service.GetById(id);
    if (product == null) 
        return NotFound(); // 404
}
catch (Exception ex) {
    _logger.LogError(ex);
    return StatusCode(500, "Error"); // 500 genérico
}
```

**✅ Con middleware global:**
```csharp
// Endpoints limpios:
var product = await service.GetById(id);
if (product == null) 
    throw new KeyNotFoundException("Product not found");
```

**Beneficios:**
1. **Endpoints más limpios** - Solo lógica de negocio
2. **Consistente** - Mismo formato para todos los errores
3. **Centralizado** - Un solo lugar para logging
4. **Extensible** - Fácil agregar más tipos de excepciones

---

## 10. Logging with Serilog

### Why Serilog

**Console vs Serilog:**

```csharp
// Console (built-in)
Console.WriteLine("User logged in");

// Serilog (estructurado)
_logger.LogInformation("User {Email} logged in", user.Email);
```

**¿Por qué Serilog?**

| Aspecto | Console.WriteLine | Serilog |
|---------|------------------|---------|
| Structured | No | ✅ Sí |
| Timestamps | Manual | Automático |
| Levels | No | Debug, Info, Warning, Error |
| Outputs | Solo console | Console, File, DB, etc. |
| Search/Filter | Difícil | Fácil en archivos JSON |
| Performance | Bloqueante | Async, buffered |

### Console and File Sinks

```csharp
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()  // Output a la terminal
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day) // Output a archivo
    .CreateLogger();
```

**Sinks disponibles:**
- `WriteTo.Console()` - Terminal
- `WriteTo.File()` - Archivos de texto
- `WriteTo.Seq()` - Servidor de logging estructurado
- `WriteTo.Elasticsearch()` - ELK stack
- `WriteTo.MongoDB()` - MongoDB

### Rolling Interval

```csharp
.WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
```

**Rolling intervals:**

| Interval | Archivo ejemplo | Cuándo rotar |
|----------|----------------|--------------|
| Infinite | `app.log` | Nunca (sobreescribe) |
| Year | `app-2025.log` | Cada año |
| Month | `app-2025-03.log` | Cada mes |
| Day | `app-2025-03-26.log` | Cada día |
| Hour | `app-2025-03-26-14.log` | Cada hora |
| Minute | `app-2025-03-26-14-30.log` | Cada minuto |

**Day es el más común** para APIs porque:
- Logs del día fácil de encontrar
- Fácil dearchivar/borrar logs antiguos
- Tamaño manejable

### What Gets Logged

**Information:**
```csharp
_logger.LogInformation("Getting all products");
_logger.LogInformation("User {Email} registered", email);
```

**Warning:**
```csharp
_logger.LogWarning("Product {Id} not found, returning null", id);
```

**Error:**
```csharp
_logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
```

**Output ejemplo:**
```
[15:30:45 INF] Getting all products
[15:30:45 INF] User test@example.com registered
[15:31:00 WRN] Product 999 not found, returning null
[15:32:10 ERR] Unhandled exception: Connection timeout
```

---

## 11. Configuration

### appsettings.json Structure

```json
{
  "Supabase": {
    "Url": "http://127.0.0.1:54321",
    "Key": "sb_publishable_ACJWlzQHlZjBrEguHvfOxg_3BJgxAaH"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Jerarquía:**
```
appsettings.json (base)
       │
       ├── appsettings.Development.json (override en dev)
       │
       └── appsettings.Production.json (override en prod)
```

### IOptions Pattern

**Configuración tipada:**
```csharp
// 1. Clase de configuración
public class SupabaseOptions
{
    public string Url { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
}

// 2. Registrar en DI
builder.Services.Configure<SupabaseOptions>(
    builder.Configuration.GetSection("Supabase"));

// 3. Usar en código
public class MyService
{
    public MyService(IOptions<SupabaseOptions> options)
    {
        var url = options.Value.Url;
        var key = options.Value.Key;
    }
}
```

### Why Use IOptions Over Direct Configuration Access

**❌ Acceso directo:**
```csharp
var url = configuration["Supabase:Url"]; // string, sin tipado
var key = configuration["Supabase:Key"]; // string, sin validación
```

**✅ IOptions:**
```csharp
// Tipado
builder.Services.Configure<SupabaseOptions>(
    builder.Configuration.GetSection("Supabase"));

// En uso
var options = options.Value; // SupabaseOptions

// Validación (opcional)
builder.Services.Configure<SupabaseOptions>(
    options => {
        options.Url = configuration["Supabase:Url"];
        options.Key = configuration["Supabase:Key"];
    })
    .Validate(options => !string.IsNullOrEmpty(options.Url));
```

**Beneficios:**
- **Tipado** - Compile-time safety
- **Validación** - Validar al inicio
- **Reloadable** - Recargar sin restart
- **DI** - Inyectado, testeable

### Environment-Specific Settings

**appsettings.json (base):**
```json
{
  "Logging": {
    "LogLevel": { "Default": "Information" }
  }
}
```

**appsettings.Development.json:**
```json
{
  "Logging": {
    "LogLevel": { "Default": "Debug" }
  }
}
```

**appsettings.Production.json:**
```json
{
  "Logging": {
    "LogLevel": { "Default": "Warning" }
  }
}
```

**Merge behavior:**
- Development hereda de base
- Production hereda de base
- Keys en Development/Production sobrescriben base

---

## 12. Project Structure Tree

```
StoreDemoApiSupabase/
│
├── StoreDemoApiSupabase.sln              # Solución .NET (contiene projects)
│
├── src/
│   └── StoreDemoApiSupabase/
│       │
│       ├── StoreDemoApiSupabase.csproj   # Project file (dependencias)
│       │
│       ├── Program.cs                    # Entry point, configuración
│       │
│       ├── appsettings.json               # Configuración base
│       ├── appsettings.Development.json  # Config dev (sobrescribe)
│       │
│       ├── Domain/
│       │   └── Entities/
│       │       ├── Product.cs            # Entidad Producto (POCO)
│       │       └── User.cs               # Entidad Usuario (POCO)
│       │
│       ├── Application/
│       │   ├── DTOs/
│       │   │   ├── ProductResponse.cs    # DTO respuesta producto
│       │   │   ├── CreateProductRequest.cs
│       │   │   ├── UpdateProductRequest.cs
│       │   │   └── Auth/
│       │   │       ├── LoginRequest.cs
│       │   │       ├── RegisterRequest.cs
│       │   │       ├── AuthResponse.cs
│       │   │       └── UserResponse.cs
│       │   │
│       │   ├── Interfaces/
│       │   │   ├── IProductService.cs    # Contrato servicio producto
│       │   │   ├── IProductRepository.cs # Contrato repo producto
│       │   │   └── IAuthService.cs      # Contrato servicio auth
│       │   │
│       │   ├── Services/
│       │   │   ├── ProductService.cs    # Lógica productos
│       │   │   └── AuthService.cs       # Lógica auth
│       │   │
│       │   └── Validators/
│       │       ├── CreateProductRequestValidator.cs
│       │       ├── UpdateProductRequestValidator.cs
│       │       ├── LoginRequestValidator.cs
│       │       └── RegisterRequestValidator.cs
│       │
│       ├── Infrastructure/
│       │   └── Data/
│       │       └── Repositories/
│       │           └── SupabaseProductRepository.cs
│       │                                       # Implementación repositorio
│       ├── Api/
│       │   ├── Endpoints/
│       │   │   ├── AuthEndpoints.cs            # Rutas auth
│       │   │   ├── ProductEndpoints.cs        # Rutas productos
│       │   │   └── FluentValidationFilter.cs   # Filtro validación
│       │   │
│       │   ├── Extensions/
│       │   │   └── ServiceCollectionExtensions.cs # Extensiones DI
│       │   │
│       │   └── Middleware/
│       │       └── ExceptionMiddleware.cs     # Manejo global errores
│       │
│       ├── StoreDemoApiSupabase.http           # REST Client para testing
│       │
│       └── logs/                              # Archivos de log (generado)
│
└── tests/
    └── StoreDemoApiSupabase.Tests/
        │
        ├── StoreDemoApiSupabase.Tests.csproj   # Project file tests
        │
        └── ProductServiceTests.cs              # Unit tests servicio producto
```

---

## 13. Getting Started

### Prerequisites

1. **.NET 10 SDK**
   ```bash
   dotnet --version
   # Debe mostrar 10.0 o superior
   ```

2. **Supabase CLI** (para desarrollo local)
   ```bash
   # macOS
   brew install supabase/tap/supabase
   
   # o descargar de https://github.com/supabase/supabase/releases
   ```

3. **Editor** (VS Code recomendado)
   - Extension: REST Client (para .http file)

### Step 1: Clone/Navigate to Project

```bash
cd /Users/josue/Desktop/StoreDemoApiSupabase
```

### Step 2: Configure Supabase Credentials

**Opción A: Local Supabase (recomendado para desarrollo)**
```bash
# Iniciar Supabase local
supabase init
supabase start
```

Luego copia la URL y anon key del output:
```
Supabase URL: http://127.0.0.1:54321
Supabase Key: sb_publishable_...
```

Actualiza `appsettings.json`:
```json
{
  "Supabase": {
    "Url": "http://127.0.0.1:54321",
    "Key": "tu-key-de-supabase"
  }
}
```

Alternatively, use environment variables (recommended for production):
```bash
export SUPABASE_URL="http://127.0.0.1:54321"
export SUPABASE_KEY="tu-key-de-supabase"
```

In `appsettings.json`, reference them:
```json
{
  "Supabase": {
    "Url": "${SUPABASE_URL}",
    "Key": "${SUPABASE_KEY}"
  }
}
```

**Opción B: Cloud Supabase**
1. Ve a https://supabase.com
2. Crea un proyecto
3. Ve a Settings → API
4. Copia "Project URL" y "anon public" key
5. Actualiza appsettings.json

### Step 3: Create Database Table

Ejecuta este SQL en el SQL Editor de Supabase Dashboard:

```sql
-- =============================================
-- CREAR TABLA PRODUCTS
-- =============================================
CREATE TABLE IF NOT EXISTS public.products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- =============================================
-- POLÍTICAS RLS (Row Level Security)
-- =============================================

-- Deshabilitar RLS para desarrollo (OJO: NO hacer esto en producción!)
ALTER TABLE public.products DISABLE ROW LEVEL SECURITY;

-- =============================================
-- Para producción, usar políticas RLS:
-- =============================================
-- 
-- 1. Habilitar RLS
-- ALTER TABLE public.products ENABLE ROW LEVEL SECURITY;
--
-- 2. Política para lectura (todos pueden leer)
-- CREATE POLICY "Products are viewable by everyone"
-- ON public.products FOR SELECT
-- USING (true);
--
-- 3. Política para inserción (usuarios autenticados)
-- CREATE POLICY "Products are insertable by authenticated users"
-- ON public.products FOR INSERT
-- WITH CHECK (auth.role() = 'authenticated');
--
-- 4. Política para actualización (usuarios autenticados)
-- CREATE POLICY "Products are updatable by authenticated users"
-- ON public.products FOR UPDATE
-- USING (auth.role() = 'authenticated');
--
-- 5. Política para eliminación (usuarios autenticados)
-- CREATE POLICY "Products are deletable by authenticated users"
-- ON public.products FOR DELETE
-- USING (auth.role() = 'authenticated');
```

### Step 4: Run the API

```bash
cd /Users/josue/Desktop/StoreDemoApiSupabase/src/StoreDemoApiSupabase
dotnet run
```

**Output esperado:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Serilog.Extensions.Hosting[5]
      HTTP GET /swagger/index.html responded 200
```

**Health Check:**
```bash
curl http://localhost:5000/health
```

### Step 5: Test the API

**Opción A: Usar .http file en VS Code**

1. Abre `StoreDemoApiSupabase.http`
2. Click en "Send Request" sobre `### AUTH - REGISTER`
3. Verifica respuesta 201 Created

**Opción B: Usar curl**

```bash
# Registrar usuario
curl -X POST http://localhost:5000/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}'

# Login
curl -X POST http://localhost:5000/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}'

# Crear producto
curl -X POST http://localhost:5000/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Cerveza IPA","price":8.50,"description":"Indian Pale Ale"}'

# Listar productos
curl http://localhost:5000/products
```

---

## 14. API Endpoints Reference

### Authentication Endpoints

| Method | Route | Auth | Description | Request Body | Response |
|--------|-------|------|-------------|--------------|----------|
| POST | /auth/register | No | Registrar usuario | `RegisterRequest` | `AuthResponse` |
| POST | /auth/login | No | Iniciar sesión | `LoginRequest` | `AuthResponse` |
| POST | /auth/logout | Yes | Cerrar sesión | - | 204 No Content |
| GET | /auth/me | Yes | Obtener usuario actual | - | `UserResponse` |

### Product Endpoints

| Method | Route | Auth | Description | Request Body | Response |
|--------|-------|------|-------------|--------------|----------|
| GET | /products | No | Listar todos | - | `ProductResponse[]` |
| GET | /products/{id} | No | Obtener por ID | - | `ProductResponse` |
| POST | /products | No* | Crear producto | `CreateProductRequest` | `ProductResponse` |
| PUT | /products/{id} | No* | Actualizar producto | `UpdateProductRequest` | `ProductResponse` |
| DELETE | /products/{id} | No* | Eliminar producto | - | 204 No Content |

*\* Sin RLS, con RLS requiere Bearer token*

### Request/Response Schemas

#### RegisterRequest
```json
{
  "email": "user@example.com",
  "password": "Password123!",
  "name": "John Doe" // opcional
}
```

#### LoginRequest
```json
{
  "email": "user@example.com",
  "password": "Password123!"
}
```

#### AuthResponse
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "abc123...",
  "tokenType": "Bearer",
  "expiresIn": 3600,
  "user": {
    "id": "uuid-string",
    "email": "user@example.com"
  }
}
```

#### CreateProductRequest
```json
{
  "name": "Cerveza IPA",
  "price": 8.50,
  "description": "Indian Pale Ale"
}
```

#### ProductResponse
```json
{
  "id": 1,
  "name": "Cerveza IPA",
  "price": 8.50,
  "description": "Indian Pale Ale",
  "createdAt": "2025-03-26T15:30:00Z"
}
```

### HTTP Status Codes

| Status | Significado | Cuándo |
|--------|-------------|--------|
| 200 | OK | GET exitoso, PUT exitoso |
| 201 | Created | POST que crea recurso |
| 204 | No Content | DELETE exitoso, logout |
| 400 | Bad Request | Validación fallida |
| 401 | Unauthorized | Token inválido o faltante |
| 404 | Not Found | Recurso no existe |
| 500 | Internal Server Error | Error no manejado |

---

## 15. Testing the API

### Using the .http File in VS Code

1. **Instala la extensión "REST Client"** en VS Code

2. **Abre** `StoreDemoApiSupabase.http`

3. **Envía requests**:
   - Click en "Send Request" arriba del request
   - O usa Ctrl+Alt+R (Cmd+Alt+R en Mac)

4. **Guarda el token**:
   ```http
   # @access_token = pega_el_token_aqui
   POST http://localhost:5000/auth/logout
   Authorization: Bearer {{access_token}}
   ```

### Using curl

```bash
# Registrar
curl -X POST http://localhost:5000/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}'

# Login (copia el accessToken del response)
curl -X POST http://localhost:5000/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}'

# Listar productos
curl http://localhost:5000/products

# Crear producto (copia el accessToken y reemplaza {{access_token}})
curl -X POST http://localhost:5000/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {{access_token}}" \
  -d '{"name":"Cerveza IPA","price":8.50}'

# Obtener producto por ID
curl http://localhost:5000/products/1

# Actualizar producto
curl -X PUT http://localhost:5000/products/1 \
  -H "Content-Type: application/json" \
  -d '{"name":"IPA Actualizada","price":9.99}'

# Eliminar producto
curl -X DELETE http://localhost:5000/products/1
```

### Expected Responses

**Register exitoso (201):**
```json
{
  "accessToken": "eyJ...",
  "refreshToken": "...",
  "tokenType": "Bearer",
  "expiresIn": 3600,
  "user": {
    "id": "abc123-...",
    "email": "test@example.com"
  }
}
```

**Login fallido (400):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Invalid login credentials",
  "traceId": "00-abc123..."
}
```

**Validación fallida (400):**
```json
[
  { "propertyName": "Email", "errorMessage": "Email is required" },
  { "propertyName": "Password", "errorMessage": "Password must be at least 6 characters" }
]
```

### How to Copy access_token from Login to Use in Other Requests

1. **Copia el valor** de `accessToken` del response de login

2. **Guarda en variable** en tu .http file:
   ```http
   @access_token = eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```

3. **Usa en requests**:
   ```http
   GET http://localhost:5000/products
   Authorization: Bearer {{access_token}}
   ```

---

## 16. Scalar API Reference (Interactive Documentation)

### What is Scalar?

**Scalar** is a modern, interactive API documentation tool that provides a beautiful UI for exploring and testing your OpenAPI specification. It's like Swagger UI but more polished and feature-rich.

### How to Access

When the API is running in Development mode, access Scalar at:

```
http://localhost:5000/scalar
```

### What You'll See

- **Interactive documentation** for all endpoints
- **Try it out** feature - send real requests directly from the browser
- **Request/Response schemas** with examples
- **Authentication** support - enter your Bearer token directly in Scalar

### How It's Configured

**Program.cs:**
```csharp
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
```

**Package (.csproj):**
```xml
<PackageReference Include="Scalar.AspNetCore" Version="2.13.13" />
```

### Why Use Scalar?

| Feature | Swagger/OpenAPI | Scalar |
|---------|----------------|--------|
| UI Design | Basic | Modern, beautiful |
| Try It Out | Yes | Yes, more polished |
| API History | No | Yes |
| Customization | Limited | Extensive |

---

## 17. Supabase Dashboard Setup

### Enable Email Auth Provider

1. Ve a **Authentication** → **Providers** en Supabase Dashboard
2. Busca **Email** en la lista
3. Click en el toggle para **habilitarlo**
4. No necesitas cambiar settings para desarrollo (Allow new registrations = ON)

### Configure RLS Policies

**RLS (Row Level Security)** controla quién puede acceder a qué datos.

**¿Qué hace cada SQL?**

```sql
-- 1. HABILITAR RLS EN LA TABLA
ALTER TABLE public.products ENABLE ROW LEVEL SECURITY;

-- 2. POLÍTICA DE LECTURA (SELECT)
-- Todos pueden ver productos
CREATE POLICY "Products are viewable by everyone"
ON public.products FOR SELECT
USING (true);
-- USING (true) significa "sin condición" = todos pueden leer

-- 3. POLÍTICA DE INSERCIÓN (INSERT)
-- Solo usuarios autenticados pueden crear
CREATE POLICY "Products are insertable by authenticated users"
ON public.products FOR INSERT
WITH CHECK (auth.role() = 'authenticated');
-- WITH CHECK se aplica al insert

-- 4. POLÍTICA DE ACTUALIZACIÓN (UPDATE)
-- Solo usuarios autenticados pueden actualizar
CREATE POLICY "Products are updatable by authenticated users"
ON public.products FOR UPDATE
USING (auth.role() = 'authenticated');
-- USING se aplica a filas existentes

-- 5. POLÍTICA DE ELIMINACIÓN (DELETE)
-- Solo usuarios autenticados pueden eliminar
CREATE POLICY "Products are deletable by authenticated users"
ON public.products FOR DELETE
USING (auth.role() = 'authenticated');
```

### What Each SQL Statement Does

| Statement | Propósito |
|-----------|-----------|
| `ALTER TABLE ENABLE ROW LEVEL SECURITY` | Activa RLS para la tabla |
| `CREATE POLICY ... FOR SELECT USING (true)` | Cualquiera puede SELECT |
| `CREATE POLICY ... FOR INSERT WITH CHECK` | Validación al INSERT |
| `CREATE POLICY ... FOR UPDATE USING` | Filtra qué filas se pueden UPDATE |
| `CREATE POLICY ... FOR DELETE USING` | Filtra qué filas se pueden DELETE |
| `auth.role() = 'authenticated'` | Verifica que hay JWT válido |

### Testing RLS

```bash
# Sin token (debería funcionar con policy de lectura)
curl http://localhost:5000/products

# Con token (requiere RLS apropiada)
curl http://localhost:5000/products \
  -H "Authorization: Bearer $TOKEN"
```

---

## 18. Key Concepts for Learning

### Repository Pattern

**Problema:** El código de negocio está acoplado al acceso de datos.

**Sin patrón:**
```csharp
// En el Service directamente
var response = await _client.From<ProductModel>().Select("*").Get();
```

**Con Repository:**
```csharp
// Service usa abstracción
var products = await _repository.GetAllAsync();
```

**Beneficios:**
1. **Separación** - Lógica de negocio separada de acceso a datos
2. **Testeabilidad** - Mock del repository en tests
3. **Flexibilidad** - Cambiar de Supabase a EF Core sin cambiar el Service
4. **Código más limpio** - El Service solo conoce el "qué", no el "cómo"

### Service Layer

**Propósito:** Contiene la lógica de negocio y orquestación.

```
Endpoint → Service → Repository → Database
    │         │
    │         └── Lógica de negocio
    │         └── Transformación DTO ↔ Entity
    │         └── Logging
    │
    └── Recibe HTTP, delega a Service
```

**Service hace:**
- Loggea operaciones
- Transforma DTO → Entity para el Repository
- Transforma Entity → DTO para el Endpoint
- Maneja casos de error (return null si no existe)

**Service NO hace:**
- Acceso directo a HTTP
- Validación (eso es FluentValidation)
- Mapeo a JSON

### Dependency Injection

**Concepto:** Las dependencias se "injectan" en lugar de crearse dentro.

```csharp
// ❌ Acoplado
public class ProductService
{
    private readonly _repo = new SupabaseProductRepository(); // Creación hardcoded
}

// ✅ Injected
public class ProductService(IProductRepository repository)
{
    private readonly _repo = repository; // Recibido por constructor
}
```

**¿Por qué?**
1. **Testeable** - En tests, pasas un mock
2. **Flexible** - Cambias la implementación sin cambiar el consumer
3. **SRP** - La clase no sabe cómo crear sus dependencias

**Lifetimes:**
- **Singleton** - Una instancia para toda la app
- **Scoped** - Una instancia por request HTTP
- **Transient** - Nueva instancia cada vez

### Primary Constructors (C# 12)

**Sintaxis nueva:**
```csharp
// C# 12 Primary Constructor
public class AuthService(Client client, ILogger<AuthService> logger) : IAuthService
{
    // No necesitas declarar campos ni constructor
}

// Equivalente tradicional:
public class AuthService : IAuthService
{
    private readonly Client _client;
    private readonly ILogger<AuthService> _logger;
    
    public AuthService(Client client, ILogger<AuthService> logger)
    {
        _client = client;
        _logger = logger;
    }
}
```

**Beneficios:**
- Menos código boilerplate
- Más legible
- Campos readonly por defecto

### Record Types (Immutable DTOs)

**Record vs Class:**
```csharp
// Class - mutable
public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

// Record - immutable
public record LoginRequest(string Email, string Password);

// Usage
var request = new LoginRequest("a@b.com", "pass");
request.Email = "other@email.com"; // ❌ Compile error!

// Para "modificar", creas nuevo con 'with'
var modified = request with { Email = "other@email.com" }; // ✅
```

**Beneficios para DTOs:**
1. **Inmutable** - No puedes modificar accidentalmente
2. **Value-based equality** - Dos records con mismos valores son "iguales"
3. **Conciso** - Menos código
4. **Built-in ToString()** - Imprime todas las propiedades

### IOptions Pattern

**Acceso tipado a configuración:**
```csharp
// 1. Define opciones
public class SupabaseOptions
{
    public string Url { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
}

// 2. Bind en DI
builder.Services.Configure<SupabaseOptions>(
    builder.Configuration.GetSection("Supabase"));

// 3. Usa con DI
public class MyClass(IOptions<SupabaseOptions> options)
{
    var url = options.Value.Url;
}
```

**vs acceso directo:**
```csharp
var url = configuration["Supabase:Url"]; // string, puede ser null
```

### Endpoint Filters

**Concepto:** Middleware a nivel de endpoint.

```
Request → EndpointFilter → Endpoint Handler
              │
              ├── Validación (FluentValidation)
              ├── Logging
              ├── Auth check
              └── Cualquier cosa
```

**IEndpointFilter:**
```csharp
public interface IEndpointFilter
{
    ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next);
}
```

**Ejemplo - ValidationFilter:**
```csharp
public class FluentValidationFilter<T> : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        // 1. Validar
        var validator = context.HttpContext.RequestServices
            .GetService(typeof(IValidator<T>)) as IValidator<T>;
        
        if (validator != null)
        {
            var request = context.Arguments.OfType<T>().First();
            var result = await validator.ValidateAsync(request);
            
            if (!result.IsValid)
                return Results.BadRequest(result.Errors);
        }
        
        // 2. Continuar al endpoint
        return await next(context);
    }
}
```

---

## 19. Extending the Project

### How to Add New Entities

**1. Crear Domain Entity:**
```csharp
// Domain/Entities/Order.cs
namespace StoreDemoApiSupabase.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

**2. Crear Supabase Model (Infrastructure):**
```csharp
// Infrastructure/Data/Repositories/OrderModel.cs
[Table("orders")]
public class OrderModel : BaseModel
{
    [PrimaryKey("id", false)]
    public int Id { get; set; }
    
    [Column("user_id")]
    public string UserId { get; set; }
    
    [Column("total")]
    public decimal Total { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}

// Extension method para mapper
public static OrderModel ToModel(this Order o) => new() { ... };
public static Order ToDomain(this OrderModel m) => new() { ... };
```

**3. Crear Repository Interface:**
```csharp
// Application/Interfaces/IOrderRepository.cs
public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct = default);
    Task<Order?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Order> CreateAsync(Order order, CancellationToken ct = default);
}
```

**4. Crear Repository Implementation:**
```csharp
// Infrastructure/Data/Repositories/SupabaseOrderRepository.cs
public class SupabaseOrderRepository : IOrderRepository
{
    // Implementar métodos usando Supabase client
}
```

**5. Registrar en DI:**
```csharp
// Api/Extensions/ServiceCollectionExtensions.cs
services.AddScoped<IOrderRepository, SupabaseOrderRepository>();
```

**6. Crear DTOs:**
```csharp
// Application/DTOs/Order/CreateOrderRequest.cs
public record CreateOrderRequest(
    List<CreateOrderItemRequest> Items
);

public record CreateOrderItemRequest(
    int ProductId,
    int Quantity
);
```

**7. Crear Service:**
```csharp
// Application/Services/OrderService.cs
public class OrderService : IOrderService
{
    // Lógica de negocio
}
```

**8. Crear Endpoints:**
```csharp
// Api/Endpoints/OrderEndpoints.cs
public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/orders");
        
        group.MapGet("/", async (IOrderService service) => ...);
        group.MapPost("/", async (CreateOrderRequest request, IOrderService service) => ...);
    }
}
```

**9. Registrar en Program.cs:**
```csharp
app.MapOrderEndpoints();
```

### How to Add New Services

1. Crear interfaz en `Application/Interfaces/`
2. Crear implementación en `Application/Services/`
3. Registrar en DI
4. Usar en endpoints via constructor injection

### How to Add New Validators

1. Crear validator en `Application/Validators/`
   ```csharp
   public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
   {
       public CreateOrderRequestValidator()
       {
           RuleFor(x => x.Items)
               .NotEmpty().WithMessage("Order must have items");
           RuleForEach(x => x.Items).SetValidator(new CreateOrderItemValidator());
       }
   }
   ```

2. Registrar en DI:
   ```csharp
   services.AddScoped<IValidator<CreateOrderRequest>, CreateOrderRequestValidator>();
   ```

3. Usar en endpoint:
   ```csharp
   .AddFluentValidationFilter<CreateOrderRequest>();
   ```

---

## 20. Packages Used

| Package | Version | Purpose |
|---------|---------|---------|
| **Supabase** | 1.1.1 | Client SDK para Supabase (Auth, Database) |
| **FluentValidation** | 11.9.0 | Validación declarativa de requests |
| **FluentValidation.DependencyInjectionExtensions** | 11.9.0 | Integración DI para FluentValidation |
| **Serilog.AspNetCore** | 8.0.1 | Logging estructurado con Serilog |
| **Serilog.Sinks.Console** | 6.0.0 | Output de logs a consola |
| **Serilog.Sinks.File** | 6.0.0 | Output de logs a archivos |
| **Microsoft.AspNetCore.OpenApi** | 10.0.5 | Soporte OpenAPI/Swagger |
| **Microsoft.NET.Test.Sdk** | 17.11.0 | SDK para ejecutar tests |
| **Moq** | 4.20.70 | Framework de mocking para tests |
| **xunit** | 2.9.0 | Framework de unit testing |
| **xunit.runner.visualstudio** | 2.8.2 | Runner de tests para Visual Studio |
| **coverlet.collector** | 6.0.2 | Code coverage |

---

## 21. Troubleshooting

### Port 5000 Already in Use (AirPlay)

**Error:**
```
fail: Microsoft.AspNetCore.Server.Kestrel[0]
      Unable to start Kestrel.
      System.IO.IOException: Failed to bind to address http://127.0.0.1:5000
```

**Solución:**
```bash
# Ver qué está usando el puerto 5000
lsof -i :5000

# Matar el proceso o usar otro puerto
dotnet run --urls "http://localhost:5001"
```

**O desactiva AirPlay en Preferencias del Sistema → General → AirDrop y Handoff → AirPlay Receiver**

### Supabase Connection Failed

**Error:**
```
Supabase.Client.Exception_FailedToInitialize: Failed to initialize: ...
```

**Causas posibles:**

1. **URL incorrecta**
   - Verificar que `appsettings.json` tenga la URL correcta
   - Local: `http://127.0.0.1:54321`
   - Cloud: `https://xxxx.supabase.co`

2. **Key incorrecta**
   - Verificar que sea la **anon/public** key
   - No usar `service_role` key (solo para backend)

3. **Supabase no está corriendo (local)**
   ```bash
   supabase status
   supabase start
   ```

4. **CORS issue**
   - Verificar `AllowedHosts` en appsettings.json

### Validation Errors Not Showing

**Problema:** El endpoint retorna 400 pero no ves los errores.

**Causa:** FluentValidationFilter puede no estar registrado.

**Verificar:**
1. El validator está registrado en DI:
   ```csharp
   services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
   ```

2. El endpoint tiene el filtro:
   ```csharp
   .AddFluentValidationFilter<RegisterRequest>();
   ```

3. La exception middleware no está cachando el error:
   ```csharp
   // En Program.cs
   app.UseMiddleware<ExceptionMiddleware>(); // DEBE estar ANTES de MapXxx
   ```

### RLS Policy Blocking Writes

**Error:**
```
Postgrest.Exceptions.PostgrestException: RLS permission denied
```

**Solución (desarrollo):**
```sql
-- Deshabilitar RLS temporalmente
ALTER TABLE products DISABLE ROW LEVEL SECURITY;
```

**Solución (producción):**
```sql
-- Habilitar y crear políticas apropiadas
ALTER TABLE products ENABLE ROW LEVEL SECURITY;

-- Política para usuarios autenticados
CREATE POLICY "authenticated_insert" ON products
FOR INSERT WITH CHECK (auth.role() = 'authenticated');
```

### Products Table Not Found

**Error:**
```
Table 'products' not found
```

**Solución:**
1. Crear la tabla en Supabase Dashboard → SQL Editor:
```sql
CREATE TABLE IF NOT EXISTS public.products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);
```

2. Verificar que el schema sea `public`

### dotnet build Fails

**Verificar:**
1. .NET 10 SDK instalado:
   ```bash
   dotnet --version
   ```

2. Restaurar packages:
   ```bash
   dotnet restore
   ```

3. Limpiar y rebuild:
   ```bash
   dotnet clean
   dotnet build
   ```

4. Borrar obj/ y bin/ y reconstruir:
   ```bash
   rm -rf src/StoreDemoApiSupabase/obj src/StoreDemoApiSupabase/bin
   dotnet build
   ```

---

## 21. Security & Performance Improvements Applied

This section documents the security and performance improvements made to make this project production-ready.

### Authentication & Authorization

#### RequireAuthFilter
All mutation endpoints (POST, PUT, DELETE) are protected by `RequireAuthFilter`:

```csharp
// In ProductEndpoints.cs
group.MapPost("/", async (...) => ...)
    .RequireAuth();  // Requires valid Supabase session

group.MapPut("/{id:int}", async (...) => ...)
    .RequireAuth();

group.MapDelete("/{id:int}", async (...) => ...)
    .RequireAuth();
```

#### How It Works
1. `RequireAuthFilter` extracts the `Authorization: Bearer <token>` header
2. Validates the token against Supabase
3. Returns `401 Unauthorized` if invalid or missing
4. Allows request to proceed if valid

### Async Initialization Pattern

The Supabase client is initialized asynchronously using `IHostedService` to avoid blocking:

```csharp
// SupabaseInitializeService.cs
public class SupabaseInitializeService : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _client.InitializeAsync();
    }
}
```

**Why?** `.GetAwaiter().GetResult()` on async code can cause deadlocks in ASP.NET Core.

### Factory Pattern for Supabase Client

Instead of injecting `Supabase.Client` directly, we use a factory:

```csharp
public interface ISupabaseClientFactory
{
    Client GetClient();
}
```

**Why?**
- Better testability (mock the factory)
- Clearer dependency injection
- Follows Interface Segregation Principle

### Pagination

All list endpoints support pagination:

```
GET /products?page=1&pageSize=20
```

**Response:**
```json
{
  "items": [...],
  "page": 1,
  "pageSize": 20
}
```

### Input Validation

Domain entities include factory methods with validation:

```csharp
public static Product Create(string name, decimal price, string? description)
{
    if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Name is required");
    if (price < 0)
        throw new ArgumentException("Price cannot be negative");
    // ...
}
```

### Health Check Endpoint

A `/health` endpoint is available for monitoring:

```
GET /health
```

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2025-03-26T12:00:00Z"
}
```

### Environment Variables

Credentials should be provided via environment variables:

```bash
export SUPABASE_URL="https://your-project.supabase.co"
export SUPABASE_KEY="your-anon-key"
```

In `appsettings.json`:
```json
{
  "Supabase": {
    "Url": "${SUPABASE_URL}",
    "Key": "${SUPABASE_KEY}"
  }
}
```

### Security Headers

- CORS configured for cross-origin requests
- Exception middleware returns RFC 7807 ProblemDetails
- No stack traces in production responses

---

## Conclusión

Este proyecto demuestra cómo construir una API REST moderna con:

- **Clean Architecture** - Separación clara de responsabilidades
- **.NET 10 Minimal APIs** - Código limpio y performante
- **Supabase** - Backend listo para producción
- **FluentValidation** - Validación robusta
- **Serilog** - Logging estructurado

Es un excelente punto de partida para aprender estos conceptos y como template para tus propios proyectos.

**¡Happy coding! 🚀**
