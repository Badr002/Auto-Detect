FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Backend/BugDetectionService/AutoDetect.BugDetectionService.csproj", "Backend/BugDetectionService/"]
COPY ["Backend/Shared/AutoDetect.Shared.csproj", "Backend/Shared/"]

RUN dotnet restore "Backend/BugDetectionService/AutoDetect.BugDetectionService.csproj"

COPY . .

WORKDIR "/src/Backend/BugDetectionService"
RUN dotnet build "AutoDetect.BugDetectionService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AutoDetect.BugDetectionService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AutoDetect.BugDetectionService.dll"]
