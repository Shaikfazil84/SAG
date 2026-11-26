FROM mcr.microsoft.com/dotnet/framework/sdk:4.8-windowsservercore-ltsc2019 AS build

# Set the working directory
WORKDIR /app

# Copy all files to the container
COPY . .

# Restore NuGet packages
RUN nuget.exe restore .\Sperry.Survey.QC.Witsml.Server.sln -Verbosity normal

# Update assembly version in AssemblyInfo.cs
#RUN powershell.exe -NoProfile -Command \
    #{$newVersion = $env:BUILDNUM; \
    #Write-Output "New Version: $newVersion"; \
    #$assemblyInfoFiles = Get-ChildItem -Path . -Filter "AssemblyInfo.cs" -Recurse; \
    #foreach ($file in $assemblyInfoFiles) { \
        #$content = Get-Content $file.FullName; \
        #$content -replace '1.0.0.0', $newVersion | Set-Content $file.FullName; \
    #}}

# Copy specific project files
COPY ["Sperry.Survey.QC.Witsml.Server/Sperry.Survey.QC.Witsml.Server.csproj", "Sperry.Survey.QC.Witsml.Server/"]
COPY ["Sperry.Survey.QC.Witsml.Common/Sperry.Survey.QC.Witsml.Common.csproj", "Sperry.Survey.QC.Witsml.Common/"]
COPY ["Sperry.Survey.QC.Witsml.DataProvider/Sperry.Survey.QC.Witsml.DataProvider.csproj", "Sperry.Survey.QC.Witsml.DataProvider/"]
COPY ["Sperry.Witsml.Services/Sperry.Witsml.Services.csproj", "Sperry.Witsml.Services/"]

# Build the project
WORKDIR /app/Sperry.Survey.QC.Witsml.Server
RUN MSBuild.exe .\Sperry.Survey.QC.Witsml.Server.csproj /t:build /p:Configuration=Release /p:OutputPath=/app/build /p:Platform=x86

# Publish the project
FROM build AS publish
RUN MSBuild.exe .\Sperry.Survey.QC.Witsml.Server.csproj /t:publish /p:Configuration=Release /p:OutputPath=/app/publish /p:Platform=x86

# Final runtime image
FROM mcr.microsoft.com/dotnet/framework/runtime:4.8-windowsservercore-ltsc2019 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["Sperry.Survey.QC.Witsml.Server"]
