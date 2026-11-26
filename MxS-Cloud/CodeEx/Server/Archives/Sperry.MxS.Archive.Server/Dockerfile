#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ARG BUILDNUM
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["Server/Archives/Sperry.MxS.Archive.Server/Sperry.MxS.Archive.Server.csproj", "Server/Archives/Sperry.MxS.Archive.Server/"]
COPY ["Server/Archives/Sperry.MxS.Archive.Common/Sperry.MxS.Archive.Common.csproj", "Server/Archives/Sperry.MxS.Archive.Common/"]
COPY ["Server/Archives/Sperry.MxS.Archive.Services/Sperry.MxS.Archive.Services.csproj", "Server/Archives/Sperry.MxS.Archive.Services/"]
COPY ["Server/Core/Sperry.MxS.Core.Common/Sperry.MxS.Core.Common.csproj", "Server/Core/Sperry.MxS.Core.Common/"]
COPY ["Server/Core/Sperry.MxS.Core.Infrastructure/Sperry.MxS.Core.Infrastructure.csproj", "Server/Core/Sperry.MxS.Core.Infrastructure/"]
COPY ["Server/Core/Sperry.MxS.Core.Repository/Sperry.MxS.Core.Repository.csproj", "Server/Core/Sperry.MxS.Core.Repository/"]
RUN dotnet restore "Server/Archives/Sperry.MxS.Archive.Server/Sperry.MxS.Archive.Server.csproj"
COPY . .
WORKDIR "/src/Server/Archives/Sperry.MxS.Archive.Server"
RUN dotnet build "Sperry.MxS.Archive.Server.csproj" -c Release -o /app/build

ARG BUILDNUM
ENV BUILDNUMenv=${BUILDNUM}
FROM build AS publish
RUN dotnet publish "Sperry.MxS.Archive.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:Version=${BUILDNUMenv}

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Sperry.MxS.Archive.Server.dll"]