#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ARG BUILDNUM
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["Server/ObservatoryService/Sperry.MxS.ObservatoryService.Server/Sperry.MxS.ObservatoryService.Server.csproj", "Server/ObservatoryService/Sperry.MxS.ObservatoryService.Server/"]
COPY ["Server/Processor/Sperry.MxS.Processor.Services/Sperry.MxS.Processor.Services.csproj", "Server/Processor/Sperry.MxS.Processor.Services/"]
COPY ["Server/ObservatoryService/Sperry.MxS.ObservatoryService.Common/Sperry.MxS.ObservatoryService.Common.csproj", "Server/ObservatoryService/Sperry.MxS.ObservatoryService.Common/"]
COPY ["Server/ObservatoryService/Sperry.MxS.ObservatoryService.Services/Sperry.MxS.ObservatoryService.Services.csproj", "Server/ObservatoryService/Sperry.MxS.ObservatoryService.Services/"]
COPY ["Server/Core/Sperry.MxS.Core.Common/Sperry.MxS.Core.Common.csproj", "Server/Core/Sperry.MxS.Core.Common/"]
COPY ["Server/Core/Sperry.MxS.Core.Infrastructure/Sperry.MxS.Core.Infrastructure.csproj", "Server/Core/Sperry.MxS.Core.Infrastructure/"]
COPY ["Server/Core/Sperry.MxS.Core.Repository/Sperry.MxS.Core.Repository.csproj", "Server/Core/Sperry.MxS.Core.Repository/"]


RUN dotnet restore "Server/ObservatoryService/Sperry.MxS.ObservatoryService.Server/Sperry.MxS.ObservatoryService.Server.csproj"
COPY . .
WORKDIR "/src/Server/ObservatoryService/Sperry.MxS.ObservatoryService.Server"
RUN dotnet build "Sperry.MxS.ObservatoryService.Server.csproj" -c Release -o /app/build

ARG BUILDNUM
ENV BUILDNUMenv=${BUILDNUM}
FROM build AS publish
RUN dotnet publish "Sperry.MxS.ObservatoryService.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:Version=${BUILDNUMenv}

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Sperry.MxS.ObservatoryService.Server.dll"]