# NovaCoreFramework

> A lightweight, educational web framework built from scratch in C# — inspired by ASP.NET Core.
> Supports both **Minimal API** and **ControllerBase** styles.

---

## What is NovaCoreFramework?

NovaCoreFramework is a custom-built HTTP web framework written in C# that replicates the core concepts of ASP.NET Core from the ground up. It was built as a deep learning project to understand exactly how a modern web framework works under the hood — from raw TCP connections all the way up to dependency injection, middleware pipelines, controller discovery, and automatic parameter binding.

Every layer was built manually — no ASP.NET Core, no third-party HTTP libraries. Just raw C# and TCP.

---

## Features

- **TCP Server** — Built on `TcpListener` and `NetworkStream`
- **HTTP Parser** — Parses raw HTTP/1.1 request bytes into structured objects
- **HTTP Response Builder** — Formats C# objects into valid HTTP responses
- **Routing** — Pattern-based URL routing with `{parameter}` support
- **HttpContext** — Single object encapsulating request, response, connection, and services
- **Middleware Pipeline** — Onion-model middleware chain with `next()` delegation
- **Results** — Clean response helpers (`Results.Ok()`, `Results.NotFound()`, etc.)
- **Dependency Injection** — Full DI container with Singleton, Scoped, and Transient lifetimes
- **Parameter Binding** — `FromRoute<T>()`, `FromQuery<T>()`, `FromBody<T>()`, `FromHeader()`
- **Validation** — Attribute-based validation with `[Required]`, `[MinLength]`, `[EmailAddress]`, `[Range]`, and more
- **ControllerBase** — Full controller-based API style with `IActionResult`
- **Attributes** — `[ApiController]`, `[Route]`, `[HttpGet]`, `[HttpPost]`, `[FromBody]`, and more
- **Controller Discovery** — Automatic controller and route registration via Reflection
- **Action Invoker** — Automatic parameter resolution and method invocation
- **Dual Style Support** — Minimal API and ControllerBase work side by side

---

## Project Structure

```
NovaCoreFramework/
│
├── NovaCoreFramework/                  # The Framework
│   ├── Core/
│   │   ├── WebApp.cs                   # Entry point — app builder and server
│   │   ├── HttpContext.cs              # Encapsulates request + response + services
│   │   ├── ConnectionInfo.cs           # TCP connection metadata
│   │   └── MiddlewarePipeline.cs       # Onion middleware chain
│   │
│   ├── Http/
│   │   ├── HttpRequest.cs              # Parsed HTTP request object
│   │   └── HttpResponse.cs             # HTTP response builder
│   │
│   ├── Routing/
│   │   ├── Router.cs                   # Matches requests to handlers
│   │   ├── RouteEntry.cs               # Stores method + pattern + handler
│   │   └── RouteMatcher.cs             # Pattern matching logic
│   │
│   ├── Results/
│   │   ├── IResult.cs                  # Result interface
│   │   ├── Results.cs                  # Static factory methods
│   │   └── ResultTypes/
│   │       ├── OkResult.cs
│   │       ├── CreatedResult.cs
│   │       ├── NoContentResult.cs
│   │       ├── BadRequestResult.cs
│   │       ├── NotFoundResult.cs
│   │       ├── UnauthorizedResult.cs
│   │       ├── ForbiddenResult.cs
│   │       ├── ValidationErrorResult.cs
│   │       └── InternalServerErrorResult.cs
│   │
│   ├── Controllers/
│   │   ├── ControllerBase.cs               # Base class for all controllers
│   │   ├── IActionResult.cs                # Action result interface
│   │   ├── ActionResults.cs                # All action result types
│   │   ├── ControllerActionDescriptor.cs   # Describes one action method
│   │   ├── ControllerDiscovery.cs          # Scans assembly for controllers
│   │   ├── ControllerRegistry.cs           # Registers controllers in router
│   │   ├── ActionInvoker.cs                # Calls action methods
│   │   ├── ParameterResolver.cs            # Resolves action parameters
│   │   └── Attributes/
│   │       ├── ApiControllerAttribute.cs
│   │       ├── RouteAttribute.cs
│   │       ├── HttpMethodAttributes.cs
│   │       └── ParameterAttributes.cs
│   │
│   ├── DependencyInjection/
│   │   ├── ServiceContainer.cs         # Main DI container
│   │   ├── ScopedContainer.cs          # Per-request DI scope
│   │   ├── ServiceDescriptor.cs        # Describes a service registration
│   │   └── ServiceLifetime.cs          # Singleton / Scoped / Transient enum
│   │
│   ├── Binding/
│   │   └── HttpContextExtensions.cs    # FromRoute, FromQuery, FromBody, FromHeader
│   │
│   └── Validation/
│       ├── Validator.cs                # Reflection-based validator
│       ├── ValidationResult.cs         # Holds validation errors
│       └── Attributes/
│           ├── ValidationAttribute.cs
│           ├── RequiredAttribute.cs
│           ├── MinLengthAttribute.cs
│           ├── MaxLengthAttribute.cs
│           ├── EmailAddressAttribute.cs
│           ├── RangeAttribute.cs
│           └── MinValueAttribute.cs
│
├── NovaCoreFramework.App/              # Demo Application
│   ├── Controllers/
│   │   └── UsersController.cs
│   ├── Services/
│   │   ├── IUserService.cs
│   │   └── UserService.cs
│   ├── Models/
│   │   └── User.cs
│   ├── DTOs/
│   │   ├── CreateUserDto.cs
│   │   └── UpdateUserDto.cs
│   └── Program.cs
│
└── README.md
```

---

## Getting Started

### Prerequisites

- .NET 8 SDK or later
- Any IDE (Visual Studio, Rider, VS Code)

### Run the Demo App

```bash
git clone https://github.com/yourusername/NovaCoreFramework.git
cd NovaCoreFramework/NovaCoreFramework.App
dotnet run
```

Server starts on `http://localhost:5000`

---

## Usage

### Basic Setup

```csharp
var app = new WebApp(5000);

// register services
app.Services.AddSingleton<IUserService, UserService>();

// add middleware
app.Use(async (ctx, next) =>
{
    Console.WriteLine($"→ {ctx.Request.Method} {ctx.Request.Path}");
    await next(ctx);
    Console.WriteLine($"← {ctx.Response.StatusCode}");
});

// minimal API routes
app.Get("/api/health", (ctx) =>
    Results.Ok(new { status = "healthy" }));

// controller style
app.MapControllers();

await app.Run();
```

---

## Two API Styles

NovaCoreFramework supports both styles and they work **side by side.**

---

### Style 1 — Minimal API

```csharp
var app = new WebApp(5000);

app.Services.AddSingleton<IUserService, UserService>();

// GET /api/users
app.Get("/api/users", (ctx) =>
{
    var service = ctx.Services.GetService<IUserService>();
    return Results.Ok(service!.GetAll());
});

// GET /api/users/{id}
app.Get("/api/users/{id}", (ctx) =>
{
    var id      = ctx.FromRoute<int?>("id");
    var service = ctx.Services.GetService<IUserService>();
    var user    = service!.GetById(id!.Value);
    return user == null
        ? Results.NotFound("User not found")
        : Results.Ok(user);
});

// POST /api/users
app.Post("/api/users", (ctx) =>
{
    var result = ctx.BindAndValidate<CreateUserDto>();
    if (!result.IsValid)
        return Results.ValidationError(result.Errors);
    var service = ctx.Services.GetService<IUserService>();
    return Results.Created(service!.Create(result.Value!));
});

await app.Run();
```

---

### Style 2 — ControllerBase

```csharp
// UsersController.cs
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private IUserService Service
        => GetService<IUserService>()!;

    [HttpGet]
    public IActionResult GetAll()
        => Ok(Service.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var user = Service.GetById(id);
        return user == null
            ? NotFound($"User {id} not found")
            : Ok(user);
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? name)
    {
        var users = Service.GetAll();
        if (!string.IsNullOrEmpty(name))
            users = users
                .Where(u => u.Name.Contains(name,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        return Ok(users);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateUserDto dto)
    {
        var result = Validate(dto);
        if (!result.IsValid)
            return ValidationError(result.Errors);
        return Created(Service.Create(new User
        {
            Name  = result.Value!.Name,
            Email = result.Value!.Email
        }));
    }

    [HttpPut("{id}")]
    public IActionResult Update(
        [FromRoute] int id,
        [FromBody] UpdateUserDto dto)
    {
        var result   = Validate(dto);
        if (!result.IsValid)
            return ValidationError(result.Errors);
        var existing = Service.GetById(id);
        if (existing == null)
            return NotFound($"User {id} not found");
        existing.Name  = dto.Name;
        existing.Email = dto.Email;
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        bool deleted = Service.Delete(id);
        return deleted
            ? NoContent()
            : NotFound($"User {id} not found");
    }
}

// Program.cs
var app = new WebApp(5000);
app.Services.AddSingleton<IUserService, UserService>();
app.MapControllers(); // discovers UsersController automatically
await app.Run();
```

---

## Routing

```csharp
// Basic routes — Minimal API
app.Get("/api/users", handler);
app.Post("/api/users", handler);
app.Put("/api/users/{id}", handler);
app.Delete("/api/users/{id}", handler);

// Attribute routes — ControllerBase
[Route("api/[controller]")]         // → api/users
[HttpGet]                           // GET    api/users
[HttpGet("{id}")]                   // GET    api/users/{id}
[HttpGet("search")]                 // GET    api/users/search
[HttpPost]                          // POST   api/users
[HttpPut("{id}")]                   // PUT    api/users/{id}
[HttpDelete("{id}")]                // DELETE api/users/{id}
```

---

## Parameter Binding

### Minimal API Style

```csharp
// From route: GET /api/users/5
var id = ctx.FromRoute<int?>("id");

// From query string: GET /api/users?name=Rasel
var name = ctx.FromQuery<string>("name");

// From body: POST with JSON
var user = ctx.FromBody<CreateUserDto>();

// From header
var token = ctx.FromHeader("Authorization");
```

### ControllerBase Style

```csharp
// From route
public IActionResult GetById([FromRoute] int id) { }

// From query string
public IActionResult Search([FromQuery] string? name) { }

// From body
public IActionResult Create([FromBody] CreateUserDto dto) { }

// From header
public IActionResult Get([FromHeader] string authorization) { }

// Smart inference — no attribute needed
// simple type  → checks route then query string
// complex type → reads from body
public IActionResult GetById(int id) { }
public IActionResult Create(CreateUserDto dto) { }
```

---

## Results — Minimal API

```csharp
return Results.Ok(data);               // 200 OK
return Results.Created(data);          // 201 Created
return Results.NoContent();            // 204 No Content
return Results.BadRequest("message");  // 400 Bad Request
return Results.Unauthorized();         // 401 Unauthorized
return Results.Forbidden();            // 403 Forbidden
return Results.NotFound("message");    // 404 Not Found
return Results.ServerError("message"); // 500 Server Error
return Results.ValidationError(errors);// 422 Unprocessable
```

## IActionResult — ControllerBase

```csharp
return Ok(data);                       // 200 OK
return Created(data);                  // 201 Created
return NoContent();                    // 204 No Content
return BadRequest(error);              // 400 Bad Request
return Unauthorized();                 // 401 Unauthorized
return Forbid();                       // 403 Forbidden
return NotFound("message");            // 404 Not Found
return ServerError("message");         // 500 Server Error
return ValidationError(errors);        // 422 Unprocessable
```

---

## Middleware

```csharp
// Logger
app.Use(async (ctx, next) =>
{
    Console.WriteLine($"→ {ctx.Request.Method} {ctx.Request.Path}");
    await next(ctx);
    Console.WriteLine($"← {ctx.Response.StatusCode}");
});

// Timer
app.Use(async (ctx, next) =>
{
    var start = DateTime.UtcNow;
    await next(ctx);
    var ms = (DateTime.UtcNow - start).TotalMilliseconds;
    Console.WriteLine($"Took: {ms:F2}ms");
});

// Error handler
app.Use(async (ctx, next) =>
{
    try
    {
        await next(ctx);
    }
    catch (Exception ex)
    {
        var err = Results.ServerError(ex.Message);
        ctx.Response.StatusCode  = err.StatusCode;
        ctx.Response.StatusText  = err.StatusText;
        ctx.Response.Body        = err.Body;
        ctx.Response.ContentType = err.ContentType;
    }
});

// Auth — short circuit example
app.Use(async (ctx, next) =>
{
    var token = ctx.FromHeader("Authorization");
    if (string.IsNullOrEmpty(token))
    {
        ctx.Response.StatusCode = 401;
        ctx.Response.Body = """{"error":"Unauthorized"}""";
        return; // stops pipeline — router never runs
    }
    await next(ctx);
});
```

---

## Dependency Injection

```csharp
// Register
app.Services.AddSingleton<IUserService, UserService>();
app.Services.AddScoped<IUserService, UserService>();
app.Services.AddTransient<IUserService, UserService>();

// Use in Minimal API
var service = ctx.Services.GetService<IUserService>();

// Use in ControllerBase
private IUserService Service => GetService<IUserService>()!;
```

### DI Lifetimes

| Lifetime  | Created                 | Use Case                          |
| --------- | ----------------------- | --------------------------------- |
| Singleton | Once at startup         | In-memory store, config, cache    |
| Scoped    | Once per request        | DbContext, per-request services   |
| Transient | Every GetService() call | Email sender, lightweight helpers |

---

## Validation

```csharp
public class CreateUserDto
{
    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = "";

    [Range(18, 100)]
    public int? Age { get; set; }  // nullable = optional
}
```

### Validation Error Response (422)

```json
{
  "message": "Validation failed",
  "errors": {
    "Name": ["Name is required"],
    "Email": ["Email must be a valid email"],
    "Password": ["Password must be at least 8 characters"],
    "Age": ["Age must be between 18 and 100"]
  }
}
```

### Available Validation Attributes

| Attribute           | Description                     | Example            |
| ------------------- | ------------------------------- | ------------------ |
| `[Required]`        | Field must not be null or empty | `[Required]`       |
| `[MinLength(n)]`    | String minimum length           | `[MinLength(2)]`   |
| `[MaxLength(n)]`    | String maximum length           | `[MaxLength(100)]` |
| `[EmailAddress]`    | Must be valid email format      | `[EmailAddress]`   |
| `[Range(min, max)]` | Number must be in range         | `[Range(18, 100)]` |
| `[MinValue(n)]`     | Number minimum value            | `[MinValue(0)]`    |

---

## Controller Discovery

When `app.MapControllers()` is called:

```
1. Scans the assembly for all classes
2. Finds classes marked with [ApiController]
3. Reads [Route] for base path — [controller] → class name
4. Finds all methods with [HttpGet], [HttpPost], etc.
5. Builds full route patterns automatically
6. Registers them all in the router

Console output at startup:
──────────────────────────────────────────
Found 1 controller(s)
  Controller: UsersController → api/users
    GET      /api/users
    GET      /api/users/{id}
    GET      /api/users/search
    POST     /api/users
    PUT      /api/users/{id}
    DELETE   /api/users/{id}

✅ Registered 6 route(s)
```

---

## Full HTTP Flow

```
Client sends HTTP Request
        ↓
TcpListener accepts TCP connection (3-way handshake)
        ↓
NetworkStream reads raw bytes
        ↓
HttpRequest.Parse() → structured request object
        ↓
ConnectionInfo built from TcpClient
        ↓
ScopedContainer created for this request
        ↓
HttpContext created
(Request + Response + Services + Connection)
        ↓
Middleware Pipeline runs (onion model)
        ↓
Router matches URL pattern → finds handler
        ↓
    Minimal API path:
      Handler lambda called with HttpContext
      Returns IResult
    ControllerBase path:
      ActionInvoker creates controller instance
      HttpContext injected into controller
      ParameterResolver resolves all parameters
      Action method called with resolved parameters
      Returns IActionResult → wrapped as IResult
        ↓
Response built → HttpResponse.ToBytes()
        ↓
NetworkStream sends raw bytes back to client
        ↓
Client receives HTTP response
```

---

## Middleware Pipeline (Onion Model)

```
Request IN
    ↓
┌───────────────────────────┐
│       Error Handling        │
│  ┌─────────────────────┐  │
│  │        Timer         │  │
│  │  ┌───────────────┐  │  │
│  │  │    Logger     │  │  │
│  │  │  ┌─────────┐  │  │  │
│  │  │  │ Router  │  │  │  │
│  │  │  └─────────┘  │  │  │
│  │  └───────────────┘  │  │
│  └─────────────────────┘  │
└───────────────────────────┘
    ↑
Response OUT
```

---

## API Endpoints — Demo App

| Method | Endpoint                   | Description          |
| ------ | -------------------------- | -------------------- |
| GET    | `/api/health`              | Health check         |
| GET    | `/api/users`               | Get all users        |
| GET    | `/api/users?name=x`        | Filter users by name |
| GET    | `/api/users/{id}`          | Get user by ID       |
| GET    | `/api/users/search?name=x` | Search users         |
| POST   | `/api/users`               | Create a new user    |
| PUT    | `/api/users/{id}`          | Update a user        |
| DELETE | `/api/users/{id}`          | Delete a user        |

---

## How It Compares to Real ASP.NET Core

| NovaCoreFramework            | ASP.NET Core                 |
| ---------------------------- | ---------------------------- |
| `WebApp`                     | `WebApplication`             |
| `app.Get()`                  | `app.MapGet()`               |
| `app.MapControllers()`       | `app.MapControllers()`       |
| `app.Use()`                  | `app.Use()`                  |
| `HttpContext`                | `HttpContext`                |
| `IResult` / `Results.Ok()`   | `IResult` / `Results.Ok()`   |
| `IActionResult`              | `IActionResult`              |
| `ControllerBase`             | `ControllerBase`             |
| `[ApiController]`            | `[ApiController]`            |
| `[Route]` / `[HttpGet]`      | `[Route]` / `[HttpGet]`      |
| `[FromBody]` / `[FromRoute]` | `[FromBody]` / `[FromRoute]` |
| `ServiceContainer`           | `IServiceCollection`         |
| `MiddlewarePipeline`         | `IApplicationBuilder`        |
| `ControllerDiscovery`        | Internal reflection scanning |
| `ParameterResolver`          | Model binding system         |

---

## What I Learned Building This

- How TCP connections underpin all HTTP communication
- How raw HTTP/1.1 bytes are structured and parsed
- How the middleware pipeline onion model works internally
- How routing pattern matching works under the hood
- How dependency injection containers manage object lifetimes
- How Reflection powers controller discovery and attribute reading
- How action invokers resolve and bind parameters automatically
- How validation attributes work using Reflection
- How ASP.NET Core Minimal API works internally
- How ASP.NET Core ControllerBase works internally

---

## Roadmap

### Completed ✅

- [x] TCP Server
- [x] HTTP Parser + Response Builder
- [x] Router with pattern matching
- [x] HttpContext
- [x] Middleware Pipeline
- [x] Results helpers (IResult)
- [x] Dependency Injection (Singleton, Scoped, Transient)
- [x] Route Parameters
- [x] Parameter Binding (FromRoute, FromQuery, FromBody, FromHeader)
- [x] Validation Attributes
- [x] ControllerBase + IActionResult
- [x] HTTP Method Attributes ([HttpGet], [HttpPost]...)
- [x] Parameter Attributes ([FromBody], [FromRoute]...)
- [x] Controller Discovery via Reflection
- [x] Action Invoker + Automatic Parameter Resolution
- [x] Minimal API + ControllerBase side by side

### Coming Soon 🚀

- [ ] HTTPS / TLS support
- [ ] JWT Authentication middleware
- [ ] Static file serving
- [ ] Response caching
- [ ] Rate limiting middleware
- [ ] WebSocket support
- [ ] OpenAPI / Swagger documentation
- [ ] Entity Framework Core integration
- [ ] Configuration system (appsettings.json)

---

## Built By

**Mahbub Ahmed Ashik** — ServerCamp student at CodeCamp by AsthaIT

Built as part of a deep-dive bootcamp journey to understand backend web development from the ground up — starting from raw TCP bytes all the way to a full web framework supporting both Minimal API and ControllerBase styles.

---
