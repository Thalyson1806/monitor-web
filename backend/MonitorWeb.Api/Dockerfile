FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MonitorWeb.Api/MonitorWeb.Api.csproj", "MonitorWeb.Api/"]
COPY ["MonitorWeb.Application/MonitorWeb.Application.csproj", "MonitorWeb.Application/"]
COPY ["MonitorWeb.Domain/MonitorWeb.Domain.csproj", "MonitorWeb.Domain/"]
COPY ["MonitorWeb.Infrastructure/MonitorWeb.Infrastructure.csproj", "MonitorWeb.Infrastructure/"]
RUN dotnet restore "MonitorWeb.Api/MonitorWeb.Api.csproj"
COPY . .
WORKDIR "/src/MonitorWeb.Api"
RUN dotnet build "MonitorWeb.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MonitorWeb.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MonitorWeb.Api.dll"]
