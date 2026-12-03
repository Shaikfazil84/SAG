# escape=`
# =====================================================================================
#  Sag Correction API (Spery.MxS.SagCorrection.Server) - Windows container
#
#  Why Windows: the service targets .NET Framework 4.8 (ASP.NET Core 2.1 self-hosted
#  Kestrel exe), runs x64-only, and the Regulus path loads MATLAB-compiled assemblies
#  (DDEModelv3.dll / MWArray.dll) that need MATLAB Runtime R2023b (v23.2).
#
#  Build (Docker Desktop -> "Switch to Windows containers"), from MxS-Cloud\CodeEx:
#    docker build -m 4GB -t mxs/sagcorrection-server:1.0.0 `
#      --build-arg BUILD_VERSION=1.0.0 `
#      --build-arg VCS_REF=<git-sha> --build-arg BUILD_DATE=<utc-iso8601> `
#      -f Server\SagCorrection\Dockerfile Server\SagCorrection
#
#  Run:
#    docker run -d --name sagcorrection -p 5000:8080 -m 4g --restart unless-stopped `
#      mxs/sagcorrection-server:1.0.0
#
#  Build arguments
#   * SDK_IMAGE / RUNTIME_IMAGE: base images pinned by digest for reproducible builds.
#     Microsoft republishes these tags monthly with Windows patches; bump the digests on
#     purpose (e.g. Renovate/Dependabot PR). The Windows version (ltsc2022 = Server 2022)
#     must match the host kernel for process isolation; Windows 10/11 hosts use Hyper-V
#     isolation, where any version works. For another version, override both arguments.
#   * MCR_URL / MCR_SHA256: MATLAB Runtime installer and its expected SHA-256. The build
#     fails on mismatch. Point MCR_URL at an internal mirror for air-gapped CI (same file,
#     same hash). ALLOW_UNVERIFIED_MCR=true skips the check (local experiments only).
#   * NUGET_SOURCE: optional NuGet feed (e.g. Artifactory) used instead of nuget.org.
#   * -m 4GB: Hyper-V isolated containers default to ~1 GB RAM, which is not enough for the
#     MATLAB Runtime installer or for MATLAB engine initialisation.
#
#  Changing anything in the MATLAB install step re-runs the 4.6 GB download + install.
# =====================================================================================

ARG SDK_IMAGE=mcr.microsoft.com/dotnet/framework/sdk:4.8.1-windowsservercore-ltsc2022@sha256:043e81d37b91e1b185d2ef48b224d44748299574246b3a8f229470517f4431c6
ARG RUNTIME_IMAGE=mcr.microsoft.com/dotnet/framework/runtime:4.8.1-windowsservercore-ltsc2022@sha256:f28c2c664a8e59eaed53043e6f4634c6aa29956895c6966d9c0610eaa1869d70

# -------------------------------------------------------------------------------------
# Stage 1: build / publish
# -------------------------------------------------------------------------------------
FROM ${SDK_IMAGE} AS build

SHELL ["powershell", "-NoLogo", "-NoProfile", "-Command", "$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue';"]

WORKDIR C:/src

# Restore first (project files only) so the NuGet layer is cached across source-only changes.
ARG NUGET_SOURCE=
COPY Spery.MxS.SagCorrection.Server.csproj ./
COPY SagCorrection.Algorithm/SagCorrection.Algorithm.csproj SagCorrection.Algorithm/
RUN $restoreArgs = @('restore', 'Spery.MxS.SagCorrection.Server.csproj'); `
    if ($env:NUGET_SOURCE) { $restoreArgs += @('--source', $env:NUGET_SOURCE) } ; `
    dotnet @restoreArgs; `
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed ($LASTEXITCODE)" }

# Sources + vendored MATLAB assemblies (SagCorrection.Algorithm/3rdParty).
COPY . .

# Declared after restore on purpose: a changing build number must not invalidate the
# restore layer cache.
ARG BUILD_VERSION=1.0.0

RUN dotnet publish Spery.MxS.SagCorrection.Server.csproj `
        -c Release `
        -o C:/app/publish `
        --no-restore `
        "-p:Version=$env:BUILD_VERSION" ; `
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed ($LASTEXITCODE)" } ; `
    foreach ($f in 'Spery.MxS.SagCorrection.Server.exe', 'Spery.MxS.SagCorrection.Server.exe.config', 'SagCorrection.Algorithm.dll', 'DDEModelv3.dll', 'MWArray.dll') { `
        if (-not (Test-Path (Join-Path 'C:/app/publish' $f))) { throw "Publish output is missing $f" } `
    } ; `
    Remove-Item 'C:/app/publish/appsettings.Development.json' -Force -ErrorAction SilentlyContinue

# -------------------------------------------------------------------------------------
# Stage 2: runtime (.NET Framework 4.8.1 + MATLAB Runtime R2023b)
# -------------------------------------------------------------------------------------
FROM ${RUNTIME_IMAGE} AS final

SHELL ["powershell", "-NoLogo", "-NoProfile", "-Command", "$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue';"]

# MATLAB Runtime R2023b (v23.2). Any R2023b update is ABI-compatible with DDEModelv3.dll.
ARG MCR_URL=https://ssd.mathworks.com/supportfiles/downloads/R2023b/Release/11/deployment_files/installer/complete/win64/MATLAB_Runtime_R2023b_Update_11_win64.zip
# SHA-256 of the installer above (build fails on mismatch). Update together with MCR_URL.
ARG MCR_SHA256=A4CDF598AD300BE7AE80D40895A723B6A0EB8893AAEC4DDFAC20F0CF56B20302
ARG ALLOW_UNVERIFIED_MCR=false

ENV MATLAB_RUNTIME_DIR="C:\Program Files\MATLAB\MATLAB Runtime\R2023b"

# Download -> verify -> silent install -> validate -> clean up, all in ONE layer so the
# ~4.6 GB installer never ends up in the image.
RUN $zip = 'C:\mcr.zip'; $setupDir = 'C:\mcr_setup'; $log = 'C:\mcr_install.log'; `
    Write-Host "Downloading MATLAB Runtime: $env:MCR_URL"; `
    curl.exe -fSL --proto =https --proto-redir =https --connect-timeout 30 --retry 5 --retry-delay 15 -o $zip $env:MCR_URL; `
    if ($LASTEXITCODE -ne 0) { throw "MATLAB Runtime download failed (curl exit $LASTEXITCODE)" } ; `
    $hash = (Get-FileHash -Path $zip -Algorithm SHA256).Hash; `
    Write-Host "MATLAB Runtime installer SHA256: $hash"; `
    if ($env:MCR_SHA256) { `
        if ($hash -ne $env:MCR_SHA256.Trim().ToUpperInvariant()) { throw "MATLAB Runtime SHA256 mismatch: expected $env:MCR_SHA256, got $hash" } `
    } elseif ($env:ALLOW_UNVERIFIED_MCR -ne 'true') { `
        throw "MCR_SHA256 is not set. Pass --build-arg MCR_SHA256=$hash (or ALLOW_UNVERIFIED_MCR=true for local experiments)." `
    } ; `
    New-Item -ItemType Directory -Path $setupDir | Out-Null; `
    tar.exe -xf $zip -C $setupDir; `
    if ($LASTEXITCODE -ne 0) { throw "MATLAB Runtime extract failed (tar exit $LASTEXITCODE)" } ; `
    Remove-Item $zip -Force; `
    Write-Host 'Installing MATLAB Runtime (silent)...'; `
    Start-Process -FilePath (Join-Path $setupDir 'setup.exe') `
        -ArgumentList '-agreeToLicense', 'yes', '-mode', 'silent', '-outputFile', $log `
        -Wait -NoNewWindow; `
    $rt = Join-Path $env:MATLAB_RUNTIME_DIR 'runtime\win64'; `
    if (-not (Test-Path (Join-Path $rt 'mclmcrrt23_2.dll'))) { `
        if (Test-Path $log) { Get-Content $log -Tail 200 } ; `
        Get-ChildItem $env:TEMP -Filter 'mathworks_*.log' -ErrorAction SilentlyContinue | ForEach-Object { Get-Content $_.FullName -Tail 200 } ; `
        throw "MATLAB Runtime install failed: mclmcrrt23_2.dll not found under $rt" `
    } ; `
    $machinePath = [Environment]::GetEnvironmentVariable('Path', 'Machine'); `
    if (($machinePath -split ';') -notcontains $rt) { `
        [Environment]::SetEnvironmentVariable('Path', ($machinePath.TrimEnd(';') + ';' + $rt), 'Machine') `
    } ; `
    Remove-Item $setupDir -Recurse -Force; `
    Remove-Item $log -Force -ErrorAction SilentlyContinue; `
    Remove-Item (Join-Path $env:TEMP '*') -Recurse -Force -ErrorAction SilentlyContinue; `
    Write-Host "MATLAB Runtime installed at $env:MATLAB_RUNTIME_DIR"

# Dedicated, writable MATLAB CTF extraction cache. Setting MCR_CACHE_ROOT also enables the
# self-heal path in DDECalcService.InitializeModel -> McrCacheHelper.TryClear().
# Grant BUILTIN\Users (S-1-5-32-545, includes ContainerUser) Modify rights.
RUN New-Item -ItemType Directory -Path 'C:\mcrcache' -Force | Out-Null; `
    icacls.exe 'C:\mcrcache' /grant '*S-1-5-32-545:(OI)(CI)M' | Out-Null; `
    if ($LASTEXITCODE -ne 0) { throw 'icacls failed on C:\mcrcache' }

ENV ASPNETCORE_ENVIRONMENT=Production `
    ASPNETCORE_URLS=http://+:8080 `
    MCR_CACHE_ROOT=C:\mcrcache

WORKDIR C:/app
COPY --from=build C:/app/publish/ ./

ARG BUILD_VERSION=1.0.0
ARG VCS_REF=unknown
ARG BUILD_DATE=unknown
LABEL org.opencontainers.image.title="Sag Correction API" `
      org.opencontainers.image.description="MaxBHA sag correction service (.NET Framework 4.8 + MATLAB Runtime R2023b)" `
      org.opencontainers.image.version="${BUILD_VERSION}" `
      org.opencontainers.image.revision="${VCS_REF}" `
      org.opencontainers.image.created="${BUILD_DATE}"

# Least privilege: run as the built-in non-admin account. Kestrel binds sockets directly
# (no http.sys URL ACL needed).
USER ContainerUser

EXPOSE 8080

# Docker/compose liveness probe - /api/health does not touch the MATLAB engine.
# Kubernetes ignores HEALTHCHECK: define liveness/readiness probes in the manifest.
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 `
    CMD ["curl.exe", "-fsS", "--max-time", "8", "http://localhost:8080/api/health"]

ENTRYPOINT ["C:\\app\\Spery.MxS.SagCorrection.Server.exe"]
