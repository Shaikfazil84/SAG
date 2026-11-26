# escape=`
# check=skip=UndefinedVar
# Use Hyper-V isolation if the Windows host build does not match LTSC 2022.
FROM mcr.microsoft.com/dotnet/framework/runtime:4.8-windowsservercore-ltsc2022

SHELL ["powershell", "-NoLogo", "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-Command"]

WORKDIR C:/app

# The Server 1 project explicitly references SagCorrection.Algorithm.
COPY ["Spery.MxS.SagCorrection.Server 1/Spery.MxS.SagCorrection.Server/Spery.MxS.SagCorrection.Server/bin/Debug/net48/", "C:/app/"]

# Supply the extracted MATLAB Runtime R2023b Windows x64 installer in this folder.
COPY ["matlab-runtime/", "C:/matlab-runtime/"]
RUN $ErrorActionPreference = 'Stop'; `
    $runtimeRoot = 'C:\Program Files\MATLAB\MATLAB Runtime\v915'; `
    $installer = @('C:\matlab-runtime\setup.exe', 'C:\matlab-runtime\bin\setup.exe', 'C:\matlab-runtime\bin\win64\setup.exe') | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1; `
    if (-not $installer) { throw 'MATLAB Runtime R2023b setup.exe is missing from matlab-runtime.' }; `
    $arguments = '-agreeToLicense yes -mode silent -destinationFolder "' + $runtimeRoot + '" -outputFile C:\mcr-install.log'; `
    $process = Start-Process -FilePath $installer -ArgumentList $arguments -WorkingDirectory C:\matlab-runtime -Wait -PassThru; `
    if ($process.ExitCode -ne 0) { Get-Content -LiteralPath C:\mcr-install.log -ErrorAction SilentlyContinue; exit $process.ExitCode }; `
    if (-not (Test-Path -LiteralPath (Join-Path $runtimeRoot 'runtime\win64'))) { throw 'MATLAB Runtime R2023b x64 installation was not found at the expected v915 path.' }; `
    Remove-Item -LiteralPath C:\matlab-runtime -Recurse -Force; `
    Remove-Item -LiteralPath C:\mcr-install.log -Force -ErrorAction SilentlyContinue

ENV MCRROOT="C:/Program Files/MATLAB/MATLAB Runtime/v915"
ENV PATH="${MCRROOT}/runtime/win64;${MCRROOT}/bin/win64;${MCRROOT}/sys/os/win64;${MCRROOT}/sys/java/jre/win64/jre/bin/server;${MCRROOT}/extern/bin/win64;${PATH}"
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 5000

HEALTHCHECK --interval=30s --timeout=5s --start-period=30s --retries=3 `
    CMD powershell -NoProfile -NonInteractive -Command "try { `$r = Invoke-WebRequest -UseBasicParsing -Uri 'http://localhost:5000/api/health'; if (`$r.StatusCode -eq 200) { exit 0 } }; exit 1"

ENTRYPOINT ["C:\\app\\Spery.MxS.SagCorrection.Server.exe"]
