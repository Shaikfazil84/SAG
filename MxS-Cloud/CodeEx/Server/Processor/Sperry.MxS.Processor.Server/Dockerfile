#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ARG BUILDNUM
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["Server/Processor/Sperry.MxS.Processor.Server/Sperry.MxS.Processor.Server.csproj", "Server/Processor/Sperry.MxS.Processor.Server/"]
COPY ["Server/Processor/Sperry.MxS.Processor.Common/Sperry.MxS.Processor.Common.csproj", "Server/Processor/Sperry.MxS.Processor.Common/"]
COPY ["Server/Processor/Sperry.MxS.Processor.ASA/Sperry.MxS.Processor.ASA.csproj", "Server/Processor/Sperry.MxS.Processor.ASA/"]
COPY ["Server/Processor/Sperry.MxS.Processor.Odisseus/Sperry.MxS.Processor.Odisseus.csproj", "Server/Processor/Sperry.MxS.Odisseus.Common/"]
COPY ["Server/Processor/Sperry.MxS.Processor.Services/Sperry.MxS.Processor.Services.csproj", "Server/Processor/Sperry.MxS.Processor.Services/"]
COPY ["Server/Processor/Sperry.MxS.Processor.WorkBench/Sperry.MxS.Processor.WorkBench.csproj", "Server/Processor/Sperry.MxS.Odisseus.WorkBench/"]
COPY ["Server/Processor/Sperry.MxS.Processor.RulesEngine/Sperry.MxS.Processor.RulesEngine.csproj", "Server/Processor/Sperry.MxS.Processor.RulesEngine/"]
COPY ["Server/Processor/Sperry.MxS.Processor.RulesEngine.SessionManager/Sperry.MxS.Processor.RulesEngine.SessionManager.csproj", "Server/Processor/Sperry.MxS.Processor.RulesEngine.SessionManager/"]
COPY ["Server/Deprecated/MaxSurvey.Core.Common/MaxSurvey.Core.Common.csproj", "Server/Deprecated/MaxSurvey.Core.Common/"]
COPY ["Server/Deprecated/MaxSurvey.Core.Infrastructure/MaxSurvey.Core.Infrastructure.csproj", "Server/Deprecated/MaxSurvey.Core.Infrastructure/"]
COPY ["Server/Core/Sperry.MxS.Core.Common/Sperry.MxS.Core.Common.csproj", "Server/Core/Sperry.MxS.Core.Common/"]
COPY ["Server/Core/Sperry.MxS.Core.Infrastructure/Sperry.MxS.Core.Infrastructure.csproj", "Server/Core/Sperry.MxS.Core.Infrastructure/"]
COPY ["Server/Core/Sperry.MxS.Core.Repository/Sperry.MxS.Core.Repository.csproj", "Server/Core/Sperry.MxS.Core.Repository/"]
RUN dotnet restore "Server/Processor/Sperry.MxS.Processor.Server/Sperry.MxS.Processor.Server.csproj"
COPY . .
WORKDIR "/src/Server/Processor/Sperry.MxS.Processor.Server"
RUN dotnet build "Sperry.MxS.Processor.Server.csproj" -c Release -o /app/build

ARG BUILDNUM
ENV BUILDNUMenv=${BUILDNUM}
FROM build AS publish
RUN dotnet publish "Sperry.MxS.Processor.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:Version=${BUILDNUMenv}

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Sperry.MxS.Processor.Server.dll"]