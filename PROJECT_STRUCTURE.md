# SAG Workspace Structure

## Scope and method

This is the first-stage inventory requested for the workspace. It records folder names and project/solution metadata only. Source implementation files were not read. The following directories were excluded from discovery:

- `bin`
- `obj`
- `node_modules`
- `packages`
- `.git`
- `.vs`
- test/build output and generated directories such as `Debug`, `Release`, `TestResults`, `.angular`, and `Generated`

The workspace contains **103 project files** (`.csproj`, `.vbproj`, or equivalent) and **35 solution files** (`.sln`/`.slnx`) after those exclusions.

## Top-level folders

| Folder | Purpose indicated by its name and contents |
|---|---|
| `DrillingUtilities` | Standalone drilling utility project. |
| `GenericBHAModel` | Generic bottom-hole-assembly model and its tests. |
| `MxS-Cloud` | Main multi-product workspace containing Aramco Survey QC, MaxSurvey cloud/server code, Survey Combiner, Survey QC Global, deployment, database, installer, documentation, and third-party material. |
| `Sag Correction(MaxBHA)` | Standalone MaxBHA sag-correction application and test project. |
| `SagCorrection.Algorithm` | Sag-correction algorithm library, calculations, models, engine, MATLAB material, and vendor dependencies. |
| `Spery.MxS.SagCorrection.Server` | Empty/placeholder server folder at the workspace root. |
| `Spery.MxS.SagCorrection.Server 1` | Complete duplicate-numbered sag-correction server solution containing API, clients, models, services, validation, and web assets. |

## Folder tree

```text
C:\SAG
├── DrillingUtilities
│   └── DrillingUtilities
│       └── Properties
├── GenericBHAModel
│   └── GenericBHAModel
│       ├── DDE
│       ├── GenericBHAModelTests
│       │   ├── BhaFiles
│       │   ├── Misc
│       │   ├── Properties
│       │   └── ResultFiles
│       ├── Utils
│       └── WhirlModel
├── MxS-Cloud
│   ├── Aramco
│   │   ├── Code
│   │   │   ├── Core
│   │   │   ├── Launcher
│   │   │   ├── Server
│   │   │   ├── WebClient
│   │   │   ├── Witsml
│   │   │   └── WitsmlTester
│   │   ├── Documentation
│   │   └── Installer
│   ├── Charts
│   ├── CodeEx
│   │   ├── Agent
│   │   │   ├── Server
│   │   │   └── WebClient
│   │   ├── Client
│   │   │   └── WebClientV3
│   │   ├── deploy
│   │   ├── Server
│   │   │   ├── AllInOne
│   │   │   ├── Archives
│   │   │   ├── CoordSys
│   │   │   ├── Core
│   │   │   ├── DataProvider
│   │   │   ├── Deprecated
│   │   │   ├── Launcher
│   │   │   ├── LocalServer
│   │   │   ├── NuGet
│   │   │   ├── ObservatoryService
│   │   │   ├── Processor
│   │   │   ├── QueryInsite
│   │   │   ├── Reporting
│   │   │   └── WebApp
│   │   └── Utilities
│   │       ├── Check_SaveWell
│   │       ├── CompareWells
│   │       ├── FindMissingObjectsInWell
│   │       ├── FirewallException
│   │       ├── MxSTokenGenerator
│   │       ├── MxSTokenGeneratorWebClient
│   │       ├── TemplateManager
│   │       └── WellTransfer
│   ├── DataBase
│   │   └── Scripts
│   ├── Documentation
│   ├── Dotfuscated
│   ├── Installer
│   ├── PreEmptive-Config
│   ├── SurveyCombiner
│   │   ├── Code
│   │   │   ├── Core
│   │   │   ├── Launcher
│   │   │   ├── Server
│   │   │   └── WebClient
│   │   └── Installer
│   └── SurveyQCGlobal
│       ├── 3rdParty
│       ├── AdiTables
│       ├── Core
│       ├── DataProvider
│       └── Processor
├── Sag Correction(MaxBHA)
│   └── Sag Correction(MaxBHA)
│       ├── Properties
│       ├── Resources
│       ├── SagCorrectionTest
│       └── Services
├── SagCorrection.Algorithm
│   └── SagCorrection.Algorithm
│       ├── 3rdParty
│       ├── Calc
│       ├── Engine
│       ├── Matlab
│       └── Models
└── Spery.MxS.SagCorrection.Server 1
    └── Spery.MxS.SagCorrection.Server
        ├── Spery.MxS.SagCorrection.InsiteClient
        ├── Spery.MxS.SagCorrection.PayloadClient
        └── Spery.MxS.SagCorrection.Server
            ├── Controllers
            ├── Mapping
            ├── Middleware
            ├── Models
            ├── Properties
            ├── Services
            ├── Validation
            └── wwwroot
```

## Project inventory

The project names below are taken from project filenames and directory paths. Their purpose descriptions are structural classifications, not claims about implementation behavior; implementation analysis is intentionally deferred.

### Standalone and model projects

- `DrillingUtilities\DrillingUtilities\DrillingUtilities.csproj` — drilling utilities.
- `GenericBHAModel\GenericBHAModel\GenericBHAModel.csproj` — generic BHA model.
- `GenericBHAModel\GenericBHAModel\GenericBHAModelTests\GenericBHAModelTests.csproj` — tests for the generic BHA model.
- `Sag Correction(MaxBHA)\Sag Correction(MaxBHA)\Sag Correction(MaxBHA).csproj` — MaxBHA sag-correction application.
- `Sag Correction(MaxBHA)\Sag Correction(MaxBHA)\SagCorrectionTest\SagCorrectionTest.csproj` — sag-correction tests.
- `SagCorrection.Algorithm\SagCorrection.Algorithm\SagCorrection.Algorithm.csproj` — sag-correction algorithm library.

### Aramco Survey QC and WITSML

- `MxS-Cloud\Aramco\Code\Core\Halliburton.Core.Units\Halliburton.Core.Units.csproj`
- `MxS-Cloud\Aramco\Code\Core\Sperry.Survey.QC.Common\Sperry.Survey.QC.Common.csproj`
- `MxS-Cloud\Aramco\Code\Core\Sperry.Witsml.Service\Sperry.Witsml.Service.csproj`
- `MxS-Cloud\Aramco\Code\Launcher\Sperry.Survey.QC.Launcher\Sperry.Survey.QC.Launcher.csproj`
- `MxS-Cloud\Aramco\Code\Server\Sperry.Survey.QC.Repository\Sperry.Survey.QC.Repository.csproj`
- `MxS-Cloud\Aramco\Code\Server\Sperry.Survey.QC.Server\Sperry.Survey.QC.Server.csproj`
- `MxS-Cloud\Aramco\Code\Server\Sperry.Survey.QC.Services\Sperry.Survey.QC.Services.csproj`
- `MxS-Cloud\Aramco\Code\Witsml\Sperry.Survey.QC.WITSML.Common\Sperry.Survey.QC.WITSML.Common.csproj`
- `MxS-Cloud\Aramco\Code\Witsml\Sperry.Survey.QC.WITSML.DataProvider\Sperry.Survey.QC.WITSML.DataProvider.csproj`
- `MxS-Cloud\Aramco\Code\Witsml\Sperry.Survey.QC.WITSML.Server\Sperry.Survey.QC.WITSML.Server.csproj`
- `MxS-Cloud\Aramco\Code\Witsml\Sperry.Survey.QC.WITSML.Services\Sperry.Survey.QC.WITSML.Services.csproj`
- `MxS-Cloud\Aramco\Code\WitsmlTester\HalWpfControls\MaxSurvey.Agent.HalWpfControls.csproj`
- `MxS-Cloud\Aramco\Code\WitsmlTester\Sperry.Witsml.Tester\Sperry.Witsml.Tester.csproj`

### MaxSurvey Agent

- `MxS-Cloud\CodeEx\Agent\Server\MaxSurvey.Agent.AdiDataProvider\MaxSurvey.Agent.AdiDataProvider.csproj`
- `MxS-Cloud\CodeEx\Agent\Server\MaxSurvey.Agent.Common\MaxSurvey.Agent.Common.csproj`
- `MxS-Cloud\CodeEx\Agent\Server\MaxSurvey.Agent.Infrastructure\MaxSurvey.Agent.Infrastructure.csproj`
- `MxS-Cloud\CodeEx\Agent\Server\MaxSurvey.Agent.Services\MaxSurvey.Agent.Services.csproj`
- `MxS-Cloud\CodeEx\Agent\Server\Sperry.MxS.Agent.Launcher\Sperry.MxS.Agent.Launcher.csproj`
- `MxS-Cloud\CodeEx\Agent\Server\Sperry.MxS.Agent.Server\Sperry.MxS.Agent.Server.csproj`

### MaxSurvey server services

- `MxS-Cloud\CodeEx\Server\Archives\Sperry.MxS.Archive.Common\Sperry.MxS.Archive.Common.csproj`
- `MxS-Cloud\CodeEx\Server\Archives\Sperry.MxS.Archive.Server\Sperry.MxS.Archive.Server.csproj`
- `MxS-Cloud\CodeEx\Server\Archives\Sperry.MxS.Archive.Services\Sperry.MxS.Archive.Services.csproj`
- `MxS-Cloud\CodeEx\Server\CoordSys\Sperry.MxS.CoordSys.Common\Sperry.MxS.CoordSys.Common.csproj`
- `MxS-Cloud\CodeEx\Server\CoordSys\CoordSys\CoordSys.vbproj` — legacy/parallel CoordSys project container.
- `MxS-Cloud\CodeEx\Server\CoordSys\Sperry.MxS.CoordSys.Server\Sperry.MxS.CoordSys.Server.csproj`
- `MxS-Cloud\CodeEx\Server\CoordSys\Sperry.MxS.CoordSys.Service\Sperry.MxS.CoordSys.Service.csproj`
- `MxS-Cloud\CodeEx\Server\CoordSys\Sperry.MxS.CoordSys.ThirdPartyWrapper\Sperry.MxS.CoordSys.ThirdPartyWrapper.csproj`
- `MxS-Cloud\CodeEx\Server\Core\Sperry.MxS.Core.Common\Sperry.MxS.Core.Common.csproj`
- `MxS-Cloud\CodeEx\Server\Core\Sperry.MxS.Core.Infrastructure\Sperry.MxS.Core.Infrastructure.csproj`
- `MxS-Cloud\CodeEx\Server\Core\Sperry.MxS.Core.Repository\Sperry.MxS.Core.Repository.csproj`
- `MxS-Cloud\CodeEx\Server\Core\Tests\Sperry.MxS.Core.Common.MappingTest\Sperry.MxS.Core.Common.MappingTest.csproj`
- `MxS-Cloud\CodeEx\Server\DataProvider\Sperry.MxS.DataProvider.Common\Sperry.MxS.DataProvider.Common.csproj`
- `MxS-Cloud\CodeEx\Server\DataProvider\Sperry.MxS.DataProvider.Server\Sperry.MxS.DataProvider.Server.csproj`
- `MxS-Cloud\CodeEx\Server\DataProvider\Sperry.MxS.DataProvider.Services\Sperry.MxS.DataProvider.Services.csproj`
- `MxS-Cloud\CodeEx\Server\Deprecated\MaxSurvey.Core.Common\MaxSurvey.Core.Common.csproj`
- `MxS-Cloud\CodeEx\Server\Deprecated\MaxSurvey.Core.Infrastructure\MaxSurvey.Core.Infrastructure.csproj`
- `MxS-Cloud\CodeEx\Server\Launcher\Sperry.MxS.Launcher\Sperry.MxS.Launcher\Sperry.MxS.Launcher.csproj`
- `MxS-Cloud\CodeEx\Server\LocalServer\Sperry.MxS.LocalServer\Sperry.MxS.LocalServer.csproj`
- `MxS-Cloud\CodeEx\Server\ObservatoryService\Sperry.MxS.ObservatoryService.Common\Sperry.MxS.ObservatoryService.Common.csproj`
- `MxS-Cloud\CodeEx\Server\ObservatoryService\Sperry.MxS.ObservatoryService.Server\Sperry.MxS.ObservatoryService.Server.csproj`
- `MxS-Cloud\CodeEx\Server\ObservatoryService\Sperry.MxS.ObservatoryService.Services\Sperry.MxS.ObservatoryService.Services.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Algorithms\Cazandra\Cazandra.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Algorithms\Icarus\Icarus.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.ASA\Sperry.MxS.Processor.ASA.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.Common\Sperry.MxS.Processor.Common.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.Odisseus\Sperry.MxS.Processor.Odisseus.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.RulesEngine.SessionManager\Sperry.MxS.Processor.RulesEngine.SessionManager.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.RulesEngine\Sperry.MxS.Processor.RulesEngine.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.Server\Sperry.MxS.Processor.Server.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.Services\Sperry.MxS.Processor.Services.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Sperry.MxS.Processor.WorkBench\Sperry.MxS.Processor.WorkBench.csproj`
- `MxS-Cloud\CodeEx\Server\Processor\Tests\Sperry.MxS.Processor.ProcessingTest\Sperry.MxS.Processor.ProcessingTests.csproj`
- `MxS-Cloud\CodeEx\Server\QueryInsite\Sperry.MxS.QueryInsite.Server\Sperry.MxS.QueryInsite.Server.csproj`
- `MxS-Cloud\CodeEx\Server\Reporting\Sperry.MxS.Reporting.Common\Sperry.MxS.Reporting.Common.csproj`
- `MxS-Cloud\CodeEx\Server\Reporting\Sperry.MxS.Reporting.Control\Sperry.MxS.Reporting.Control.csproj`
- `MxS-Cloud\CodeEx\Server\Reporting\Sperry.MxS.Reporting.Infrastructure\Sperry.MxS.Reporting.Infrastructure.csproj`
- `MxS-Cloud\CodeEx\Server\Reporting\Sperry.Mxs.Reporting.Logging\Sperry.Mxs.Reporting.Logging.csproj`
- `MxS-Cloud\CodeEx\Server\Reporting\Sperry.MxS.Reporting.ReportDoc\Sperry.MxS.Reporting.ReportDoc.csproj`
- `MxS-Cloud\CodeEx\Server\Reporting\Sperry.MxS.Reporting.Server\Sperry.MxS.Reporting.Server.csproj`
- `MxS-Cloud\CodeEx\Server\Reporting\Sperry.MxS.Reporting.Services\Sperry.MxS.Reporting.Services.csproj`
- `MxS-Cloud\CodeEx\Server\WebApp\Sperry.MxS.WebApp.Common\Sperry.MxS.WebApp.Common.csproj`
- `MxS-Cloud\CodeEx\Server\WebApp\Sperry.MxS.WebApp.Server\Sperry.MxS.WebApp.Server.csproj`
- `MxS-Cloud\CodeEx\Server\WebApp\Sperry.MxS.WebApp.Services\Sperry.MxS.WebApp.Services.csproj`
- `MxS-Cloud\CodeEx\Server\NuGet\MaxSurvey.3MWDSampleCode\MaxSurvey.3MWDSampleCode.csproj`
- `MxS-Cloud\CodeEx\Server\NuGet\MaxSurvey.IFSSampleCode\MaxSurvey.IFSSampleCode.csproj`
- `MxS-Cloud\CodeEx\Server\NuGet\MaxSurvey.ThirdPartyIFS\MaxSurvey.ThirdPartyIFS.csproj`
- `MxS-Cloud\CodeEx\Server\NuGet\MaxSurvey.ThirdPartyMWD\MaxSurvey.ThirdPartyMWD.csproj`

### Utilities

- `MxS-Cloud\CodeEx\Utilities\Check_SaveWell\Check_SaveWell\Check_SaveWell.csproj`
- `MxS-Cloud\CodeEx\Utilities\CompareWells\CompareWells\CompareWells.csproj`
- `MxS-Cloud\CodeEx\Utilities\FindMissingObjectsInWell\FindMissingObjectsInWell\FindMissingObjectsInWell.csproj`
- `MxS-Cloud\CodeEx\Utilities\FirewallException\FirewallException.csproj`
- `MxS-Cloud\CodeEx\Utilities\MxSTokenGenerator\MxSTokenGenerator\MxSTokenGenerator.csproj`
- `MxS-Cloud\CodeEx\Utilities\TemplateManager\Sperry.TempMgr.App\Sperry.TempMgr.App.csproj`
- `MxS-Cloud\CodeEx\Utilities\WellTransfer\HalWpfControls\Sperry.RTS.DataWriter.HalWpfControls.csproj`
- `MxS-Cloud\CodeEx\Utilities\WellTransfer\Sperry.MxS.WellTransfer.App\Sperry.MxS.WellTransfer.App.csproj`
- `MxS-Cloud\CodeEx\Utilities\WellTransfer\Sperry.MxS.WellTransfer.Common\Sperry.MxS.WellTransfer.Common.csproj`

### Survey Combiner

- `MxS-Cloud\SurveyCombiner\Code\Core\Sperry.SurveyCombiner.Core.Common\Sperry.SurveyCombiner.Core.Common.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Launcher\Sperry.SurveyCombiner.Launcher\Sperry.SurveyCombiner.Launcher.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Server\Processor\Sperry.SurveyCombiner.ADI.Processor.Common\Sperry.SurveyCombiner.ADI.Processor.Common.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Server\Processor\Sperry.SurveyCombiner.ADI.Processor.DataReader\Sperry.SurveyCombiner.ADI.Processor.DataReader.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Server\Processor\Sperry.SurveyCombiner.ADI.Processor.Server\Sperry.SurveyCombiner.ADI.Processor.Server.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Server\Processor\Sperry.SurveyCombiner.ADI.Processor.Services\Sperry.SurveyCombiner.ADI.Processor.Services.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Server\WebApp\Sperry.SurveyCombiner.WebApp.Common\Sperry.SurveyCombiner.WebApp.Common.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Server\WebApp\Sperry.SurveyCombiner.WebApp.Server\Sperry.SurveyCombiner.WebApp.Server.csproj`
- `MxS-Cloud\SurveyCombiner\Code\Server\WebApp\Sperry.SurveyCombiner.WebApp.Services\Sperry.SurveyCombiner.WebApp.Services.csproj`

### Survey QC Global

- `MxS-Cloud\SurveyQCGlobal\Core\SDS.SurveyQC.Common\SDS.SurveyQC.Common.csproj`
- `MxS-Cloud\SurveyQCGlobal\DataProvider\SDS.SurveyQC.AdiServices\SDS.SurveyQC.AdiServices.csproj`
- `MxS-Cloud\SurveyQCGlobal\DataProvider\SDS.SurveyQC.DataProvider\SDS.SurveyQC.DataProvider.csproj`
- `MxS-Cloud\SurveyQCGlobal\Processor\SDS.SurveyQC.Processor.Common\SDS.SurveyQC.Processor.Common.csproj`
- `MxS-Cloud\SurveyQCGlobal\Processor\SDS.SurveyQC.Processor.Services\SDS.SurveyQC.Processor.Services.csproj`
- `MxS-Cloud\SurveyQCGlobal\Processor\SDS.SurveyQC.Processor\SDS.SurveyQC.Processor.csproj`

### Sag-correction server

- `Spery.MxS.SagCorrection.Server 1\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.InsiteClient\Spery.MxS.SagCorrection.InsiteClient.csproj`
- `Spery.MxS.SagCorrection.Server 1\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.PayloadClient\Spery.MxS.SagCorrection.PayloadClient.csproj`
- `Spery.MxS.SagCorrection.Server 1\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server.csproj`
- `Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.InsiteClient\Spery.MxS.SagCorrection.InsiteClient.csproj`
- `Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.PayloadClient\Spery.MxS.SagCorrection.PayloadClient.csproj`
- `Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server\Spery.MxS.SagCorrection.Server.csproj`

## Solution inventory

The workspace also contains solution containers for the project groups, including:

- `Sperry.Survey.QC.Launcher.sln`, `Sperry.Survey.QC.sln`, `Sperry.Survey.QC.WITSML.Server.sln`, `Sperry.Witsml.Tester.sln`
- `Sperry.MxS.Agent.Server.sln`, `AllInOne.sln`, `Sperry.MxS.Archive.Server.sln`, `CoordSys.sln`, `Sperry.MxS.CoordSys.Server.sln`, `Sperry.MxS.Core.Common.sln`
- `Sperry.MxS.DataProvider.Server.sln`, `Sperry.MxS.Launcher.sln`, `Sperry.MxS.LocalServer.sln`, `Sperry.MxS.ObservatoryService.Server.sln`
- `Sperry.MxS.Processor.Server.sln`, `Sperry.MxS.QueryInsite.Server.sln`, `Sperry.MxS.Reporting.Server.sln`, `Sperry.MxS.WebApp.Server.sln`
- `Check_SaveWell.sln`, `CompareWells.sln`, `FindMissingObjectsInWell.sln`, `FirewallException.sln`, `MxSTokenGenerator.sln`, `TempManagerSol.sln`, `Sperry.MxS.WellTransfer.App.sln`
- `Sperry.SurveyCombiner.Launcher.sln`, `Sperry.SurveyCombiner.ADI.Processor.sln`, `Sperry.SurveyCombiner.WebApp.sln`
- `SDS.SurveyQC.DataProvider.sln`, `SDS.SurveyQC.Processor.sln`
- `Spery.MxS.SagCorrection.Server.slnx` in both duplicate server trees

## Configuration and support areas found

Configuration filenames were inventoried but their contents were not read. They include `app.config`, `App.config`, `web.config`, `appsettings.json`, environment-specific `appsettings.*.json`, `Dockerfile`, and frontend `package.json` files. These are distributed mainly under the Aramco, Agent, MaxSurvey server-service, Survey Combiner, and sag-correction server trees.

Support folders include:

- `MxS-Cloud\DataBase\Scripts` — database script location.
- `MxS-Cloud\Installer` and product-specific `Installer` folders — packaging/deployment area.
- `MxS-Cloud\CodeEx\deploy` — environment deployment layouts (`dev`, `stage`, `prod`) for server and web components.
- `3rdParty`, `Vendor`, `NuGet`, and `Dotfuscated` folders — external, vendor, package, or protected/processed material; contents were not analyzed.
- `Documentation` folders — product documentation locations.

## Deferred analysis

This document does **not** yet claim project references, class/interface relationships, API routes, service calls, database schemas, DLL usage, runtime execution flow, or debugging steps. Those require the next staged pass over selected project files and source files.
