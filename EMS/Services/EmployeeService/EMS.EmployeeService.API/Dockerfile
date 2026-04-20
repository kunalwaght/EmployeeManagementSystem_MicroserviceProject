FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/EmployeeService/EMS.EmployeeService.API/EMS.EmployeeService.API.csproj", "Services/EmployeeService/EMS.EmployeeService.API/"]
COPY ["Services/EmployeeService/EMS.EmployeeService.Application/EMS.EmployeeService.Application.csproj", "Services/EmployeeService/EMS.EmployeeService.Application/"]
COPY ["Services/EmployeeService/EMS.EmployeeService.Domain/EMS.EmployeeService.Domain.csproj", "Services/EmployeeService/EMS.EmployeeService.Domain/"]
COPY ["Services/EmployeeService/EMS.EmployeeService.Infrastructure/EMS.EmployeeService.Infrastructure.csproj", "Services/EmployeeService/EMS.EmployeeService.Infrastructure/"]
COPY ["BuildingBlocks/EMS.EventBus/EMS.EventBus.csproj", "BuildingBlocks/EMS.EventBus/"]
RUN dotnet restore "./Services/EmployeeService/EMS.EmployeeService.API/EMS.EmployeeService.API.csproj"
COPY . .
WORKDIR "/src/Services/EmployeeService/EMS.EmployeeService.API"
RUN dotnet build "./EMS.EmployeeService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EMS.EmployeeService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EMS.EmployeeService.API.dll"]
