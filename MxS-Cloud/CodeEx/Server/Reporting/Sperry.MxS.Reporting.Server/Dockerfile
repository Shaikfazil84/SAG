# Use the .NET SDK image as build environment
# ltsc2022 so this builds on MS-hosted windows-latest agents and runs on the AKS win22 node pool.
FROM mcr.microsoft.com/dotnet/framework/sdk:4.8-windowsservercore-ltsc2022 AS build-env
 
# Set working directory
WORKDIR /app
 
# Copy source code
COPY . .
ARG BUILDNUM
# Restore NuGet packages
RUN nuget.exe restore .\Sperry.MxS.Reporting.Server.sln -Verbosity normal

# Run via SHELL rather than `powershell -Command`: the default cmd shell consumes the pipe
# below itself, so Set-Content never reaches PowerShell.
SHELL ["powershell", "-NoProfile", "-Command", "$ErrorActionPreference='Stop';"]
RUN Get-ChildItem -Path . -Filter AssemblyInfo.cs -Recurse | ForEach-Object { (Get-Content $_.FullName) -replace '1.0.0.0', $env:BUILDNUM | Set-Content $_.FullName }
SHELL ["cmd", "/S", "/C"]

# RUN powershell.exe -NoProfile -Command "{ (Get-Content '.\Sperry.MxS.Reporting.Common\Properties\AssemblyInfo.cs') -replace '1.0.0.0', "$env:BUILDNUM" | Set-Content '.\Sperry.MxS.Reporting.Common\Properties\AssemblyInfo.cs' }"
# RUN type .\Sperry.MxS.Reporting.Common\Properties\AssemblyInfo.cs
# RUN type .\Sperry.Mxs.Reporting.Logging\Properties\AssemblyInfo.cs
# RUN type .\Sperry.MxS.Reporting.ReportDoc\Properties\AssemblyInfo.cs
# RUN type .\Sperry.MxS.Reporting.Services\Properties\AssemblyInfo.cs
# RUN type .\Sperry.MxS.Reporting.Infrastructure\Properties\AssemblyInfo.cs
# RUN type .\Sperry.MxS.Reporting.Control\Properties\AssemblyInfo.cs



# # Build the application
RUN MSBuild.exe .\Sperry.MxS.Reporting.Server\Sperry.MxS.Reporting.Server.csproj /t:build /p:Configuration=Release /p:OutputPath=/app/out
# Create output directory if it doesn't exist
#RUN mkdir -p /app/out
 
# Set the working directory for the runtime stage
 
WORKDIR /app/out
 
# Use the runtime image for final stage
FROM mcr.microsoft.com/dotnet/framework/runtime:4.8-windowsservercore-ltsc2022 AS runtime
 
# Copy font file
COPY ./Sperry.MxS.Reporting.Server/segoeuib.ttf C:/Windows/Fonts
 
# Register font
RUN powershell.exe -NoProfile -Command Set-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts' -name 'segoeuib' -value 'segoeuib.ttf' -type STRING
 
# Display registered fonts (optional)
RUN powershell.exe -NoProfile -Command Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts'
 
# Copy built application from build-env stage
WORKDIR /app
COPY --from=build-env /app/out .
 
# Set the entry point for the application
ENTRYPOINT ["Sperry.MxS.Reporting.Server.exe"]
 