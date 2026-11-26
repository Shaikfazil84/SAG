# Sag Correction INSITE Client

Headless console that reads the **real** sag-correction inputs from **INSITE**, builds the server
request payload (the same inputs the old MaxBHA desktop app fed the engine), and POSTs it to the
Sag Correction API.

## Why a separate x86 process

The INSITE assemblies (`ClassAdi.Net`, `GenericBHAModel`, `Sperry.Geometry`) are **x86 / .NET
Framework 4.8.1**, while the Sag Correction **server is x64** (MATLAB requirement). They cannot run
in one process, so this client runs as **x86 / net481** and talks to the server over **HTTP**.

## What it reads from INSITE

| Request field(s)            | INSITE source |
|-----------------------------|---------------|
| `components[]` (BHA)         | `InsiteDrillStringReader.GetDrillStrings(well, run, "Drillstring")` → `UpdateModelFromDrillString` (the `Drillstring` record) |
| `holeSections[]`, `mudWeightPpg`, `surveyToBit` | saved MaxBHA parameters (`InputParameters.GetParameterList`, INSITE private data) |
| `stations[]`                | the INSITE `Survey` record |
| `toolType`, `rss`, `ddeMode`, Regulus actuator | CLI args + the drillstring tool type |

Unit conversions match the old app (OD/ID ft→in, mud lb/ft³→ppg, bend rad→deg, etc.).

## Build

```
dotnet build Spery.MxS.SagCorrection.InsiteClient.csproj -c Debug
```
Requires the INSITE assemblies under `S:\Bin` / `S:\Bin\SNBin` (reference-only; present at runtime
on an INSITE host).

## Run

```
# Build payload from INSITE and POST it to the server:
Spery.MxS.SagCorrection.InsiteClient.exe --server MYSERVER --well "25/8-C-1B" --run 600 \
    --tooltype MOTOR --paramdesc "My Params" --url https://sag-host:5001

# Just build the payload and print it (no POST):
Spery.MxS.SagCorrection.InsiteClient.exe --server MYSERVER --well W --run 600 --emit-only

# Build and also save the payload to a file:
Spery.MxS.SagCorrection.InsiteClient.exe --server MYSERVER --well W --run 600 --emit out\req.json
```

Run with no arguments for full usage.

## Current limitations (v1)

- **Internal tool offset** (survey toolface correction) is **not** applied — it requires
  `Sperry.FE.ToolConversion`, which is not present on this machine. Toolface is computed as
  `((360 + offset) % 360) + grav`. Add the assembly + re-enable `InternalOffsetToolsServiceHelper`
  to match the desktop exactly.
- **GP toolface/deflection** and **ACAL hole-size** per-station records are not read yet (motor path
  covered). Add them for Geo-Pilot/Regulus parity.
- Requires a live INSITE connection to run; it is build-verified but not runtime-tested here.
