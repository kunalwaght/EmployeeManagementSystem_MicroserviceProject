FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/DepartmentService/EMS.DepartmentService.API/EMS.DepartmentService.API.csproj", "Services/DepartmentService/EMS.DepartmentService.API/"]
COPY ["Services/DepartmentService/EMS.DepartmentService.Application/EMS.DepartmentService.Application.csproj", "Services/DepartmentService/EMS.DepartmentService.Application/"]
COPY ["Services/DepartmentService/EMS.DepartmentService.Domain/EMS.DepartmentService.Domain.csproj", "Services/DepartmentService/EMS.DepartmentService.Domain/"]
COPY ["Services/DepartmentService/EMS.DepartmentService.Infrastructure/EMS.DepartmentService.Infrastructure.csproj", "Services/DepartmentService/EMS.DepartmentService.Infrastructure/"]
COPY ["BuildingBlocks/EMS.EventBus/EMS.EventBus.csproj", "BuildingBlocks/EMS.EventBus/"]
RUN dotnet restore "./Services/DepartmentService/EMS.DepartmentService.API/EMS.DepartmentService.API.csproj"
COPY . .
WORKDIR "/src/Services/DepartmentService/EMS.DepartmentService.API"
RUN dotnet build "./EMS.DepartmentService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EMS.DepartmentService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EMS.DepartmentService.API.dll"]
