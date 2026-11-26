# Base stage - Windows container
FROM mcr.microsoft.com/dotnet/aspnet:9.0-nanoserver-ltsc2022 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
EXPOSE 9091

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0-nanoserver-ltsc2022 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SDS.SurveyQC.DataProvider/SDS.SurveyQC.DataProvider.csproj", "SDS.SurveyQC.DataProvider/"]
RUN dotnet restore "./SDS.SurveyQC.DataProvider/SDS.SurveyQC.DataProvider.csproj"
COPY . .
WORKDIR "/src/SDS.SurveyQC.DataProvider"
RUN dotnet build "./SDS.SurveyQC.DataProvider.csproj" -c $BUILD_CONFIGURATION -o /app/build
# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./SDS.SurveyQC.DataProvider.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SDS.SurveyQC.DataProvider.dll"]
