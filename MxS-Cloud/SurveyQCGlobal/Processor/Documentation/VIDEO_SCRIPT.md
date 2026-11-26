# SurveyQC Processor - Video Script

## Video Overview
**Title:** SurveyQC Processor - Architecture & Code Walkthrough  
**Duration:** ~8-10 minutes  
**Audience:** Developers, architects, and technical stakeholders  

---

## INTRO (0:00 - 0:45)

### Visual: Title slide with project logo

**NARRATION:**
> "Welcome to this technical overview of the SurveyQC Processor - a .NET 9 microservice designed for quality control validation of directional drilling survey data."
>
> "In this video, we'll explore the architecture, understand the agentic design pattern, walk through the code structure, and see how the system processes survey data through multiple QC rule agents."
>
> "Let's dive in!"

---

## SECTION 1: WHAT DOES IT DO? (0:45 - 1:30)

### Visual: Animation showing oil well drilling with survey data points

**NARRATION:**
> "When drilling directional wells, survey instruments record measurements at various depths - things like inclination, azimuth, gravity, and magnetic field readings."
>
> "These measurements need to be validated for quality. Are the values within expected ranges? Is the dogleg severity acceptable? Are there any sudden changes that might indicate sensor issues?"
>
> "That's exactly what this processor does. It takes survey data points, runs them through a series of quality control rules, and returns detailed results with any violations found."

**KEY POINTS TO SHOW:**
- Survey data inputs (depth, inclination, azimuth, etc.)
- Processing through QC rules
- Output with violations and status

---

## SECTION 2: SOLUTION ARCHITECTURE (1:30 - 3:00)

### Visual: Solution Explorer showing project structure

**NARRATION:**
> "The solution consists of two projects. The main project, SDS.SurveyQC.Processor, is our Web API containing controllers, services, and the QC agents. The second project, SDS.SurveyQC.Common, is a shared library with data models and interfaces."

### Visual: Architecture diagram

**NARRATION:**
> "Here's the high-level architecture. At the top, we have a REST API controller that receives survey data. This passes to the QC Processor Service, which coordinates processing. The service uses an Agent Orchestrator to execute multiple QC Rule Agents."
>
> "Currently, we have six specialized agents: Dogleg Severity, Build Rate, Walk Rate, Gravity Field, Inclination, and Azimuth. Each agent focuses on one specific type of validation."

**KEY POINTS TO SHOW:**
- Two-project structure
- Layered architecture diagram
- List of six QC agents

---

## SECTION 3: THE AGENTIC PATTERN (3:00 - 4:30)

### Visual: Code showing IQCRuleAgent interface

**NARRATION:**
> "The core design pattern here is what we call an 'agentic architecture'. Each QC rule is implemented as an independent agent that conforms to the IQCRuleAgent interface."

### Visual: Highlight interface members

**NARRATION:**
> "Every agent has a name, the rule it implements, a category, and a priority. The priority determines execution order - lower numbers run first."
>
> "The key method is ExecuteAsync, which takes the current data point, the previous data point for comparison, and the configuration. It returns an execution result containing any violations found."

### Visual: BaseQCRuleAgent code

**NARRATION:**
> "We have a base class, BaseQCRuleAgent, that provides common functionality. It handles timing, error handling, logging, and violation creation. Concrete agents just need to implement the ExecuteRuleAsync method with their specific logic."

**KEY POINTS TO SHOW:**
- Interface definition
- Priority-based ordering
- Template method pattern in base class

---

## SECTION 4: AGENT ORCHESTRATOR (4:30 - 5:30)

### Visual: AgentOrchestrator.cs code

**NARRATION:**
> "The Agent Orchestrator is the heart of the system. It receives all registered agents through dependency injection and sorts them by priority."
>
> "When processing a data point, it can run agents either in parallel or sequentially - this is configurable. Parallel execution provides better throughput for high-volume scenarios."

### Visual: Show parallel vs sequential execution code

**NARRATION:**
> "After all agents execute, the orchestrator aggregates their results, collects all violations, and determines the overall QC status for that data point. The status could be Pass, Warning, or Error depending on the most severe violation found."

**KEY POINTS TO SHOW:**
- Agent collection via DI
- Parallel vs sequential execution option
- Result aggregation

---

## SECTION 5: EXAMPLE AGENT - DOGLEG SEVERITY (5:30 - 6:30)

### Visual: DoglegSeverityAgent.cs code

**NARRATION:**
> "Let's look at a concrete example - the Dogleg Severity Agent. This agent calculates how sharply the wellbore is curving using the minimum curvature method."

### Visual: Highlight the ExecuteRuleAsync method

**NARRATION:**
> "Notice the priority is 10 - this runs first. The CanProcess method checks that we have a previous data point, since we need two points to calculate the change."
>
> "In ExecuteRuleAsync, we calculate the dogleg severity and compare it against two thresholds from configuration. Values above the max threshold trigger an Error. Values above the default threshold trigger a Warning."

### Visual: Show CreateViolation call

**NARRATION:**
> "When a violation is found, we create a structured violation object with a descriptive message, severity level, and both the threshold and actual values. This gives operators clear information about what was detected."

**KEY POINTS TO SHOW:**
- Minimum curvature calculation
- Two-tier threshold checking
- Structured violation creation

---

## SECTION 6: API & DATA FLOW (6:30 - 7:30)

### Visual: SurveyQCProcessorController.cs code

**NARRATION:**
> "The API is versioned - you can see the v1 route here. The Process endpoint accepts a POST request with a SurveyQCProcessPacket."
>
> "This packet contains a list of survey data points and optionally multiple course lengths to process against."

### Visual: Show request/response JSON examples

**NARRATION:**
> "Here's what a request looks like - survey points with depth, inclination, azimuth, and sensor readings. The response returns results for each course length, with each data point showing its QC status and any violations."

### Visual: QCProcessorService.cs code

**NARRATION:**
> "The QC Processor Service handles the actual processing. It iterates through each requested course length, calls the orchestrator to process all data points, and assembles the result datasets."

**KEY POINTS TO SHOW:**
- API versioning
- Request/response structure
- Course length iteration

---

## SECTION 7: CONFIGURATION & EXTENSIBILITY (7:30 - 8:30)

### Visual: appsettings.json configuration

**NARRATION:**
> "All thresholds are configurable via appsettings. You can adjust dogleg severity limits, build and walk rate thresholds, gravity tolerance, and whether to use parallel execution."

### Visual: Startup.cs - agent registration

**NARRATION:**
> "Adding a new QC agent is straightforward. Create a class extending BaseQCRuleAgent, implement your rule logic, and register it in the DI container here in Startup. The orchestrator will automatically pick it up."

### Visual: Show health checks and observability setup

**NARRATION:**
> "The system includes health check endpoints for Kubernetes integration, Serilog for structured logging, and OpenTelemetry for distributed tracing. This makes it production-ready and observable."

**KEY POINTS TO SHOW:**
- Configuration options
- Agent registration simplicity
- Production-ready features

---

## SECTION 8: SUMMARY & CLOSING (8:30 - 9:00)

### Visual: Architecture diagram summary

**NARRATION:**
> "To summarize: The SurveyQC Processor uses an agentic architecture where each QC rule is an independent, testable component. The orchestrator coordinates execution, supporting both parallel and sequential modes."
>
> "The system is built on .NET 9, follows modern best practices, and is designed for extensibility. Adding new rules is just a matter of creating a new agent class."

### Visual: Closing slide

**NARRATION:**
> "Thanks for watching! Check out the documentation in the repository for more details on deployment, API usage, and creating custom agents."

---

## B-ROLL SUGGESTIONS

| Timestamp | Visual Suggestion |
|-----------|-------------------|
| 0:45-1:30 | Animation of drilling rig with data flowing |
| 1:30-3:00 | Visual Studio Solution Explorer, architecture diagram |
| 3:00-4:30 | Code scrolling through interface and base class |
| 4:30-5:30 | Split screen: code left, execution diagram right |
| 5:30-6:30 | Dogleg calculation diagram, code walkthrough |
| 6:30-7:30 | Swagger UI, Postman showing API calls |
| 7:30-8:30 | VS Code with appsettings, terminal output |
| 8:30-9:00 | Animated diagram with all components |

---

## SCREEN RECORDING CHECKLIST

- [ ] Visual Studio with solution open
- [ ] Solution Explorer expanded
- [ ] `Program.cs` - entry point
- [ ] `Startup.cs` - agent registration section
- [ ] `IQCRuleAgent.cs` - interface
- [ ] `BaseQCRuleAgent.cs` - base class
- [ ] `AgentOrchestrator.cs` - orchestrator logic
- [ ] `DoglegSeverityAgent.cs` - example agent
- [ ] `SurveyQCProcessorController.cs` - API endpoint
- [ ] `QCProcessorService.cs` - service logic
- [ ] Swagger UI running in browser
- [ ] `appsettings.json` - configuration
- [ ] Architecture diagram (see CODEBASE_SUMMARY.md)

---

## TALKING POINTS QUICK REFERENCE

1. **Problem:** Survey data needs QC validation
2. **Solution:** Agentic architecture with specialized rule agents
3. **Pattern:** Strategy + Template Method + Orchestrator
4. **Agents:** 6 current agents (Dogleg, Build, Walk, Gravity, Inclination, Azimuth)
5. **Execution:** Parallel or sequential, priority-ordered
6. **API:** RESTful, versioned, Swagger-documented
7. **Extensibility:** Add agents via DI registration
8. **Production:** Health checks, logging, tracing built-in

