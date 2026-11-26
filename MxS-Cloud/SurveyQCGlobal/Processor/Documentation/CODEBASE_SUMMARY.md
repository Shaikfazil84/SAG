# SurveyQC Processor - Codebase Summary

## Overview

The **SurveyQC Processor** is a .NET 9 Web API application designed for **quality control (QC) validation of directional drilling survey data**. It employs an **agentic AI architecture** where specialized agents independently evaluate survey measurements against configurable rules, with an orchestrator coordinating their execution.

---

## Solution Structure

The solution consists of **two projects**:

| Project | Purpose |
|---------|---------|
| `SDS.SurveyQC.Processor` | Main Web API service containing controllers, agents, and orchestration logic |
| `SDS.SurveyQC.Common` | Shared library with models, interfaces, and common utilities |

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                    SurveyQC Processor API                          │
├─────────────────────────────────────────────────────────────────────┤
│  ┌─────────────────────────────────────────────────────────────┐   │
│  │              SurveyQCProcessorController                    │   │
│  │              (REST API Endpoint - v1)                       │   │
│  └─────────────────────────┬───────────────────────────────────┘   │
│                            │                                        │
│  ┌─────────────────────────▼───────────────────────────────────┐   │
│  │                  QCProcessorService                         │   │
│  │          (Processes survey data packets)                    │   │
│  └─────────────────────────┬───────────────────────────────────┘   │
│                            │                                        │
│  ┌─────────────────────────▼───────────────────────────────────┐   │
│  │                 AgentOrchestrator                           │   │
│  │      (Coordinates parallel/sequential agent execution)     │   │
│  └─────────────────────────┬───────────────────────────────────┘   │
│                            │                                        │
│  ┌─────────────────────────▼───────────────────────────────────┐   │
│  │                    QC Rule Agents                           │   │
│  │  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │   │
│  │  │  Dogleg      │  │  BuildRate   │  │  WalkRate    │      │   │
│  │  │  Severity    │  │  Agent       │  │  Agent       │      │   │
│  │  └──────────────┘  └──────────────┘  └──────────────┘      │   │
│  │  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │   │
│  │  │  Gravity     │  │ Inclination  │  │  Azimuth     │      │   │
│  │  │  Field       │  │  Agent       │  │  Agent       │      │   │
│  │  └──────────────┘  └──────────────┘  └──────────────┘      │   │
│  └─────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Core Components

### 1. Entry Point (`Program.cs`)
- Bootstraps the ASP.NET Core application
- Configures **Serilog** for structured logging
- Loads cascading configuration from `appsettings.json` files
- Delegates service configuration to `Startup.cs`

### 2. Startup Configuration (`Startup.cs`)
- Registers all QC rule agents with dependency injection
- Configures API versioning (URL segment, header, media type)
- Sets up OpenTelemetry for distributed tracing/metrics
- Configures Swagger/OpenAPI documentation
- Establishes health check endpoints (`/healthz`, `/readyz`)
- Configures CORS policies

### 3. Controller (`SurveyQCProcessorController.cs`)
- **Versioned API** (v1) with route prefix from `ApiRoutes`
- Single `POST` endpoint for processing survey data
- Accepts `SurveyQCProcessPacket` containing survey data points
- Returns `List<SurveyQCResultDataset>` with QC results
- Includes comprehensive error handling with `ProblemDetails` responses

### 4. QC Processor Service (`QCProcessorService.cs`)
- High-level service orchestrating the QC workflow
- Processes survey data across multiple course lengths
- Delegates actual rule execution to the `AgentOrchestrator`
- Tracks execution time and logging metrics

### 5. Agent Orchestrator (`AgentOrchestrator.cs`)
- **Heart of the agentic architecture**
- Manages a collection of `IQCRuleAgent` implementations
- Supports **parallel** or **sequential** agent execution based on configuration
- Aggregates violations from all agents
- Determines overall QC status for each data point
- Logs execution metrics per data point

### 6. Base QC Rule Agent (`BaseQCRuleAgent.cs`)
- Abstract base class for all QC agents
- Implements `IQCRuleAgent` interface
- Provides common functionality:
  - Execution timing
  - Error handling
  - Violation creation helpers
  - Logging infrastructure
- Subclasses implement `ExecuteRuleAsync()` for specific logic

### 7. Specialized QC Agents

| Agent | Priority | Purpose |
|-------|----------|---------|
| `DoglegSeverityAgent` | 10 | Calculates dogleg severity using minimum curvature method; checks against thresholds |
| `BuildRateAgent` | 20 | Validates build rate (inclination change rate) |
| `WalkRateAgent` | 30 | Validates walk rate (azimuth change rate at high inclinations) |
| `GravityFieldAgent` | 40 | Validates total gravity field measurements against expected values |
| `InclinationAgent` | 50 | Validates inclination values (0-180°) and rate of change |
| `AzimuthAgent` | 60 | Validates azimuth (0-360°), detects sudden changes, warns at low inclinations |

---

## Data Models (Common Library)

### `SurveyDataPoint`
Represents a single survey measurement:
- `DateTime` - Timestamp
- `Depth` - Measured depth
- `Inclination` - Angle from vertical (degrees)
- `Azimuth` - Direction (degrees)
- `GTotal` - Total gravity field
- `BTotal` - Total magnetic field
- `Dip` - Magnetic dip angle

### `QCRulesConfiguration`
Configurable QC parameters:
- Dogleg severity thresholds (default/max)
- Build rate and walk rate limits
- Gravity tolerance percentage
- Parallel execution settings

---

## Key Features

1. **Agentic Architecture** - Each QC rule is an independent, testable agent
2. **Configurable Execution** - Parallel or sequential processing
3. **Priority-Based Ordering** - Agents execute in priority order
4. **API Versioning** - Support for multiple API versions
5. **Observability** - OpenTelemetry tracing/metrics + Serilog logging
6. **Health Checks** - Kubernetes-ready health endpoints
7. **Swagger Documentation** - Auto-generated API docs

---

## Technology Stack

- **.NET 9** - Target framework
- **ASP.NET Core** - Web API framework
- **Serilog** - Structured logging
- **OpenTelemetry** - Distributed tracing and metrics
- **Swashbuckle** - Swagger/OpenAPI generation
- **Asp.Versioning** - API versioning support

---

## Data Flow

1. Client sends `POST` request with `SurveyQCProcessPacket`
2. Controller validates request and passes to `QCProcessorService`
3. Service iterates through course lengths, calling orchestrator
4. Orchestrator runs each agent (parallel/sequential) on each data point
5. Agents evaluate rules and return violations
6. Results aggregated into `SurveyQCResultDataset` objects
7. Response returned to client with all QC results

