# SAG Main Code Execution Flow

## Scope and evidence

This report traces the main executable flows using actual `Program`, `Startup`, controller, interface, service, repository, data-provider, and algorithm code. Snippets are intentionally short. Each connection is explained in one simple line.

The workspace has many class-library, test, launcher, installer, sample, and duplicate projects. Those projects do not all have an independent runtime entry point. The sections below trace each executable product family and identify how its supporting projects participate.

Generated/dependency folders such as `bin`, `obj`, `node_modules`, `packages`, `.vs`, `.angular`, and build output were excluded.

Within a product section, a path beginning with `...\` continues the full product path shown in that section's preceding file heading; the source files were inspected at those corresponding workspace locations.

## Overall execution map

```mermaid
flowchart TD
    Launcher["Desktop launchers / Program.Main"] --> Hosts["ASP.NET hosts"]
    Hosts --> Controllers["Controllers / API endpoints"]
    Controllers --> Interfaces["Injected interfaces"]
    Interfaces --> Services["Application services"]
    Services --> Repositories["Repositories / data providers"]
    Repositories --> DB["Database / ADI / WITSML / external systems"]
    Services --> Algorithms["Processors / rules / physics algorithms"]
    Algorithms --> Results["DTOs / compressed API responses / persisted state"]
    Results --> Clients["Web clients / desktop clients / other services"]
```

## 1. Aramco Survey QC

### Projects participating

| Project | Runtime role |
|---|---|
| `Sperry.Survey.QC.Launcher` | Starts the Survey QC and WITSML server processes and the web client. |
| `Sperry.Survey.QC.Server` | Main Survey QC HTTP API and SignalR host. |
| `Sperry.Survey.QC.Services` | Queued survey-processing and state-management services. |
| `Sperry.Survey.QC.Repository` | Entity Framework persistence for wellbore and survey state. |
| `Sperry.Survey.QC.Common` | Shared interfaces, models, constants, and services. |
| `Halliburton.Core.Units` | Unit abstractions used by QC calculations. |

### Launcher to server

**File:** `C:\SAG\MxS-Cloud\Aramco\Code\Launcher\Sperry.Survey.QC.Launcher\MainWindow.xaml.cs`

```csharp
StartServer(54501, "Sperry.Survey.QC.Server.exe");
StartServer(54502, "Sperry.Survey.QC.WITSML.Server.exe");
```

**Connection:** The desktop launcher starts the main QC API on port `54501` and the WITSML API on port `54502`.

### Host and dependency injection

**File:** `C:\SAG\MxS-Cloud\Aramco\Code\Server\Sperry.Survey.QC.Server\Program.cs`

```csharp
builder.Services.RegisterServices(builder.Configuration);
app.MapControllers();
app.MapHub<...>();
```

**Connection:** `Program.Main` registers the service graph and exposes controller and SignalR endpoints.

**File:** `C:\SAG\MxS-Cloud\Aramco\Code\Server\Sperry.Survey.QC.Server\Extensions\ServiceExtensions.cs`

```csharp
services.AddSingleton<ISurveyQCStateManager, SurveyQCStateManager>();
services.AddSingleton<ISurveyQCProcessor, SurveyQCProcessor>();
services.AddTransient<IWellboreRepository, WellboreRepository>();
services.AddTransient<IWellboreConversionService, WellboreConversionService>();
```

**Connection:** Controllers receive interfaces, and the container supplies the concrete processor, state manager, conversion service, and repository.

### Request to processing and persistence

**File:** `...\Server\Sperry.Survey.QC.Server\Controllers\ProcessManagerController.cs`

```csharp
public IActionResult ProcessRequest(ProcessRequestPayload payload)
{
    return Ok(_surveyQCProcessor.ProcessRequest(payload));
}
```

**Connection:** The process endpoint hands each incoming payload to `SurveyQCProcessor`.

**File:** `...\Server\Sperry.Survey.QC.Services\SurveyQCProcessor.cs`

```csharp
_surveyPayloads.Enqueue(processRequestPayload);
Process(processRequestPayload);
```

**Connection:** The processor queues payloads and runs the survey conversion, validation, and calculation pipeline.

**File:** `...\Server\Sperry.Survey.QC.Services\SurveyQCStateManager.cs`

```csharp
_wellboreRepository.SaveWellboreInfo(wellboreInfo);
_wellboreRepository.SaveWellBoreSurveys(wellboreSurvey, wellboreId);
```

**Connection:** The state manager mirrors calculated in-memory state into the repository.

**File:** `...\Server\Sperry.Survey.QC.Repository\WellboreRepository.cs`

```csharp
using (SurveyQCDbContext context = new SurveyQCDbContext(...))
{
    context.SaveChanges();
}
```

**Connection:** The repository persists wellbore and survey entities through Entity Framework.

### Read path

**File:** `...\Server\Sperry.Survey.QC.Server\Controllers\WellsController.cs`

```csharp
return Ok(_surveyQCStateManager.GetWellboreSurveys(wellboreId));
```

**Connection:** UI read requests use the controller → state manager → repository path.

## 2. Aramco WITSML

### Projects participating

| Project | Runtime role |
|---|---|
| `Sperry.Survey.QC.WITSML.Server` | Separate WITSML HTTP host. |
| `Sperry.Survey.QC.WITSML.Services` | Polling, translation, and connection-management services. |
| `Sperry.Survey.QC.WITSML.DataProvider` | WITSML data access boundary. |
| `Sperry.Survey.QC.WITSML.Common` | Shared transport models and HTTP communication. |
| `Sperry.Witsml.Tester` | Desktop/test client for WITSML behavior. |

**File:** `...\Witsml\Sperry.Survey.QC.WITSML.Server\Program.cs`

```csharp
CreateWebHostBuilder(args).Build().Run();
```

**Connection:** The WITSML process hosts its own API, configured for port `54502`.

**File:** `...\Witsml\Sperry.Survey.QC.WITSML.Server\Startup.cs`

```csharp
services.AddScoped<IJobManagerService, JobManagerService>();
services.AddScoped<IWitsmlConnectionInfoManager, WitsmlConnectionInfoManager>();
services.AddScoped<IServerCommunicator, ServerCommunicator>();
```

**Connection:** DI connects WITSML controllers to the polling, connection, and HTTP communication services.

**File:** `...\Witsml\Sperry.Survey.QC.WITSML.Server\Controllers\JobManagerController.cs`

```csharp
return Ok(_jobManagerService.StartProcessing());
```

**Connection:** Starting the job creates the recurring WITSML polling process.

**File:** `...\Witsml\Sperry.Survey.QC.WITSML.Services\JobManagerService.cs`

```csharp
GetWellListIds();
GetWellboreListIds();
GetTrajectoryIds();
GetTrajectoryData();
```

**Connection:** The job walks from wells to wellbores to trajectories and retrieves survey data.

```csharp
_witsmlModelTranslator.GetWellboreSurvey(localTrajectoryStationModel);
_serverCommunicator.PostAsync<bool>(..., processRequestPayload);
```

**Connection:** WITSML data is translated into QC payloads and posted to the Survey QC API.

**File:** `...\Witsml\Sperry.Survey.QC.WITSML.Common\Services\ServerCommunicator.cs`

```csharp
return await client.PostAsJsonAsync(url, payload);
```

**Connection:** The common communicator sends JSON over HTTP to the configured Survey QC server.

## 3. MaxSurvey launcher and WebApp

### Projects participating

The main MaxSurvey host family is composed of `Sperry.MxS.Launcher`, `Sperry.MxS.WebApp.Server`, `Sperry.MxS.WebApp.Services`, `Sperry.MxS.WebApp.Common`, and communicators that forward requests to `CoordSys`, `DataProvider`, `Processor`, `Reporting`, and other server projects.

**File:** `C:\SAG\MxS-Cloud\CodeEx\Server\Launcher\Sperry.MxS.Launcher\Sperry.MxS.Launcher\MainWindow.xaml.cs`

```csharp
private const string ProcessorExeName = "Sperry.MxS.Processor.Server.exe";
private const string WebAppExeName = "Sperry.MxS.WebApp.Server.exe";
private const string DataProviderExeName = "Sperry.MxS.DataProvider.Server.exe";
```

**Connection:** The launcher starts the WebApp, processor, data provider, CoordSys, QueryInsite, and reporting executables.

**File:** `...\Server\WebApp\Sperry.MxS.WebApp.Server\Program.cs`

```csharp
builder.Services.AddWebAppConfiguration(builder.Configuration);
builder.Services.AddWebAppServices();
app.MapControllers();
```

**Connection:** WebApp is the client-facing API façade and registers its forwarding services.

**File:** `...\Server\WebApp\Sperry.MxS.WebApp.Server\Controllers\CoordSysController.cs`

```csharp
result = _coordSysService.CalculateMagValues(magValues);
if (result.Success) return Ok(result);
```

**Connection:** The WebApp controller delegates magnetic calculations to the injected CoordSys service.

**File:** `...\Server\WebApp\Sperry.MxS.WebApp.Services\MxSCoordSysService.cs`

```csharp
return _coordSysCommunicator.PostToServer<CalcMagValues>(
    "CoordSys/CalculateMagValues", magValues);
```

**Connection:** The WebApp sends the calculation request to the standalone CoordSys server over HTTP.

## 4. MaxSurvey Processor

### Projects participating

`Sperry.MxS.Processor.Server` is the HTTP host. Its main supporting projects are `Sperry.MxS.Processor.Services`, `Sperry.MxS.Processor.Common`, `Sperry.MxS.Processor.RulesEngine`, `Sperry.MxS.Processor.RulesEngine.SessionManager`, `Sperry.MxS.Processor.ASA`, `Sperry.MxS.Processor.Odisseus`, `Sperry.MxS.Processor.WorkBench`, `Cazandra`, `Icarus`, and the processor test project.

**File:** `...\Server\Processor\Sperry.MxS.Processor.Server\Program.cs`

```csharp
builder.Services.AddProcessorConfiguration(builder.Configuration);
builder.Services.AddProcessorServices();
app.MapControllers();
```

**Connection:** The processor host registers its algorithms/services and exposes API controllers.

**File:** `...\Server\Processor\Sperry.MxS.Processor.Server\Controllers\ProcessSurveysController.cs`

```csharp
byte[] updatedWell =
    _surveyProcessorService.ProcessRawSurveys(processingPayload);
if (updatedWell != null) return Ok(result);
```

**Connection:** The controller passes raw survey input to `ISurveyProcessorService`.

**File:** `...\Server\Processor\Sperry.MxS.Processor.Services\SurveyProcessorService.cs`

```csharp
SortTheSurveys(unfilteredCorrectedSurveys);
processedCorrectedSurveys =
    ProcessSurveysWithBasicAlgorithms(filteredCorrectedSurveys, ...);
ProcessMSACalculations(processedCorrectedSurveys, ...);
```

**Connection:** The service sorts surveys, runs basic algorithms, performs MSA calculations, and continues with configured QC/ASA processing.

**File:** `...\Server\Processor\DependencyInjection\RegisterServiceExtensions.cs`

```csharp
services.AddScoped<ISurveyProcessorService, SurveyProcessorService>();
services.AddScoped<IMxSWellRepository, MxSWellRepository>();
```

**Connection:** DI supplies the processor service and repository used for persistence and retrieval.

## 5. MaxSurvey DataProvider

### Projects participating

`Sperry.MxS.DataProvider.Server` hosts the API; `Sperry.MxS.DataProvider.Services` implements application operations; `Sperry.MxS.DataProvider.Common` supplies shared contracts; `Sperry.MxS.Core.Repository`, `Sperry.MxS.Core.Infrastructure`, and `Sperry.MxS.Core.Common` support database and shared models.

**File:** `...\Server\DataProvider\Sperry.MxS.DataProvider.Server\Program.cs`

```csharp
builder.Services.AddDataProviderConfiguration(builder.Configuration);
builder.Services.AddDataProviderServices();
app.MapControllers();
```

**Connection:** The host registers the data-provider graph and maps its controllers.

**File:** `...\Server\DataProvider\Sperry.MxS.DataProvider.Server\Controllers\WellController.cs`

```csharp
var wells = _wellService.GetWells(searchRequest);
byte[] data = GZipCompression.SerializeAndCompress(wells.Data);
return Ok(result);
```

**Connection:** The controller gets wells from the service, compresses the result, and returns it to the caller.

**File:** `...\Server\DataProvider\Sperry.MxS.DataProvider.Services\MxSWellService.cs`

```csharp
Expression<Func<Well, bool>> predicate =
    BuildSearchExpression(searchRequest);
result.Data = _wellRepository.GetWells(predicate);
```

**Connection:** The service converts the API search request into a repository query.

**File:** `...\Server\Core\Sperry.MxS.Core.Repository\MxSWellRepository.cs`

```csharp
using (MxSDBContext context = new MxSDBContext(...))
{
    List<Well> wells = context.Well.Where(where).ToList();
}
```

**Connection:** The repository executes the well query through Entity Framework.

## 6. MaxSurvey CoordSys

### Projects participating

`Sperry.MxS.CoordSys.Server` hosts the API; `Sperry.MxS.CoordSys.Service` implements magnetic calculations; `Sperry.MxS.CoordSys.Common` contains shared contracts; `Sperry.MxS.CoordSys.ThirdPartyWrapper` wraps external calculation dependencies.

**File:** `...\Server\CoordSys\Sperry.MxS.CoordSys.Server\Program.cs`

```csharp
.UseUrls("http://*:52325")
.UseStartup<Startup>();
```

**Connection:** The CoordSys process hosts its MVC API on port `52325`.

**File:** `...\Server\CoordSys\Sperry.MxS.CoordSys.Server\Controllers\CoordSysController.cs`

```csharp
result = _coordSysService.CalculateMagValues(magValues);
if (result.Success) return Ok(result);
```

**Connection:** The controller delegates magnetic-value calculation to `IMxsCoordSysService`.

**File:** `...\Server\CoordSys\Sperry.MxS.CoordSys.Service\MxSMagneticModelService.cs`

```csharp
public class MxSMagneticModelService : IMxSMagneticModelService
```

**Connection:** The service implements the magnetic-model contract used by the CoordSys API.

## 7. MaxSurvey Observatory

### Projects participating

`Sperry.MxS.ObservatoryService.Server` hosts the API; `Sperry.MxS.ObservatoryService.Services` contains station logic; `Sperry.MxS.ObservatoryService.Common` contains contracts/models; repository interfaces connect to persistence.

**File:** `...\Server\ObservatoryService\Sperry.MxS.ObservatoryService.Server\Program.cs`

```csharp
builder.Services.AddObservatoryServiceConfiguration(builder.Configuration);
builder.Services.AddObservatoryServices();
ObservatoryService.OnStart();
```

**Connection:** The host registers services, starts observatory initialization, and then serves requests.

**File:** `...\Server\ObservatoryService\Sperry.MxS.ObservatoryService.Services\Observatoryservice.cs`

```csharp
public class Observatoryservice : IMxSServerObservatoryService
{
    private readonly IMxSObservatoryRepository _observatoryRepository;
}
```

**Connection:** The service implements the observatory contract and delegates storage to its repository.

```csharp
_observatoryRepository.AddObservatoryStationData(newObsStationsData);
```

**Connection:** New station data is inserted through the repository after existing station checks.

## 8. MaxSurvey Reporting

### Projects participating

`Sperry.MxS.Reporting.Server` hosts reporting; `Sperry.MxS.Reporting.Services` orchestrates reports; `Sperry.MxS.Reporting.Common`, `Control`, `Infrastructure`, `ReportDoc`, and `Logging` provide models, report controls, infrastructure, document generation, and logging.

**File:** `...\Server\Reporting\Sperry.MxS.Reporting.Server\Controllers\CustomerReportController.cs`

```csharp
result = _customerReportService.GenerateMasterTemplate(
    payload, userName, _isProcessing);
return Ok(result);
```

**Connection:** The controller delegates report generation to `IMxSCustomerReportService`.

**File:** `...\Server\Reporting\Sperry.MxS.Reporting.Services\MxSCustomerReportService.cs`

```csharp
Well well = GZipCompression.DecompressAndDeserialize<Well>(wellResult.Data);
return _customerReport.GenerateReport(...);
```

**Connection:** The service decompresses the well, resolves report inputs, and invokes the document generator.

## 9. MaxSurvey Agent

### Projects participating

`Sperry.MxS.Agent.Server` hosts the API; `MaxSurvey.Agent.Services` contains send/receive orchestration; `MaxSurvey.Agent.AdiDataProvider` reads local ADI; `MaxSurvey.Agent.Infrastructure` and `MaxSurvey.Agent.Common` provide infrastructure and contracts; `Sperry.MxS.Agent.Launcher` starts the process.

**File:** `...\Agent\Server\Sperry.MxS.Agent.Server\Program.cs`

```csharp
.UseUrls("http://*:52335")
.UseStartup<Startup>();
```

**Connection:** The Agent API listens on port `52335`.

**File:** `...\Agent\Server\Sperry.MxS.Agent.Server\Startup.cs`

```csharp
services.AddSingleton<ISendService, SendService>();
services.AddSingleton<IReceiveService, ReceiveService>();
services.AddSingleton<IWellMonitor, AdiWellMonitor>();
```

**Connection:** DI connects HTTP endpoints to synchronization services and the local ADI monitor.

**File:** `...\Agent\Server\Sperry.MxS.Agent.Server\Controllers\MxSAgentController.cs`

```csharp
_sendService.SendAll();
_receiveService.ReceiveAll();
```

**Connection:** Agent endpoints trigger outbound rig synchronization and inbound survey/IFS synchronization.

**File:** `...\Agent\Server\MaxSurvey.Agent.Services\ReceiveService.cs`

```csharp
UpdateToken();
lock (_receiveLock)
{
    ReceiveSurveys(true);
}
```

**Connection:** Receiving refreshes authentication, serializes the operation, and pulls survey data.

**File:** `...\Agent\Server\MaxSurvey.Agent.AdiDataProvider\AdiWellMonitor.cs`

```csharp
return _adiConnection.QueryRunList(wellId, false);
```

**Connection:** The local ADI monitor supplies well-run data to the Agent workflows.

## 10. SurveyCombiner WebApp and ADI Processor

### Projects participating

| Project group | Flow role |
|---|---|
| `Sperry.SurveyCombiner.WebApp.Server` | Client-facing API host. |
| `Sperry.SurveyCombiner.WebApp.Services` | Forwards requests to the processor. |
| `Sperry.SurveyCombiner.WebApp.Common` | Shared web contracts. |
| `Sperry.SurveyCombiner.ADI.Processor.Server` | ADI processor API host. |
| `Sperry.SurveyCombiner.ADI.Processor.Services` | Processor orchestration. |
| `Sperry.SurveyCombiner.ADI.Processor.DataReader` | ADI reads and survey conversion. |
| `Sperry.SurveyCombiner.ADI.Processor.Common` | Shared processor contracts/models. |
| `Sperry.SurveyCombiner.Core.Common` | Shared core models, routes, and helpers. |

### WebApp forwarding flow

**File:** `...\SurveyCombiner\Code\Server\WebApp\Sperry.SurveyCombiner.WebApp.Server\Program.cs`

```csharp
builder.WebHost.UseUrls(SurveyCombinerConstants.WebAppUrl);
builder.Services.RegisterServices(builder.Configuration);
```

**Connection:** The WebApp host registers controllers and service implementations on its configured URL.

**File:** `...\WebApp\Sperry.SurveyCombiner.WebApp.Server\Extensions\ServiceExtensions.cs`

```csharp
services.AddScoped<IJobManagerService, JobManagerService>();
services.AddScoped<IServerCommunicator, ServerCommunicator>();
```

**Connection:** WebApp controllers receive a job service that communicates with the ADI processor.

**File:** `...\WebApp\Sperry.SurveyCombiner.WebApp.Server\Controllers\JobManagerController.cs`

```csharp
return await _jobManagerService.DatabaseWells(databaseServerInfo);
```

**Connection:** The controller delegates database-well and processing requests to the WebApp service.

**File:** `...\WebApp\Sperry.SurveyCombiner.WebApp.Services\JobManagerService.cs`

```csharp
return _serverCommunicator.GetAsync<SurveyCombinerResult<DatabaseWellsInformation>>(
    ServerEnum.ADIProcessor, ...);
```

**Connection:** The WebApp forwards the request to the ADI Processor over the shared communicator.

### ADI processor flow

**File:** `...\SurveyCombiner\Code\Server\Processor\Sperry.SurveyCombiner.ADI.Processor.Server\Startup.cs`

```csharp
services.AddScoped<IJobManagerService, JobManagerService>();
services.AddScoped<IAdiDataProvider, AdiDataProvider>();
services.AddSingleton<IAdiDBConnection, AdiDBConnection>();
```

**Connection:** The processor connects its controller to job orchestration and ADI data access.

**File:** `...\ADI.Processor.Server\Controllers\JobManagerController.cs`

```csharp
return await _jobManagerService.Process(memoryProcessPayload);
```

**Connection:** The processor endpoint passes the request into its application service.

**File:** `...\ADI.Processor.Services\JobManagerService.cs`

```csharp
MemoryProcessResponse inputs =
    _adiDataProvider.GetMemoryProcessInputs(memoryProcessPayload);
```

**Connection:** The job service asks the ADI provider to build process inputs.

**File:** `...\ADI.Processor.DataReader\AdiDataProvider.cs`

```csharp
using (AdiDB adiConnection = AdiDBHelper.CreateAdiConnection(...))
{
    memoryProcessResponse.PrimarySurveyInputs.AddRange(
        GetAllInputsSurveys(...));
}
```

**Connection:** The data reader opens ADI, reads rows, and converts them into survey inputs.

## 11. SurveyQCGlobal processor and data provider

### Processor projects

`SDS.SurveyQC.Processor` hosts the API; `SDS.SurveyQC.Processor.Services` contains `QCProcessorService` and `AgentOrchestrator`; `SDS.SurveyQC.Processor.Common` contains agent contracts/models; `SDS.SurveyQC.Common` contains shared data contracts; `SDS.SurveyQC.Processor` also contains the QC agent implementations.

**File:** `...\SurveyQCGlobal\Processor\SDS.SurveyQC.Processor\Startup.cs`

```csharp
services.AddScoped<IQCRuleAgent, DoglegSeverityAgent>();
services.AddScoped<IQCRuleAgent, BuildRateAgent>();
services.AddScoped<IQCRuleAgent, WalkRateAgent>();
```

**Connection:** Startup registers the rule agents that evaluate each survey point.

**File:** `...\SurveyQCGlobal\Processor\SDS.SurveyQC.Processor\Controllers\v1\SurveyQCProcessorController.cs`

```csharp
var result = await _processorService.ProcessAsync(
    processPacket, cancellationToken);
return Ok(result);
```

**Connection:** The `/process` endpoint delegates a validated packet to `IQCProcessorService`.

**File:** `...\SurveyQCGlobal\Processor\SDS.SurveyQC.Processor.Services\QCProcessorService.cs`

```csharp
var dataset = await ProcessDataPointsAsync(
    processPacket.SurveyDataPoints, cancellationToken);
```

**Connection:** The service sends all survey points into the orchestration pipeline.

**File:** `...\SurveyQCGlobal\Processor\SDS.SurveyQC.Processor.Services\AgentOrchestrator.cs`

```csharp
result.AgentResults = await ExecuteAgentsInParallelAsync(
    dataPoint, previousDataPoint, configuration, cancellationToken);
```

**Connection:** Each point is evaluated against the previous point by the configured QC agents.

### Data provider to processor

**File:** `...\SurveyQCGlobal\DataProvider\SDS.SurveyQC.DataProvider\Startup.cs`

```csharp
services.AddTransient<IDataProvider, AdiDataProvider>();
services.AddSingleton<IJobManager, JobManager>();
services.AddSingleton<IServerCommunicator, ServerCommunicator>();
```

**Connection:** The data provider connects monitoring jobs, ADI access, and HTTP communication.

**File:** `...\SurveyQCGlobal\DataProvider\SDS.SurveyQC.DataProvider\Controllers\v1\JobManagerController.cs`

```csharp
return await _jobManager.StartMonitoring(
    surveyQCMonitorRequest);
```

**Connection:** The monitoring endpoint starts a well/run monitoring job.

**File:** `...\SurveyQCGlobal\DataProvider\SDS.SurveyQC.DataProvider\Services\JobManager.cs`

```csharp
var results = await _serverCommunicator.PostAsync<
    List<SurveyQCResultDataset>>(
    ServerEnum.Processor, ...);
```

**Connection:** The monitoring job posts collected survey data to the QC Processor API.

**File:** `...\SurveyQCGlobal\DataProvider\SDS.SurveyQC.AdiServices\AdiDataProvider.cs`

```csharp
AdiDB? adiDB = CreateAdiConnection(wellIdentifier);
```

**Connection:** The ADI provider opens the local ADI database to collect survey points.

## 12. Standalone sag-correction API

### Projects participating

`Spery.MxS.SagCorrection.Server` and the duplicate `Spery.MxS.SagCorrection.Server 1` contain the same API shape. The API server references `SagCorrection.Algorithm`; the algorithm uses `GenericBHAModel`-style physics model types. `Sag Correction(MaxBHA)` is the older desktop application.

### API host to algorithm

**File:** `C:\SAG\Spery.MxS.SagCorrection.Server 1\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server\Program.cs`

```csharp
Log.Information("Starting Sag Correction API host");
CreateWebHostBuilder(args).Build().Run();
```

**Connection:** `Program.Main` starts the ASP.NET host and selects `Startup`.

**File:** `...\Spery.MxS.SagCorrection.Server\Startup.cs`

```csharp
services.AddMvc();
services.AddSingleton<ISagCorrectionRunner, SagCorrectionRunner>();
```

**Connection:** MVC routes requests and DI supplies the runner implementation.

**File:** `...\Controllers\SagCorrectionController.cs`

```csharp
SagCorrectionRequest domain = SagCorrectionMapper.ToDomain(request);
SagCorrectionResult result = _runner.Run(domain);
```

**Connection:** The controller maps the HTTP DTO to an algorithm request and invokes the runner.

**File:** `...\Services\ISagCorrectionRunner.cs`

```csharp
SagCorrectionResult Run(SagCorrectionRequest request);
```

**Connection:** The interface isolates the API controller from calculation implementation.

**File:** `...\Services\SagCorrectionRunner.cs`

```csharp
private readonly SagCorrectionService _service = new SagCorrectionService();
return _service.Correct(request);
```

**Connection:** The runner calls the algorithm service, serializing Regulus/MATLAB requests when required.

**File:** `C:\SAG\SagCorrection.Algorithm\SagCorrection.Algorithm\SagCorrectionService.cs`

```csharp
ComplexModel model = SagModelBuilder.Build(request, out EngineArg arg);
model.ForceSolver = solver;
return Run(model, arg, request.Stations);
```

**Connection:** The algorithm builds a physics model, selects an optional force solver, and calculates station results.

**File:** `...\SagCorrection.Algorithm\Calc\SagCorrectionCalculator.cs`

```csharp
for (int i = 0; i < surveyList.Count; i++)
    CalculateSurveyPoint(i);
```

**Connection:** The calculator processes every survey station.

**File:** `...\SagCorrection.Algorithm\Engine\ComplexModel.cs`

```csharp
IModel m = getModel();
status = m.CalculateForce();
```

**Connection:** The model dispatches force calculation to the selected tool model.

### Regulus force-solver branch

**File:** `...\SagCorrection.Algorithm\Engine\DDE\IDdeForceSolver.cs`

```csharp
string Force(string requestJson);
string Rate(string requestJson);
```

**Connection:** The interface abstracts the external/native force and rate solver.

**File:** `...\SagCorrection.Algorithm\Matlab\MatlabDdeForceSolver.cs`

```csharp
var result = DDECalcService.Instance.CalculateModelForce(inputs, calcRate);
return JsonConvert.SerializeObject(result);
```

**Connection:** The MATLAB bridge converts JSON input, calls the singleton native model, and returns JSON output.

### Legacy desktop flow

**File:** `C:\SAG\Sag Correction(MaxBHA)\Sag Correction(MaxBHA)\SagCorrection.cs`

```csharp
Application.EnableVisualStyles();
Application.Run(new SagCorrection());
```

**Connection:** The legacy WinForms executable starts the desktop sag-correction UI.

**File:** `...\Sag Correction(MaxBHA)\BHACalcThread.cs`

```csharp
SurveyCalc.CalcSurveyCorrect();
updateFinalResults(calcResults);
```

**Connection:** The desktop calculation thread runs the legacy survey calculator and updates UI results.

## 13. Supporting and non-entry-point projects

The following projects participate as libraries, tests, utilities, or packaging rather than as one central request flow:

- `DrillingUtilities` — standalone utility library/application; no shared host flow was inferred without a traced caller.
- `GenericBHAModel` — physics/model library consumed by sag-correction calculation paths; `GenericBHAModelTests` executes tests against it.
- `SagCorrection.Algorithm` — algorithm library called by both sag-correction API copies.
- `Sperry.Survey.QC.Common`, `Halliburton.Core.Units`, `Sperry.Witsml.Service`, `Sperry.Survey.QC.WITSML.Common`, and `SDS.SurveyQC.Common` — shared contracts/models/helpers used by their product hosts.
- `Sperry.MxS.*.Common`, `Infrastructure`, `Repository`, `Services`, `RulesEngine`, `SessionManager`, `Control`, `ReportDoc`, and `ThirdPartyWrapper` projects — supporting libraries called through the host/service flows above.
- `*Tests`, `WitsmlTester`, `NuGet` sample projects, `Utilities`, `Installer`, `Documentation`, `deploy`, `Dotfuscated`, and `PreEmptive-Config` — test, sample, packaging, documentation, deployment, or tooling projects; they are not part of the normal server request path unless explicitly launched.

## Cross-project flow summary

```mermaid
flowchart LR
    QCWitsml["WITSML JobManager"] -->|HTTP JSON| QCServer["Survey QC Server"]
    QCServer --> QCService["SurveyQCProcessor"]
    QCService --> QCRepo["WellboreRepository"]
    QCRepo --> QCDB["SurveyQCDbContext"]

    WebApp["MaxSurvey WebApp"] -->|HTTP communicator| Processor["MaxSurvey Processor"]
    WebApp -->|HTTP communicator| DataProvider["MaxSurvey DataProvider"]
    Processor --> ProcessorService["SurveyProcessorService"]
    DataProvider --> WellService["MxSWellService"]
    WellService --> WellRepo["MxSWellRepository"]

    CombinerWeb["SurveyCombiner WebApp"] -->|ServerCommunicator| CombinerProcessor["ADI Processor"]
    CombinerProcessor --> AdiJob["ADI JobManagerService"]
    AdiJob --> AdiReader["AdiDataProvider"]
    AdiReader --> ADI["ADI database"]

    GlobalData["SurveyQCGlobal DataProvider"] -->|ServerCommunicator| GlobalProcessor["SurveyQCGlobal Processor"]
    GlobalProcessor --> Orchestrator["AgentOrchestrator"]
    Orchestrator --> Agents["QC rule agents"]

    SagAPI["Sag Correction API"] --> SagRunner["SagCorrectionRunner"]
    SagRunner --> SagService["SagCorrectionService"]
    SagService --> SagCalc["SagCorrectionCalculator"]
    SagCalc --> Force["ComplexModel / IModel"]
```

## Limits of this flow report

- The report traces the main executable paths, not every method in all 103 projects.
- It does not claim that every class in a library executes on every request.
- HTTP, database, ADI, WITSML, native DLL, and MATLAB boundaries are shown only where the inspected code establishes them.
- Duplicate sag-correction trees are separate physical copies with equivalent flow.
