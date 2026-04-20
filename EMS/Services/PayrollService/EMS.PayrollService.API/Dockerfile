FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/PayrollService/EMS.PayrollService.API/EMS.PayrollService.API.csproj", "Services/PayrollService/EMS.PayrollService.API/"]
COPY ["Services/PayrollService/EMS.PayrollService.Application/EMS.PayrollService.Application.csproj", "Services/PayrollService/EMS.PayrollService.Application/"]
COPY ["Services/PayrollService/EMS.PayrollService.Domain/EMS.PayrollService.Domain.csproj", "Services/PayrollService/EMS.PayrollService.Domain/"]
COPY ["Services/PayrollService/EMS.PayrollService.Infrastructure/EMS.PayrollService.Infrastructure.csproj", "Services/PayrollService/EMS.PayrollService.Infrastructure/"]
COPY ["BuildingBlocks/EMS.EventBus/EMS.EventBus.csproj", "BuildingBlocks/EMS.EventBus/"]
RUN dotnet restore "./Services/PayrollService/EMS.PayrollService.API/EMS.PayrollService.API.csproj"
COPY . .
WORKDIR "/src/Services/PayrollService/EMS.PayrollService.API"
RUN dotnet build "./EMS.PayrollService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EMS.PayrollService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EMS.PayrollService.API.dll"]
