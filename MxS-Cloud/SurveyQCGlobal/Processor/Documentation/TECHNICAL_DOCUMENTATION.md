# SurveyQC Processor - Technical Documentation

## Table of Contents

1. [Introduction](#introduction)
2. [Getting Started](#getting-started)
3. [Architecture](#architecture)
4. [API Reference](#api-reference)
5. [QC Rule Agents](#qc-rule-agents)
6. [Configuration](#configuration)
7. [Extending the System](#extending-the-system)
8. [Observability](#observability)
9. [Deployment](#deployment)

---

## Introduction

The **SurveyQC Processor** is a microservice designed to perform quality control validation on directional drilling survey data. It uses an **agentic architecture** where independent rule agents evaluate survey measurements, allowing for modular, extensible, and testable QC processing.

### Key Capabilities

- Validate survey data points against industry-standard QC rules
- Calculate drilling metrics (dogleg severity, build rate, walk rate)
- Detect anomalies in gravity and magnetic field measurements
- Support multiple course lengths in a single request
- Execute rules in parallel for high-throughput processing

---

## Getting Started

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022/2026 or VS Code with C# extension

### Running Locally

```bash
cd SDS.SurveyQC.Processor
dotnet run
```

The API will start at the configured URL (default: see `ProcessorConstants.ProcessorUrl`).

### Accessing Swagger UI

Navigate to `/swagger` to access the interactive API documentation.

---

## Architecture

### Solution Structure

```
├── SDS.SurveyQC.Processor/           # Main API project
│   ├── Controllers/
│   │   └── v1/
│   │       └── SurveyQCProcessorController.cs
│   ├── Domain/
│   │   ├── Agents/
│   │   │   └── BaseQCRuleAgent.cs
│   │   ├── Configuration/
│   │   │   ├── ConfigureSwaggerOptions.cs
│   │   │   ├── ProcessorConstants.cs
│   │   │   └── SwaggerDefaultValues.cs
│   │   └── Helpers/
│   │       ├── SlugifyParameterTransformer.cs
│   │       └── Versions.cs
│   ├── Interfaces/
│   │   ├── IAgentOrchestrator.cs
│   │   ├── IQCProcessorService.cs
│   │   └── IQCRuleAgent.cs
│   ├── Services/
│   │   ├── AgentOrchestrator.cs
│   │   ├── AzimuthAgent.cs
│   │   ├── BuildRateAgent.cs
│   │   ├── DoglegSeverityAgent.cs
│   │   ├── GravityFieldAgent.cs
│   │   ├── InclinationAgent.cs
│   │   ├── QCProcessorService.cs
│   │   └── WalkRateAgent.cs
│   ├── Program.cs
│   └── Startup.cs
│
└── SDS.SurveyQC.Common/              # Shared library
    ├── Constants/
    │   └── ApiRoutes.cs
    ├── Delegates/
    ├── Enums/
    ├── Helpers/
    │   └── JsonHelper.cs
    ├── Interfaces/
    │   ├── IConfigurationUnitsHelper.cs
    │   ├── IDataProvider.cs
    │   ├── IRealtimeMonitor.cs
    │   └── IServerCommunicator.cs
    ├── Models/
    │   ├── Configuration/
    │   ├── Data/
    │   │   ├── SurveyDataPoint.cs
    │   │   ├── SurveyQCProcessPacket.cs
    │   │   ├── SurveyQCResult.cs
    │   │   ├── SurveyQCResultDataPoint.cs
    │   │   └── SurveyQCResultDataset.cs
    │   ├── Database/
    │   └── QCRules/
    │       ├── QCRule.cs
    │       └── QCRulesConfiguration.cs
    └── Services/
        └── ServerCommunicator.cs
```

### Design Patterns

| Pattern | Implementation |
|---------|----------------|
| **Strategy** | Each `IQCRuleAgent` encapsulates a specific QC algorithm |
| **Template Method** | `BaseQCRuleAgent` defines execution flow, subclasses implement rules |
| **Orchestrator** | `AgentOrchestrator` coordinates multiple agents |
| **Dependency Injection** | All services registered via DI container |

### Request Flow

```
HTTP POST /api/v1/surveyqc-processor/process
    │
    ▼
┌─────────────────────────────────┐
│   SurveyQCProcessorController   │
│   - Validate request            │
│   - Extract process packet      │
└───────────────┬─────────────────┘
                │
                ▼
┌─────────────────────────────────┐
│      QCProcessorService         │
│   - Iterate course lengths      │
│   - Prepare data points         │
└───────────────┬─────────────────┘
                │
                ▼
┌─────────────────────────────────┐
│      AgentOrchestrator          │
│   - Order agents by priority    │
│   - Execute (parallel/seq)      │
│   - Aggregate results           │
└───────────────┬─────────────────┘
                │
    ┌───────────┼───────────┐
    ▼           ▼           ▼
┌───────┐   ┌───────┐   ┌───────┐
│Agent 1│   │Agent 2│   │Agent N│
└───┬───┘   └───┬───┘   └───┬───┘
    │           │           │
    └───────────┴───────────┘
                │
                ▼
        Aggregated Results
                │
                ▼
    HTTP 200 OK (JSON Response)
```

---

## API Reference

### Process Survey Data

**Endpoint:** `POST /api/v{version}/surveyqc-processor/process`

**Request Body:**

```json
{
  "surveyDataPoints": [
    {
      "dateTime": "2024-01-15T10:30:00Z",
      "depth": 5000.0,
      "inclination": 45.5,
      "azimuth": 125.3,
      "gTotal": 0.998,
      "bTotal": 50000.0,
      "dip": 60.5
    }
  ],
  "courseLengths": [30.0, 60.0, 90.0]
}
```

**Response:**

```json
[
  {
    "courseLength": 30.0,
    "resultDataPoints": [
      {
        "depth": 5000.0,
        "qcStatus": "Warning",
        "violations": [
          {
            "ruleName": "Dogleg Severity Check",
            "severity": "Warning",
            "message": "Dogleg severity 4.5°/100ft exceeds warning threshold",
            "thresholdValue": 3.0,
            "actualValue": 4.5
          }
        ]
      }
    ]
  }
]
```

**Status Codes:**

| Code | Description |
|------|-------------|
| 200 | Success - QC results returned |
| 400 | Bad Request - Invalid input data |
| 500 | Internal Server Error |

---

## QC Rule Agents

### Agent Interface

```csharp
public interface IQCRuleAgent
{
    string AgentName { get; }
    string RuleName { get; }
    RuleCategory Category { get; }
    int Priority { get; }
    
    bool CanProcess(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint);
    
    Task<AgentExecutionResult> ExecuteAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken = default);
}
```

### Available Agents

#### DoglegSeverityAgent (Priority: 10)

**Purpose:** Calculates dogleg severity using the minimum curvature method and validates against thresholds.

**Checks:**
- Error if dogleg > `MaxDoglegSeverityThreshold` (default: 10°/100ft)
- Warning if dogleg > `DefaultDoglegSeverityThreshold` (default: 3°/100ft)

**Requirements:** Requires previous data point for calculation.

---

#### BuildRateAgent (Priority: 20)

**Purpose:** Validates the rate of inclination change between stations.

**Checks:**
- Warning if build rate > `MaxBuildRateThreshold` (default: 5°/100ft)

---

#### WalkRateAgent (Priority: 30)

**Purpose:** Validates the rate of azimuth change (walk) between stations.

**Checks:**
- Warning if walk rate > `MaxWalkRateThreshold` (default: 5°/100ft)
- Only meaningful at inclinations > 5°

---

#### GravityFieldAgent (Priority: 40)

**Purpose:** Validates total gravity field measurements.

**Checks:**
- Error if GTotal deviates more than `GravityTolerancePercent` from `ExpectedGravity`

---

#### InclinationAgent (Priority: 50)

**Purpose:** Validates inclination measurements.

**Checks:**
- Error if inclination outside valid range (0-180°)
- Warning for excessive inclination changes between stations

---

#### AzimuthAgent (Priority: 60)

**Purpose:** Validates azimuth measurements.

**Checks:**
- Error if azimuth outside valid range (0-360°)
- Warning for sudden azimuth changes (>30° at high inclination)
- Info for unreliable azimuth at low inclination (<3°)

---

## Configuration

### QC Rules Configuration

Configure in `appsettings.json`:

```json
{
  "QCRules": {
    "DefaultDoglegSeverityThreshold": 3.0,
    "MaxDoglegSeverityThreshold": 10.0,
    "MaxBuildRateThreshold": 5.0,
    "MaxWalkRateThreshold": 5.0,
    "GravityTolerancePercent": 0.3,
    "ExpectedGravity": 1.0,
    "EnableParallelExecution": true,
    "MaxDegreeOfParallelism": 4
  }
}
```

### Configuration Options

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `DefaultDoglegSeverityThreshold` | double | 3.0 | Warning threshold (°/100ft) |
| `MaxDoglegSeverityThreshold` | double | 10.0 | Error threshold (°/100ft) |
| `MaxBuildRateThreshold` | double | 5.0 | Max build rate (°/100ft) |
| `MaxWalkRateThreshold` | double | 5.0 | Max walk rate (°/100ft) |
| `GravityTolerancePercent` | double | 0.3 | Gravity tolerance (%) |
| `ExpectedGravity` | double | 1.0 | Expected gravity (g) |
| `EnableParallelExecution` | bool | true | Enable parallel agents |
| `MaxDegreeOfParallelism` | int | 4 | Max parallel threads |

---

## Extending the System

### Creating a New QC Agent

1. **Create the agent class:**

```csharp
public class CustomAgent : BaseQCRuleAgent
{
    public CustomAgent(ILogger<CustomAgent> logger) : base(logger) { }

    public override string AgentName => "CustomAgent";
    public override string RuleName => "Custom Validation";
    public override RuleCategory Category => RuleCategory.Custom;
    public override int Priority => 70;

    protected override Task<List<QCViolation>> ExecuteRuleAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var violations = new List<QCViolation>();
        
        // Your validation logic here
        
        return Task.FromResult(violations);
    }
}
```

2. **Register in `Startup.cs`:**

```csharp
private void ConfigureAgentServices(IServiceCollection services)
{
    // Existing agents...
    services.AddScoped<IQCRuleAgent, CustomAgent>();
}
```

The orchestrator will automatically pick up the new agent and execute it based on priority.

---

## Observability

### Logging

The application uses **Serilog** with structured logging:

```csharp
_logger.LogInformation("Processing data point at depth {Depth}", dataPoint.Depth);
```

Configure in `appsettings.json`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" }
    ]
  }
}
```

### OpenTelemetry

The application exports traces and metrics via OpenTelemetry. Configure exporters based on your infrastructure (Jaeger, Zipkin, OTLP, etc.).

### Health Checks

| Endpoint | Purpose |
|----------|---------|
| `/healthz` | Liveness probe |
| `/readyz` | Readiness probe |

---

## Deployment

### Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SDS.SurveyQC.Processor.dll"]
```

### Kubernetes

The health check endpoints are Kubernetes-ready:

```yaml
livenessProbe:
  httpGet:
    path: /healthz
    port: 80
  initialDelaySeconds: 10
  periodSeconds: 10

readinessProbe:
  httpGet:
    path: /readyz
    port: 80
  initialDelaySeconds: 5
  periodSeconds: 5
```

---

## Appendix

### Violation Severity Levels

| Level | Description |
|-------|-------------|
| `Info` | Informational, no action required |
| `Warning` | Potential issue, review recommended |
| `Error` | Critical issue, requires attention |

### Rule Categories

| Category | Description |
|----------|-------------|
| `DoglegSeverity` | Wellbore curvature checks |
| `Inclination` | Inclination angle validation |
| `Azimuth` | Azimuth direction validation |
| `GravityField` | Gravity measurement validation |
| `MagneticField` | Magnetic field validation |
| `BuildRate` | Inclination change rate |
| `WalkRate` | Azimuth change rate |

