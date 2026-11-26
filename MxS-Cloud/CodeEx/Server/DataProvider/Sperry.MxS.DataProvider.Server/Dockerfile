#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ARG BUILDNUM
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["Server/DataProvider/Sperry.MxS.DataProvider.Server/Sperry.MxS.DataProvider.Server.csproj", "Server/DataProvider/Sperry.MxS.DataProvider.Server/"]
COPY ["Server/DataProvider/Sperry.MxS.DataProvider.Common/Sperry.MxS.DataProvider.Common.csproj", "Server/DataProvider/Sperry.MxS.DataProvider.Common/"]
COPY ["Server/DataProvider/Sperry.MxS.DataProvider.Services/Sperry.MxS.DataProvider.Services.csproj", "Server/DataProvider/Sperry.MxS.DataProvider.Services/"]
COPY ["Server/Core/Sperry.MxS.Core.Common/Sperry.MxS.Core.Common.csproj", "Server/Core/Sperry.MxS.Core.Common/"]
COPY ["Server/Core/Sperry.MxS.Core.Infrastructure/Sperry.MxS.Core.Infrastructure.csproj", "Server/Core/Sperry.MxS.Core.Infrastructure/"]
COPY ["Server/Core/Sperry.MxS.Core.Repository/Sperry.MxS.Core.Repository.csproj", "Server/Core/Sperry.MxS.Core.Repository/"]
COPY ["Server/Deprecated/MaxSurvey.Core.Common/MaxSurvey.Core.Common.csproj", "Server/Deprecated/MaxSurvey.Core.Common/"]
COPY ["Server/Deprecated/MaxSurvey.Core.Infrastructure/MaxSurvey.Core.Infrastructure.csproj", "Server/Deprecated/MaxSurvey.Core.Infrastructure/"]
RUN dotnet restore "Server/DataProvider/Sperry.MxS.DataProvider.Server/Sperry.MxS.DataProvider.Server.csproj"
COPY . .
WORKDIR "/src/Server/DataProvider/Sperry.MxS.DataProvider.Server"
RUN dotnet build "Sperry.MxS.DataProvider.Server.csproj" -c Release -o /app/build

ARG BUILDNUM
ENV BUILDNUMenv=${BUILDNUM}
FROM build AS publish
RUN dotnet publish "Sperry.MxS.DataProvider.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:Version=${BUILDNUMenv}

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Sperry.MxS.DataProvider.Server.dll"]