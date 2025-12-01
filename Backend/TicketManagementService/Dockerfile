FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Backend/TicketManagementService/AutoDetect.TicketManagementService.csproj", "Backend/TicketManagementService/"]
COPY ["Backend/Shared/AutoDetect.Shared.csproj", "Backend/Shared/"]

RUN dotnet restore "Backend/TicketManagementService/AutoDetect.TicketManagementService.csproj"

COPY . .

WORKDIR "/src/Backend/TicketManagementService"
RUN dotnet build "AutoDetect.TicketManagementService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AutoDetect.TicketManagementService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AutoDetect.TicketManagementService.dll"]
