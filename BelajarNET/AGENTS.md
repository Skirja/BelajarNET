# AGENTS.md — BelajarNET (.NET 10 Web API)

## Build / Run / Test Commands

```bash
# Restore dependencies
dotnet restore

# Build (Debug)
dotnet build

# Build (Release)
dotnet build -c Release

# Run the API (Development, HTTP on :5036, HTTPS on :7221)
dotnet run

# Run with hot-reload
dotnet watch run

# Run in Release mode
dotnet run -c Release

# Publish for deployment
dotnet publish -c Release -o ./publish

# Run all tests (when test project exists)
dotnet test

# Run a single test by fully-qualified name
dotnet test --filter "FullyQualifiedName~Namespace.ClassName.MethodName"

# Run tests in a specific project
dotnet test tests/BelajarNET.Tests/BelajarNET.Tests.csproj

# Format check (if .editorconfig is present)
dotnet format --verify-no-changes

# Apply formatting fixes
dotnet format
```

## Project Overview

- **SDK:** Microsoft.NET.Sdk.Web (ASP.NET Core Web API, controller-based)
- **Framework:** .NET 10.0 (`net10.0`)
- **Nullable reference types:** Enabled — treat all nullable warnings as errors
- **Implicit usings:** Enabled — do not add `using System;` or common ASP.NET namespaces
- **OpenAPI:** Microsoft.AspNetCore.OpenApi 10.0.3

## Project Structure (Required Layout)

```
BelajarNET/
├── Controllers/          # API controllers only, no business logic
├── Services/             # Business logic interfaces and implementations
├── Models/
│   ├── Entities/         # Database/domain entities
│   ├── DTOs/             # Request and response DTOs
│   └── Enums/            # Enum definitions
├── Data/                 # DbContext, migrations, configurations
├── Middleware/            # Custom middleware (error handling, logging, etc.)
├── Filters/              # Action/exception filters
├── Extensions/           # IServiceCollection and IApplicationBuilder extensions
├── Validators/           # FluentValidation validators (if used)
├── Helpers/              # Pure utility/helper classes
├── Properties/
│   └── launchSettings.json
├── Program.cs            # Entry point — top-level statements only
├── appsettings.json
└── appsettings.Development.json
```

## C# Code Style

### Naming Conventions

| Element               | Style          | Example                          |
|------------------------|----------------|----------------------------------|
| Namespace              | PascalCase     | `BelajarNET.Controllers`         |
| Class / Record / Struct| PascalCase     | `OrderService`, `CreateOrderDto` |
| Interface              | IPascalCase    | `IOrderService`                  |
| Public method          | PascalCase     | `GetByIdAsync`                   |
| Private method         | PascalCase     | `ValidateInput`                  |
| Property               | PascalCase     | `TemperatureC`                   |
| Private field          | _camelCase     | `_logger`, `_orderService`       |
| Local variable         | camelCase      | `orderItems`, `totalPrice`       |
| Parameter              | camelCase      | `cancellationToken`              |
| Constant               | PascalCase     | `MaxRetryCount`                  |
| Enum member            | PascalCase     | `OrderStatus.Completed`          |
| Async methods          | Suffix `Async` | `CreateOrderAsync`               |

### Formatting Rules

- Use **file-scoped namespaces** (`namespace X;` not `namespace X { }`)
- Use **4-space indentation**, no tabs
- Use **expression-bodied members** for single-expression methods/properties
- Use **collection expressions** (`[1, 2, 3]`) over `new List<int> { 1, 2, 3 }`
- Use `var` when the type is obvious from the right side; explicit types otherwise
- One class per file; filename must match the class name
- Keep lines under 120 characters

### Imports (using directives)

- Do NOT add usings covered by implicit usings (System, System.Linq, Microsoft.AspNetCore.*)
- Only add explicit `using` for non-implicit namespaces
- Order: System → Microsoft → Third-party → Project namespaces
- Remove all unused usings

### Types and Nullability

- Nullable reference types are **enabled** — never suppress with `#nullable disable`
- Use `string?` only when null is a valid domain value; prefer `string.Empty` otherwise
- Use `required` keyword on properties that must be set at initialization
- Prefer `record` for DTOs and value-like types; `class` for mutable entities and services
- Use `DateTimeOffset` over `DateTime` for timestamps (timezone-aware)
- Use `decimal` for money, never `float`/`double`

## REST API Best Practices (Production-Ready)

### Controller Design

```csharp
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var order = await _orderService.GetByIdAsync(id, ct);
        return order is null ? NotFound() : Ok(order);
    }
}
```

**Rules:**
- Controllers are thin — delegate ALL logic to services
- Always accept `CancellationToken` on async endpoints and pass it downstream
- Use `ActionResult<T>` return types with `[ProducesResponseType]` for OpenAPI docs
- Use route constraints (`{id:guid}`, `{id:int}`) for type safety
- Version APIs with URL path: `api/v1/orders`
- Use plural nouns for resource names: `/orders`, `/users`
- Return `CreatedAtAction` for POST, `NoContent` for DELETE/PUT

### Error Handling

- Use **global exception-handling middleware** — never swallow exceptions in controllers
- Return RFC 7807 `ProblemDetails` for all errors (built-in with `[ApiController]`)
- Create domain-specific exceptions (`NotFoundException`, `ConflictException`) and map them in middleware
- Log exceptions with structured logging: `_logger.LogError(ex, "Failed to process order {OrderId}", id)`
- Never expose stack traces or internal details in production responses
- Use `app.UseExceptionHandler` or a custom middleware; never rely on bare try-catch

### Validation

- Validate at the API boundary using Data Annotations or FluentValidation
- Use `[Required]`, `[StringLength]`, `[Range]` on request DTOs
- `[ApiController]` automatically returns 400 for invalid `ModelState` — do not check manually
- Add business rule validation in the service layer, throw domain exceptions for violations

### DTOs and Mapping

- **Never expose database entities directly** in API responses
- Create separate `*Request` and `*Response` (or `*Dto`) models
- Map between entities and DTOs explicitly (manual mapping or Mapster/AutoMapper)
- Request DTOs: use `record` with `required` properties and validation attributes
- Response DTOs: use `record` with `init` properties

### Dependency Injection

- Register services with proper lifetimes: `Scoped` for DB-backed, `Singleton` for stateless
- Extract registration into extension methods: `builder.Services.AddApplicationServices()`
- Always depend on abstractions (`IOrderService`), never on concrete implementations
- Use `IOptions<T>` / `IOptionsSnapshot<T>` for strongly-typed configuration

### Logging

- Inject `ILogger<T>` in every service and controller
- Use structured logging with message templates: `_logger.LogInformation("Order {OrderId} created", id)`
- Never use string interpolation in log messages (`$"Order {id}"`) — it defeats structured logging
- Log at appropriate levels: `Debug` for dev flow, `Information` for business events, `Warning` for recoverable issues, `Error` for exceptions

### Database / EF Core (When Added)

- Use `DbContext` as scoped; inject via constructor
- Always use `async` EF methods: `ToListAsync`, `FirstOrDefaultAsync`, `SaveChangesAsync`
- Always pass `CancellationToken` to EF async methods
- Use `AsNoTracking()` for read-only queries
- Configure entities with `IEntityTypeConfiguration<T>`, not inline in `OnModelCreating`

### Security

- Never hardcode secrets — use `appsettings.json` + environment variables / Secret Manager
- Configure CORS explicitly — never use `AllowAnyOrigin` in production
- Add rate limiting (`builder.Services.AddRateLimiter()`) on public endpoints
- Validate and sanitize all user input
- Use HTTPS in production (HSTS middleware enabled)

### Performance

- Use `CancellationToken` everywhere for cooperative cancellation
- Return `IAsyncEnumerable<T>` for streaming large collections
- Use response caching and output caching where appropriate
- Avoid allocations in hot paths; prefer `Span<T>` and `ArrayPool<T>` when relevant
