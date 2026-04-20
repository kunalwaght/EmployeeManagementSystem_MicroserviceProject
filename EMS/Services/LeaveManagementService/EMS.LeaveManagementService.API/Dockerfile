FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/LeaveManagementService/EMS.LeaveManagementService.API/EMS.LeaveManagementService.API.csproj", "Services/LeaveManagementService/EMS.LeaveManagementService.API/"]
COPY ["Services/LeaveManagementService/EMS.LeaveManagementService.Application/EMS.LeaveManagementService.Application.csproj", "Services/LeaveManagementService/EMS.LeaveManagementService.Application/"]
COPY ["Services/LeaveManagementService/EMS.LeaveManagementService.Domain/EMS.LeaveManagementService.Domain.csproj", "Services/LeaveManagementService/EMS.LeaveManagementService.Domain/"]
COPY ["Services/LeaveManagementService/EMS.LeaveManagementService.Infrastructure/EMS.LeaveManagementService.Infrastructure.csproj", "Services/LeaveManagementService/EMS.LeaveManagementService.Infrastructure/"]
COPY ["BuildingBlocks/EMS.EventBus/EMS.EventBus.csproj", "BuildingBlocks/EMS.EventBus/"]
RUN dotnet restore "./Services/LeaveManagementService/EMS.LeaveManagementService.API/EMS.LeaveManagementService.API.csproj"
COPY . .
WORKDIR "/src/Services/LeaveManagementService/EMS.LeaveManagementService.API"
RUN dotnet build "./EMS.LeaveManagementService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EMS.LeaveManagementService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EMS.LeaveManagementService.API.dll"]
