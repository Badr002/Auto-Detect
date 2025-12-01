FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Backend/ApiGateway/AutoDetect.ApiGateway.csproj", "Backend/ApiGateway/"]
COPY ["Backend/Shared/AutoDetect.Shared.csproj", "Backend/Shared/"]

RUN dotnet restore "Backend/ApiGateway/AutoDetect.ApiGateway.csproj"

COPY . .

WORKDIR "/src/Backend/ApiGateway"
RUN dotnet build "AutoDetect.ApiGateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AutoDetect.ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AutoDetect.ApiGateway.dll"]
