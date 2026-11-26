# 🚀 SDS WebAPI Blueprint - Development Guidelines

## 📋 Overview
This document outlines the architectural patterns, conventions, and best practices for developing web APIs following the SDS WebAPI Blueprint. This blueprint is designed for building production-ready, enterprise-grade APIs using .NET 9 with comprehensive observability, security, and microservice integration capabilities.

## 🎯 Target Framework & Runtime
- **.NET 9** - Latest version with modern C# features
- **ASP.NET Core** web application
- **🐧 Linux containers** for deployment
- **🐳 Docker support** with multi-stage builds

## 🏗️ Core Architectural Principles

### 1. 📁 Project Structure
```
SDS.{ServiceName}/
├── Controllers/
│   ├── v1/
│   └── v2/
├── DataAccess/
│   ├── DbContext/
│   ├── DTO/
│   ├── Migrations/
│   └── Models/
├── Domain/
│   ├── Authentication/
│   ├── Configuration/
│   └── Helpers/
├── Program.cs
├── Startup.cs
├── appsettings.json
├── appsettings.{Environment}.json
└── Dockerfile
```

### 2. 🏷️ Naming Conventions
- **Project naming**: `SDS.{ServiceName}`
- **Root namespace**: `SDS.{ServiceName}`
- **Controller naming**: `{Entity}Controller`
- **Route naming**: Automatically converted from PascalCase to kebab-case using `SlugifyParameterTransformer`
- **URLs**: Lowercase with dashes (e.g., `/api/v1/get-service-version`)

### 3. ⚙️ Configuration Management
- **Hierarchical configuration** with cascading appsettings.json files
- **Environment-specific** configurations
- **Kubernetes-friendly** with external config file support
- **User Secrets** support for development

#### Configuration File Hierarchy
```csharp
builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();
```

## 📦 Required NuGet Packages

### 🔧 Core Packages
```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="9.0.8" />
<PackageReference Include="Microsoft.VisualStudio.Azure.Containers.Tools.Targets" Version="1.22.1" />
```

### 🔄 API Versioning
```xml
<PackageReference Include="Asp.Versioning.Http" Version="8.1.0" />
<PackageReference Include="Asp.Versioning.Mvc" Version="8.1.0" />
<PackageReference Include="Asp.Versioning.Mvc.ApiExplorer" Version="8.1.0" />
```

### 🌐 Dapr Integration
```xml
<PackageReference Include="Dapr.AspNetCore" Version="1.15.4" />
```

### 📊 OpenTelemetry (Observability)
```xml
<PackageReference Include="OpenTelemetry.Exporter.Console" Version="1.12.0" />
<PackageReference Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" Version="1.12.0" />
<PackageReference Include="OpenTelemetry.Extensions.Hosting" Version="1.12.0" />
<PackageReference Include="OpenTelemetry.Instrumentation.AspNetCore" Version="1.12.0" />
<PackageReference Include="OpenTelemetry.Instrumentation.EntityFrameworkCore" Version="1.12.0-beta.2" />
<PackageReference Include="OpenTelemetry.Instrumentation.Http" Version="1.12.0" />
<PackageReference Include="OpenTelemetry.Instrumentation.Process" Version="1.12.0-beta.1" />
<PackageReference Include="OpenTelemetry.Instrumentation.Runtime" Version="1.12.0" />
```

### 📝 Logging (Serilog)
```xml
<PackageReference Include="Serilog" Version="4.3.0" />
<PackageReference Include="Serilog.AspNetCore" Version="9.0.0" />
<PackageReference Include="Serilog.Expressions" Version="5.0.0" />
<PackageReference Include="Serilog.Sinks.Console" Version="6.0.0" />
<PackageReference Include="Serilog.Sinks.Grafana.Loki" Version="8.3.1" />
```

### 📖 Documentation
```xml
<PackageReference Include="Swashbuckle.AspNetCore" Version="9.0.3" />
```

### 🗄️ Data Access (Entity Framework Core)
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.8" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.8" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="9.0.8" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.8" />
```

## 🏗️ Project Configuration

### ⚙️ Required PropertyGroup Settings
```xml
<PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RootNamespace>SDS.WebApi.{ServiceName}</RootNamespace>
    <UserSecretsId>{GenerateNewGuid}</UserSecretsId>
    <DockerDefaultTargetOS>Linux</DockerDefaultTargetOS>
    <GenerateDocumentationFile>True</GenerateDocumentationFile>
</PropertyGroup>
```

## 🔄 API Versioning Implementation

### 📋 Version Management
- Use semantic versioning (Major.Minor)
- Store version information in `Domain/Helpers/Versions.cs`
- Support multiple concurrent versions

#### Example Versions.cs
```csharp
public static class Versions
{
    public static readonly Version CurrentVersion = new Version(Strings.CurrentVersion);

    public static class Strings
    {
        public const string CurrentVersion = _1_0;
        public const string _1_0 = "1.0";
        public const string _2_0 = "2.0";
    }
}
```

### 🎛️ Controller Versioning
```csharp
[ApiController]
[ApiVersion(Versions.Strings._1_0)]
[ApiExplorerSettings(GroupName = "v1")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class GetServiceVersionController : ControllerBase
{
    // Controller implementation
}
```

### 📖 Version Reader Configuration
```csharp
services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(Versions.CurrentVersion.Major, Versions.CurrentVersion.Minor);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("x-api-version"),
        new MediaTypeApiVersionReader("v"));
});
```

## 🔐 Authentication & Authorization

### 🔑 Dual Token Authentication
The blueprint implements a sophisticated dual-token authentication system supporting:
1. **JWT Bearer tokens** (standard OAuth/OIDC tokens)
2. **Dapr API tokens** (for service-to-service communication)

#### 🛠️ Custom Authentication Handler
- Implement `DualTokenAuthenticationHandler` extending `AuthenticationHandler<JwtBearerOptions>`
- Check both `Authorization: Bearer {token}` and `dapr-api-token: {token}` headers
- Validate JWT tokens using standard validation parameters
- Validate Dapr tokens against `DAPR_APP_API_TOKEN` environment variable

#### ⚙️ Authentication Configuration Class
```csharp
public class AuthenticationSettings
{
    public bool IncludeErrorDetails { get; set; }
    public List<string> ValidAudiences { get; set; } = [];
    public List<IssuerConfig> Issuers { get; set; } = [];
    public TokenValidationConfig TokenValidation { get; set; } = new();
}

public class IssuerConfig
{
    public required string Name { get; set; }
    public required string SigningKey { get; set; }
}

public class TokenValidationConfig
{
    public bool ValidateIssuer { get; set; }
    public bool ValidateAudience { get; set; }
    public bool ValidateLifetime { get; set; }
    public bool ValidateIssuerSigningKey { get; set; }
    public bool RequireSignedTokens { get; set; }
    public int ClockSkewMinutes { get; set; }
}
```

### 📜 Certificate-Based Authentication
- Support X.509 client certificates
- Implement `CertificateLoader` helper for PEM certificate loading
- Configure certificates via appsettings paths

## 📖 Swagger/OpenAPI Documentation

### 🔄 Multi-Version Support
- Generate separate Swagger documents for each API version
- Configure security definitions for both JWT and Dapr tokens
- Include XML documentation comments

### 🔒 Security Definitions
```json
"SecurityDefinitions": [
  {
    "Id": "Bearer",
    "Type": "Http",
    "Scheme": "bearer",
    "BearerFormat": "JWT",
    "Name": "Authorization",
    "In": "Header",
    "Description": "Please enter token. Alternatively, you can provide a simple API token in the 'dapr-api-token' header."
  },
  {
    "Id": "DaprApiToken",
    "Type": "ApiKey",
    "Scheme": "ApiKey",
    "Name": "dapr-api-token",
    "In": "Header",
    "Description": "API token for Dapr service authentication. Alternative to JWT Bearer token."
  }
]
```

### 📈 Path Prefix Support
- Implement `PathPrefixInsertDocumentFilter` for deployment flexibility
- Support environment-based route prefixes via `SWAGGER_ROUTE_PREFIX` environment variable

## 🗄️ Data Access & Entity Framework Core

### 📊 Database Provider Support
- **Primary Database**: PostgreSQL with Npgsql provider
- **Entity Framework Core 9.0** for data access
- **Code-First approach** with migrations
- **Connection resilience** with retry policies

### 📦 Required Entity Framework Packages
The Entity Framework packages are already listed above in the Required NuGet Packages section.

### ⚙️ DbContext Configuration
```csharp
private void ConfigureEntityFramework(IServiceCollection services)
{
    services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(_configuration.GetConnectionString("DataConnectorsDatabase"),
            npgSqlOptions =>
            {
                npgSqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null
                ); // Add specific SQL error codes if needed
            }));
}
```

### 🏗️ Data Access Layer Structure

#### 🔧 DbContext Implementation
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSets for your entities
    public DbSet<DataConnector> DataConnectors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure entity relationships and constraints
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        base.OnModelCreating(modelBuilder);
    }
}
```

#### 📋 Model Structure
- **Models/** - Entity classes representing database tables
- **DTO/** - Data Transfer Objects for API requests/responses
  - `DataConnectorDTO.cs` - External representation
  - `DataConnectorExternalDTO.cs` - External service integration
  - `DataConnectorTestRequest.cs` - Test request models
  - `DataConnectorTestResponse.cs` - Test response models
  - `DataConnectorTestResultDTO.cs` - Test result representation

#### 🧩 Example Entity Model
```csharp
public class DataConnector
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string ConnectionString { get; set; }
    public required string Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties if applicable
    // public virtual ICollection<RelatedEntity> RelatedEntities { get; set; } = [];
}
```

#### 📤 Example DTO Classes
```csharp
public class DataConnectorDTO
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Type { get; set; }
    public bool IsActive { get; set; }
    // Note: ConnectionString excluded from DTO for security
}

public class DataConnectorTestRequest
{
    public required string ConnectionString { get; set; }
    public required string Type { get; set; }
    public Dictionary<string, object> Parameters { get; set; } = new();
}

public class DataConnectorTestResponse
{
    public bool IsSuccessful { get; set; }
    public string? ErrorMessage { get; set; }
    public TimeSpan ResponseTime { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}
```

### 🔄 Database Migrations

#### 🏷️ Migration Naming Convention
- Use descriptive names: `YYYYMMDDHHMMSS_DescriptiveName.cs`
- Examples:
  - `20250425153149_Initial.cs`
  - `20250516155015_AddNameToDataConnector.cs`
  - `20250516155255_MarkUsernameAndPasswordAsNullable.cs`
  - `20250516175759_ChangeTypeToString.cs`

#### ⚡ Migration Commands
```bash
# Add a new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Generate SQL script
dotnet ef migrations script

# Remove last migration (if not applied)
dotnet ef migrations remove
```

### 🏛️ Repository Pattern (Optional)
```csharp
public interface IDataConnectorRepository
{
    Task<IEnumerable<DataConnector>> GetAllAsync();
    Task<DataConnector?> GetByIdAsync(int id);
    Task<DataConnector> CreateAsync(DataConnector entity);
    Task<DataConnector> UpdateAsync(DataConnector entity);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

public class DataConnectorRepository : IDataConnectorRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<DataConnectorRepository> _logger;

    public DataConnectorRepository(AppDbContext context, ILogger<DataConnectorRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<DataConnector>> GetAllAsync()
    {
        return await _context.DataConnectors
            .Where(dc => dc.IsActive)
            .ToListAsync();
    }

    public async Task<DataConnector?> GetByIdAsync(int id)
    {
        return await _context.DataConnectors
            .FirstOrDefaultAsync(dc => dc.Id == id && dc.IsActive);
    }

    // Additional repository methods...
}
```

### 🔗 Connection String Configuration
```json
{
  "ConnectionStrings": {
    "DataConnectorsDatabase": "Host=localhost;Database=dataconnectors;Username=postgres;Password=your_password"
  }
}
```

### 🌍 Environment-Specific Database Configuration
- **Development**: Local PostgreSQL instance
- **Staging**: Staging database with connection pooling
- **Production**: Production database with read replicas if needed

#### 🏭 Example appsettings.Production.json
```json
{
  "ConnectionStrings": {
    "DataConnectorsDatabase": "Host=prod-db-server;Database=dataconnectors_prod;Username=app_user;Password=${DB_PASSWORD};Pooling=true;MinPoolSize=5;MaxPoolSize=20;CommandTimeout=30"
  }
}
```

### 🏥 Database Health Checks
```csharp
private void ConfigureHealth(IServiceCollection services)
{
    services.AddHealthChecks()
        .AddDbContextCheck<AppDbContext>("database", tags: new[] { "ready" });
}
```

### ✅ Data Access Best Practices

#### 1. 🔌 Connection Management
- Use connection pooling for production environments
- Configure appropriate timeout values
- Implement retry policies for transient failures

#### 2. 🚀 Query Optimization
- Use async/await for all database operations
- Implement proper indexing strategies
- Use `IQueryable` for deferred execution
- Avoid N+1 queries with proper includes

#### 3. 🔒 Security Considerations
- Never expose connection strings in DTOs
- Use parameterized queries (EF Core handles this automatically)
- Implement proper data validation
- Consider data encryption for sensitive fields

#### 4. 📊 Performance Monitoring
- Enable EF Core query logging in development
- Use OpenTelemetry EntityFrameworkCore instrumentation
- Monitor query execution times
- Implement database connection health checks

#### 5. 📋 Migration Management
- Always review generated migrations before applying
- Test migrations on staging before production
- Keep migration scripts for rollback scenarios
- Use descriptive migration names

### 👨‍💻 Example Controller with Data Access
```csharp
[ApiController]
[ApiVersion(Versions.Strings._1_0)]
[ApiExplorerSettings(GroupName = "v1")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class DataConnectorController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<DataConnectorController> _logger;

    public DataConnectorController(AppDbContext context, ILogger<DataConnectorController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DataConnectorDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDataConnectors()
    {
        try
        {
            var dataConnectors = await _context.DataConnectors
                .Where(dc => dc.IsActive)
                .Select(dc => new DataConnectorDTO
                {
                    Id = dc.Id,
                    Name = dc.Name,
                    Description = dc.Description,
                    Type = dc.Type,
                    IsActive = dc.IsActive
                })
                .ToListAsync();

            _logger.LogInformation("Retrieved {Count} data connectors", dataConnectors.Count);
            return Ok(dataConnectors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving data connectors");
            return StatusCode(500, new ProblemDetails
            {
                Title = "Database Error",
                Detail = "An error occurred while retrieving data connectors",
                Status = 500
            });
        }
    }

    [HttpPost("test")]
    [ProducesResponseType(typeof(DataConnectorTestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TestConnection([FromBody] DataConnectorTestRequest request)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        try
        {
            // Implement connection testing logic based on request.Type
            // This is just an example - implement actual connection testing
            await Task.Delay(100); // Simulate connection test
            
            stopwatch.Stop();
            
            return Ok(new DataConnectorTestResponse
            {
                IsSuccessful = true,
                ResponseTime = stopwatch.Elapsed,
                Metadata = new Dictionary<string, object>
                {
                    { "TestedAt", DateTime.UtcNow },
                    { "Type", request.Type }
                }
            });
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Connection test failed for type {Type}", request.Type);
            
            return Ok(new DataConnectorTestResponse
            {
                IsSuccessful = false,
                ErrorMessage = ex.Message,
                ResponseTime = stopwatch.Elapsed
            });
        }
    }
}
```

## 🌐 Dapr Integration

### ⚙️ Required Configuration
```csharp
services.AddDaprClient();
services.AddControllers().AddDapr();
app.UseCloudEvents();
```

### 🏗️ Configuration Structure
```csharp
public class DaprSettings
{
    public required string PubSubName { get; set; }
    public required string StateStoreName { get; set; }
    public Dictionary<string, string> Topics { get; set; } = new();
    public Dictionary<string, DaprEnabledApplication> Applications { get; set; } = new();
}

public class DaprEnabledApplication
{
    public required string Id { get; set; }
    public Dictionary<string, string> Endpoints { get; set; } = [];
}
```

## 📊 Observability & Monitoring

### 🔬 OpenTelemetry Integration
- **Tracing**: HTTP requests, Entity Framework, external API calls
- **Metrics**: Runtime metrics, HTTP metrics, process metrics
- **Configurable**: Enable/disable tracing and metrics independently
- **OTLP Export**: Standard protocol for telemetry data

#### OpenTelemetry Configuration
```csharp
var resourceBuilder = ResourceBuilder.CreateDefault().AddService(
    serviceName: serviceName,
    serviceVersion: typeof(Program).Assembly.GetName().Version?.ToString() ?? "unknown",
    serviceInstanceId: Environment.MachineName
);

if (enableTracing)
{
    openTelemetryBuilder.WithTracing(builder =>
    {
        builder
            .SetResourceBuilder(resourceBuilder)
            .AddSource(serviceName)
            .SetSampler(new AlwaysOnSampler())
            .AddHttpClientInstrumentation()
            .AddAspNetCoreInstrumentation()
            .AddEntityFrameworkCoreInstrumentation();
    });
}
```

### 📝 Serilog Configuration
- **Structured logging** with JSON output
- **Context enrichment** (TraceId, SpanId, Machine Name)
- **Filtering** for health check noise reduction
- **Multiple sinks**: Console, Loki

#### Example Serilog Configuration
```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Information",
    "Override": {
      "Microsoft": "Warning",
      "System": "Error"
    }
  },
  "Filter": [
    {
      "Name": "ByExcluding",
      "Args": {
        "expression": "((RequestPath like '/health%' or RequestPath like '/ready%') and StatusCode = 200)"
      }
    }
  ],
  "WriteTo": [
    {
      "Name": "Console",
      "Args": {
        "outputTemplate": "time=\"{Timestamp:yyyy-MM-dd HH:mm:ss}\" level={Level:u11} traceId={TraceId} spanId={SpanId} msg=\"{Message:lj}\"{NewLine}{Exception}"
      }
    }
  ]
}
```

## 🏥 Health Checks & Monitoring

### 🩺 Health Endpoints
- `/healthz` - Kubernetes health check
- `/readyz` - Kubernetes readiness check
- **No authentication required** for health endpoints
- **Early pipeline processing** to bypass authentication middleware

### 📋 Header Logging Middleware
- Implement comprehensive request logging for troubleshooting
- Log authentication headers (sanitized)
- Log route information and important headers
- Skip logging for health check endpoints

## 🚨 Error Handling

### 🛡️ Global Exception Handling
- **RFC 7807 Problem Details** for consistent error responses
- **Validation error handling** with detailed field-level errors
- **Global exception middleware** for unhandled exceptions

#### Validation Error Response Format
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation Error",
  "status": 400,
  "detail": "See the errors field for details.",
  "instance": "/api/v1/endpoint",
  "errors": {
    "field": ["validation message"]
  }
}
```

## 🐳 Docker Configuration

### 🏗️ Multi-Stage Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
EXPOSE 9091  # For OpenTelemetry exporter

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SDS.WebApi.{ServiceName}/SDS.WebApi.{ServiceName}.csproj", "SDS.WebApi.{ServiceName}/"]
RUN dotnet restore "./SDS.WebApi.{ServiceName}/SDS.WebApi.{ServiceName}.csproj"
COPY . .
WORKDIR "/src/SDS.WebApi.{ServiceName}"
RUN dotnet build "./SDS.WebApi.{ServiceName}.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./SDS.WebApi.{ServiceName}.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SDS.WebApi.{ServiceName}.dll"]
```

## 🚀 Startup Configuration Pattern

### 🎯 Program.cs Structure
```csharp
try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog
    builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    {
        loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
    });

    // Configure cascading configuration files
    builder.Configuration
        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
        .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
        // Additional config files...
        .AddEnvironmentVariables();

    var startup = new Startup(builder.Configuration, builder.Environment);
    startup.ConfigureServices(builder.Services);

    var app = builder.Build();
    startup.Configure(app);

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}
```

### 🏗️ Startup.cs Organization
- **Separation of concerns** with dedicated configuration methods
- **Service configuration** in `ConfigureServices`
- **Pipeline configuration** in `Configure`
- **Grouped configuration methods** by functionality

## 🎮 Controller Implementation Standards

### 🏗️ Base Controller Structure
```csharp
[ApiController]
[ApiVersion("{version}")]
[ApiExplorerSettings(GroupName = "{version}")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class {Entity}Controller : ControllerBase
{
    private readonly ILogger<{Entity}Controller> _logger;

    public {Entity}Controller(ILogger<{Entity}Controller> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof({ResponseType}), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public IActionResult {ActionMethod}()
    {
        // Implementation
    }
}
```

### 📤 Response Types
- Use `IActionResult` for return types
- Include `ProducesResponseType` attributes for documentation
- Return proper HTTP status codes
- Use `ProblemDetails` for error responses

## 🌍 Environment Variables & Configuration

### 🔧 Required Environment Variables
- `DAPR_APP_API_TOKEN` - For Dapr API token authentication
- `AUTHORIZATION_DISABLED` - Set to "true" to disable authorization (development only)
- `SWAGGER_ROUTE_PREFIX` - Optional prefix for Swagger routes in non-development environments

### ⚙️ Configuration Keys
- `OpenTelemetry:ServiceName` - Service name for telemetry
- `OpenTelemetry:Endpoint` - OTLP endpoint URL
- `OpenTelemetry:EnableTracing` - Enable/disable tracing
- `OpenTelemetry:EnableMetrics` - Enable/disable metrics
- `Swagger:Title` - API title in Swagger
- `Swagger:Description` - API description
- `ClientCertificate:Path` - Client certificate file path
- `ClientCertificate:KeyPath` - Client certificate key path
- `ConnectionStrings:DataConnectorsDatabase` - PostgreSQL database connection string

## 🛠️ Helper Classes & Utilities

### 🔧 Required Helper Classes
1. **SlugifyParameterTransformer** - Converts PascalCase routes to kebab-case
2. **HeaderLoggingMiddleware** - Logs request headers for troubleshooting
3. **CertificateLoader** - Loads X.509 certificates from PEM files
4. **PathPrefixInsertDocumentFilter** - Adds path prefixes to Swagger documentation
5. **DualTokenAuthenticationHandler** - Handles JWT and Dapr token authentication

### ⚙️ Configuration Classes
1. **AuthenticationSettings** - Authentication configuration
2. **DaprSettings** - Dapr integration configuration
3. **SwaggerSecurityDefinitionConfig** - Swagger security definitions

## 💻 Development Environment Setup

### 📁 Required Files
- `appsettings.json` - Base configuration
- `appsettings.Development.json` - Development overrides
- `Dockerfile` - Container definition
- User secrets configuration for sensitive data

### 🔧 IDE Configuration
- Enable nullable reference types
- Generate XML documentation file
- Configure launch settings for development

## 🚀 Deployment Considerations

### ☸️ Kubernetes Integration
- External configuration file mounting (`/etc/config/`)
- Health check endpoints for liveness and readiness probes
- OpenTelemetry endpoint configuration for observability
- Certificate mounting for mTLS authentication

### 🔒 Security
- Run containers as non-root user
- Certificate-based authentication support
- Environment variable-based secrets
- JWT token validation with multiple issuers

## 🧪 Testing Guidelines

### 🎮 Controller Testing
- Test all API versions separately
- Verify authentication/authorization behavior
- Test error handling and validation
- Verify response formats and status codes

### ⚙️ Configuration Testing
- Test configuration loading from multiple sources
- Verify environment-specific overrides
- Test missing configuration scenarios

### 🗄️ Data Access Testing
- Test database connectivity and migrations
- Verify Entity Framework mappings and relationships
- Test repository patterns and data access methods
- Validate DTO mappings and transformations
- Test database health checks and connection resilience

## ✅ Best Practices Summary

1. **📝 Always use structured logging** with Serilog
2. **🛡️ Implement comprehensive error handling** with Problem Details
3. **🔄 Support multiple API versions** concurrently
4. **📊 Enable observability** with OpenTelemetry
5. **🔐 Use proper authentication** with dual token support
6. **🌐 Follow RESTful conventions** with proper HTTP methods and status codes
7. **📖 Document APIs** thoroughly with Swagger/OpenAPI
8. **🐳 Support containerization** with optimized Dockerfiles
9. **🏥 Enable health checks** for orchestration platforms
10. **⚙️ Use configuration hierarchies** for environment flexibility
11. **🗄️ Implement proper data access patterns** with Entity Framework Core
12. **🔗 Use connection resilience** with retry policies for database operations
13. **🔄 Separate concerns** with DTOs for external API representation
14. **📋 Implement database migrations** with descriptive names and proper version control

This blueprint provides a solid foundation for building enterprise-grade web APIs with modern observability, security, and deployment capabilities.