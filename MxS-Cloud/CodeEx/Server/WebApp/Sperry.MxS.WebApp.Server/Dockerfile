#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ARG BUILDNUM

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

COPY ["Server/WebApp/Sperry.MxS.WebApp.Server/Sperry.MxS.WebApp.Server.csproj", "Server/WebApp/Sperry.MxS.WebApp.Server/"]
COPY ["Server/WebApp/Sperry.MxS.WebApp.Common/Sperry.MxS.WebApp.Common.csproj", "Server/WebApp/Sperry.MxS.WebApp.Common/"]
COPY ["Server/WebApp/Sperry.MxS.WebApp.Services/Sperry.MxS.WebApp.Services.csproj", "Server/WebApp/Sperry.MxS.WebApp.Services/"]
COPY ["Server/Core/Sperry.MxS.Core.Common/Sperry.MxS.Core.Common.csproj", "Server/Core/Sperry.MxS.Core.Common/"]
COPY ["Server/Core/Sperry.MxS.Core.Infrastructure/Sperry.MxS.Core.Infrastructure.csproj", "Server/Core/Sperry.MxS.Core.Infrastructure/"]
COPY ["Server/Deprecated/MaxSurvey.Core.Common/MaxSurvey.Core.Common.csproj", "Server/Deprecated/MaxSurvey.Core.Common/"]
COPY ["Server/Deprecated/MaxSurvey.Core.Infrastructure/MaxSurvey.Core.Infrastructure.csproj", "Server/Deprecated/MaxSurvey.Core.Infrastructure/"]


RUN dotnet restore "Server/WebApp/Sperry.MxS.WebApp.Server/Sperry.MxS.WebApp.Server.csproj"

COPY . .

WORKDIR "/src/Server/WebApp/Sperry.MxS.WebApp.Server"

RUN dotnet build "Sperry.MxS.WebApp.Server.csproj" -c Release -o /app/build

ARG BUILDNUM
ENV BUILDNUMenv=${BUILDNUM}

FROM build AS publish

RUN dotnet publish "Sperry.MxS.WebApp.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:Version=${BUILDNUMenv}

FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Sperry.MxS.WebApp.Server.dll"]
