# SAG Complete Architecture Flow

## Evidence legend

- **Solid arrow (`-->`)** — verified from a project reference, inspected startup/DI registration, source call, or explicit HTTP/data-provider flow in [PROJECT_DEPENDENCIES.md](C:/SAG/PROJECT_DEPENDENCIES.md) and [CODE_FLOW.md](C:/SAG/CODE_FLOW.md).
- **Dashed arrow (`-.->`)** — unverified or only partially traced. It represents a likely relationship based on solution/product grouping, a declared external boundary, or a supporting project whose complete runtime call path was not inspected.
- **Dashed node border** — project or external system whose full participation was not verified.

## Complete Mermaid architecture flowchart

```mermaid
flowchart TD
    %% -----------------------------
    %% User and desktop entry points
    %% -----------------------------
    User["Operator / Web Client"]
    QCLauncher["Sperry.Survey.QC.Launcher"]
    MxSLauncher["Sperry.MxS.Launcher"]
    WitsTester["Sperry.Witsml.Tester"]
    LegacySagUI["Sag Correction(MaxBHA) desktop UI"]
    Utilities["MxS utilities / sample applications"]

    User --> QCLauncher
    User --> MxSLauncher
    User --> LegacySagUI
    WitsTester -.-> WitsServer
    Utilities -.-> MxSWebApp

    %% -----------------------------
    %% Aramco Survey QC
    %% -----------------------------
    subgraph AramcoQC["Aramco Survey QC product"]
        QCLauncher -->|starts port 54501| QCServer
        QCLauncher -->|starts port 54502| WitsServer
        QCLauncher -.-> QCWebClient["Aramco WebClient"]

        QCServer["Sperry.Survey.QC.Server<br/>HTTP API / SignalR"]
        QCCommon["Sperry.Survey.QC.Common<br/>models / interfaces"]
        QCServices["Sperry.Survey.QC.Services<br/>SurveyQCProcessor / state manager"]
        QCRepository["Sperry.Survey.QC.Repository<br/>WellboreRepository / EF"]
        Units["Halliburton.Core.Units"]

        QCServer -->|DI / controllers| QCServices
        QCServer -->|DI / controllers| QCRepository
        QCServer -->|uses contracts| QCCommon
        QCServices -->|implements processing| QCCommon
        QCServices -->|uses units| Units
        QCServices -->|saves state| QCRepository
        QCRepository --> QCDB["SurveyQCDbContext / SQL database"]

        WitsServer["Sperry.Survey.QC.WITSML.Server<br/>HTTP API"]
        WitsServices["Sperry.Survey.QC.WITSML.Services<br/>JobManager / translator"]
        WitsProvider["Sperry.Survey.QC.WITSML.DataProvider"]
        WitsCommon["Sperry.Survey.QC.WITSML.Common<br/>ServerCommunicator"]
        WitsServiceCore["Sperry.Witsml.Service"]
        ExternalWitsml["External WITSML / SOAP service"]

        WitsServer -->|DI / controllers| WitsServices
        WitsServices --> WitsProvider
        WitsServices --> WitsCommon
        WitsProvider --> WitsCommon
        WitsProvider --> WitsServiceCore
        WitsServices -->|poll / translate| ExternalWitsml
        WitsServices -->|HTTP JSON process payload| QCServer
    end

    %% -----------------------------
    %% MaxSurvey cloud/server
    %% -----------------------------
    subgraph MaxSurvey["MxS-Cloud / MaxSurvey server"]
        MxSLauncher -->|starts services| MxSWebApp
        MxSLauncher -->|starts services| MxSProcessor
        MxSLauncher -->|starts services| MxSDataProvider
        MxSLauncher -->|starts services| CoordSysServer
        MxSLauncher -->|starts services| ObservatoryServer
        MxSLauncher -->|starts services| ReportingServer
        MxSLauncher -.-> QueryInsiteServer["Sperry.MxS.QueryInsite.Server"]

        MxSWebApp["Sperry.MxS.WebApp.Server<br/>client-facing API"]
        MxSWebServices["Sperry.MxS.WebApp.Services"]
        MxSWebCommon["Sperry.MxS.WebApp.Common"]
        MxSProcessor["Sperry.MxS.Processor.Server<br/>processing API"]
        MxSProcessorServices["Sperry.MxS.Processor.Services<br/>SurveyProcessorService"]
        MxSProcessorCommon["Sperry.MxS.Processor.Common"]
        Rules["RulesEngine / SessionManager / ASA / Odisseus / WorkBench"]
        Algorithms["Cazandra / Icarus algorithms"]
        MxSDataProvider["Sperry.MxS.DataProvider.Server<br/>data API"]
        MxSDataServices["Sperry.MxS.DataProvider.Services<br/>MxSWellService"]
        MxSCore["Sperry.MxS.Core.Common / Infrastructure"]
        MxSRepository["Sperry.MxS.Core.Repository<br/>MxSWellRepository"]
        MxSDB["MxS database / EF context"]

        CoordSysServer["Sperry.MxS.CoordSys.Server<br/>port 52325"]
        CoordSysService["Sperry.MxS.CoordSys.Service<br/>MxSMagneticModelService"]
        CoordSysCommon["Sperry.MxS.CoordSys.Common"]
        CoordSysThirdParty["CoordSys.ThirdPartyWrapper"]

        ObservatoryServer["Sperry.MxS.ObservatoryService.Server"]
        ObservatoryServices["Sperry.MxS.ObservatoryService.Services"]
        ObservatoryCommon["Sperry.MxS.ObservatoryService.Common"]
        ObservatoryRepo["Observatory repository"]

        ReportingServer["Sperry.MxS.Reporting.Server<br/>port 52320"]
        ReportingServices["Sperry.MxS.Reporting.Services<br/>MxSCustomerReportService"]
        ReportingCommon["Reporting.Common / Infrastructure"]
        ReportDoc["Reporting.ReportDoc / Control"]
        ReportData["DataProvider / compressed Well data"]

        MxSWebApp -->|DI| MxSWebServices
        MxSWebApp --> MxSWebCommon
        MxSWebServices -->|HTTP communicator| MxSProcessor
        MxSWebServices -->|HTTP communicator| MxSDataProvider
        MxSWebServices -->|HTTP communicator| CoordSysServer

        MxSProcessor -->|DI / controllers| MxSProcessorServices
        MxSProcessor --> MxSProcessorCommon
        MxSProcessorServices -->|runs processing| Rules
        MxSProcessorServices -->|uses algorithms| Algorithms
        MxSProcessorServices --> MxSCore
        MxSProcessorServices --> MxSRepository
        Rules --> MxSProcessorCommon

        MxSDataProvider -->|DI / controllers| MxSDataServices
        MxSDataServices -->|query| MxSRepository
        MxSDataServices --> MxSCore
        MxSRepository --> MxSCore
        MxSRepository --> MxSDB

        CoordSysServer -->|DI / MVC| CoordSysService
        CoordSysServer --> CoordSysCommon
        CoordSysService --> CoordSysThirdParty

        ObservatoryServer -->|DI / startup| ObservatoryServices
        ObservatoryServices --> ObservatoryCommon
        ObservatoryServices --> ObservatoryRepo
        ObservatoryRepo -.-> MxSDB

        ReportingServer -->|DI / controller| ReportingServices
        ReportingServer --> ReportingCommon
        ReportingServices -->|reads/decompresses| ReportData
        ReportingServices --> ReportDoc
        ReportData -->|HTTP / provider boundary| MxSDataProvider

        QueryInsiteServer -.-> MxSCore
    end

    %% -----------------------------
    %% Agent
    %% -----------------------------
    subgraph Agent["MaxSurvey Agent"]
        AgentServer["Sperry.MxS.Agent.Server<br/>port 52335"]
        AgentServices["MaxSurvey.Agent.Services<br/>SendService / ReceiveService"]
        AgentCommon["MaxSurvey.Agent.Common"]
        AgentInfrastructure["MaxSurvey.Agent.Infrastructure"]
        AgentAdi["MaxSurvey.Agent.AdiDataProvider<br/>AdiWellMonitor"]
        AgentLauncher["Sperry.MxS.Agent.Launcher"]
        LocalADI["Local ADI database"]

        AgentLauncher --> AgentServer
        AgentServer -->|DI / controllers| AgentServices
        AgentServer --> AgentCommon
        AgentServices --> AgentInfrastructure
        AgentServices --> AgentAdi
        AgentAdi -->|QueryRunList / local reads| LocalADI
        AgentServices -->|send / receive HTTP| MxSWebApp
    end

    %% -----------------------------
    %% Survey Combiner
    %% -----------------------------
    subgraph Combiner["Survey Combiner"]
        CombinerWeb["SurveyCombiner.WebApp.Server<br/>Web API"]
        CombinerWebServices["SurveyCombiner.WebApp.Services"]
        CombinerWebCommon["SurveyCombiner.WebApp.Common"]
        CombinerProcessor["ADI.Processor.Server<br/>processor API"]
        CombinerJob["ADI.Processor.Services<br/>JobManagerService"]
        CombinerReader["ADI.Processor.DataReader<br/>AdiDataProvider"]
        CombinerCommon["ADI.Processor.Common"]
        CombinerCore["SurveyCombiner.Core.Common"]
        CombinerADI["ADI database"]

        User --> CombinerWeb
        CombinerWeb -->|DI| CombinerWebServices
        CombinerWeb --> CombinerWebCommon
        CombinerWebServices -->|ServerCommunicator / HTTP| CombinerProcessor
        CombinerProcessor -->|DI / controllers| CombinerJob
        CombinerProcessor --> CombinerCommon
        CombinerJob --> CombinerReader
        CombinerJob --> CombinerCore
        CombinerReader --> CombinerCommon
        CombinerReader --> CombinerCore
        CombinerReader -->|read and convert surveys| CombinerADI
    end

    %% -----------------------------
    %% SurveyQCGlobal
    %% -----------------------------
    subgraph GlobalQC["SurveyQCGlobal"]
        GlobalDataProvider["SDS.SurveyQC.DataProvider<br/>monitoring API"]
        GlobalDataServices["JobManager / IDataProvider"]
        GlobalAdi["SDS.SurveyQC.AdiServices<br/>AdiDataProvider"]
        GlobalProcessor["SDS.SurveyQC.Processor<br/>QC API"]
        GlobalQCService["QCProcessorService"]
        Orchestrator["AgentOrchestrator"]
        RuleAgents["Dogleg / BuildRate / WalkRate / GravityField agents"]
        GlobalCommon["SDS.SurveyQC.Common"]
        GlobalProcessorCommon["SDS.SurveyQC.Processor.Common"]

        GlobalDataProvider -->|DI / controller| GlobalDataServices
        GlobalDataServices --> GlobalAdi
        GlobalDataServices -->|HTTP JSON| GlobalProcessor
        GlobalAdi --> GlobalCommon
        GlobalAdi -.-> GlobalADI["ADI database"]
        GlobalProcessor -->|DI / controller| GlobalQCService
        GlobalProcessor --> GlobalProcessorCommon
        GlobalProcessor --> GlobalCommon
        GlobalQCService --> Orchestrator
        Orchestrator --> RuleAgents
        RuleAgents --> GlobalProcessorCommon
        RuleAgents --> GlobalCommon
    end

    %% -----------------------------
    %% Sag correction
    %% -----------------------------
    subgraph Sag["Sag correction products"]
        SagAPI["Spery.MxS.SagCorrection.Server<br/>and duplicate Server 1"]
        SagController["SagCorrectionController"]
        SagRunner["ISagCorrectionRunner / SagCorrectionRunner"]
        SagAlgorithm["SagCorrection.Algorithm<br/>SagCorrectionService"]
        SagCalculator["SagCorrectionCalculator"]
        ComplexModel["GenericBHAModel-style ComplexModel / IModel"]
        Dde["IDdeForceSolver / MatlabDdeForceSolver"]
        Matlab["MATLAB / DDE native solver"]
        GenericBHA["GenericBHAModel project / external DLL"]

        SagAPI -->|MVC / DI| SagController
        SagController --> SagRunner
        SagRunner --> SagAlgorithm
        SagAlgorithm --> SagCalculator
        SagCalculator --> ComplexModel
        ComplexModel -.-> GenericBHA
        ComplexModel --> Dde
        Dde --> Matlab
        LegacySagUI -->|legacy calculation| GenericBHA
        LegacySagUI -.-> SagAlgorithm
    end

    %% -----------------------------
    %% Standalone projects and support
    %% -----------------------------
    DrillingUtilities["DrillingUtilities"]
    GenericBHATests["GenericBHAModelTests"]
    SagTests["SagCorrectionTest"]
    CombinerTests["SurveyCombiner tests / samples"]
    GlobalTests["SurveyQCGlobal tests / documentation"]
    DBscripts["MxS-Cloud\\DataBase\\Scripts"]
    Deploy["MxS-Cloud\\CodeEx\\deploy"]
    Installers["Installer folders"]
    ThirdParty["3rdParty / Vendor / NuGet / Dotfuscated"]
    Docs["Documentation folders"]

    GenericBHATests -.-> GenericBHA
    SagTests -.-> LegacySagUI
    SagTests -.-> SagAlgorithm
    DrillingUtilities -.-> AgentAdi
    CombinerTests -.-> CombinerWeb
    GlobalTests -.-> GlobalProcessor
    DBscripts -.-> QCDB
    DBscripts -.-> MxSDB
    Deploy -.-> MaxSurvey
    Installers -.-> MaxSurvey
    Installers -.-> AramcoQC
    ThirdParty -.-> CoordSysThirdParty
    ThirdParty -.-> GenericBHA
    Docs -.-> MaxSurvey
    Docs -.-> AramcoQC

    %% -----------------------------
    %% Styles
    %% -----------------------------
    classDef verified fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20;
    classDef uncertain fill:#fff8e1,stroke:#f9a825,color:#6d4c00,stroke-dasharray: 5 5;
    classDef external fill:#e3f2fd,stroke:#1565c0,color:#0d47a1;

    class QCServer,QCServices,QCRepository,QCCommon,QCDB,WitsServer,WitsServices,WitsProvider,WitsCommon,WitsServiceCore,ExternalWitsml verified;
    class MxSWebApp,MxSWebServices,MxSProcessor,MxSProcessorServices,MxSDataProvider,MxSDataServices,MxSRepository,MxSCore,MxSDB,CoordSysServer,CoordSysService,ObservatoryServer,ObservatoryServices,ReportingServer,ReportingServices,AgentServer,AgentServices,AgentAdi verified;
    class CombinerWeb,CombinerWebServices,CombinerProcessor,CombinerJob,CombinerReader,CombinerCommon,CombinerCore,CombinerADI,GlobalDataProvider,GlobalDataServices,GlobalAdi,GlobalProcessor,GlobalQCService,Orchestrator,RuleAgents,SagAPI,SagController,SagRunner,SagAlgorithm,SagCalculator,ComplexModel,Dde verified;
    class QueryInsiteServer,ObservatoryRepo,ReportData,GlobalADI,GenericBHA,Matlab,DrillingUtilities,CombinerTests,GlobalTests,ThirdParty,Docs uncertain;
    class User,QCLauncher,MxSLauncher,LegacySagUI,WitsTester,AgentLauncher,LocalADI,Units,Rules,Algorithms,CoordSysCommon,CoordSysThirdParty,ObservatoryCommon,ReportingCommon,ReportDoc,AgentCommon,AgentInfrastructure,MxSWebCommon,MxSProcessorCommon,GlobalCommon,GlobalProcessorCommon,GenericBHATests,SagTests,DBscripts,Deploy,Installers external;
```

## Explicitly unverified connections

The following dashed connections are intentionally not presented as proven runtime call paths:

1. `QueryInsiteServer -.-> MxSCore` — product grouping suggests shared MaxSurvey infrastructure, but the complete runtime path was not traced.
2. `ObservatoryRepo -.-> MxSDB` — repository-backed persistence is verified, but the exact database/context connection was not established in the inspected flow.
3. `ComplexModel -.-> GenericBHAModel` — the algorithm uses compatible generic model concepts, but the exact assembly/project boundary varies between copies and external DLL references.
4. `LegacySagUI -.-> SagAlgorithm` — the legacy desktop flow is verified separately; direct use of the newer algorithm project was not established.
5. `GlobalAdi -.-> GlobalADI` — ADI connection creation is verified, but the complete database extraction implementation is partial/placeholder in the inspected code.
6. `DrillingUtilities`, utilities, tests, samples, deployment, installers, documentation, and third-party folders are shown as support relationships, not normal request-time communication.

The authoritative direct project-reference list remains in [PROJECT_DEPENDENCIES.md](C:/SAG/PROJECT_DEPENDENCIES.md), while detailed execution traces remain in [CODE_FLOW.md](C:/SAG/CODE_FLOW.md).
