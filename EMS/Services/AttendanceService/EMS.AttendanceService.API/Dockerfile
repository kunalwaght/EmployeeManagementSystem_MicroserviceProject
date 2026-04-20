FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/AttendanceService/EMS.AttendanceService.API/EMS.AttendanceService.API.csproj", "Services/AttendanceService/EMS.AttendanceService.API/"]
COPY ["Services/AttendanceService/EMS.AttendanceService.Application/EMS.AttendanceService.Application.csproj", "Services/AttendanceService/EMS.AttendanceService.Application/"]
COPY ["Services/AttendanceService/EMS.AttendanceService.Domain/EMS.AttendanceService.Domain.csproj", "Services/AttendanceService/EMS.AttendanceService.Domain/"]
COPY ["Services/AttendanceService/EMS.AttendanceService.Infrastructure/EMS.AttendanceService.Infrastructure.csproj", "Services/AttendanceService/EMS.AttendanceService.Infrastructure/"]
COPY ["BuildingBlocks/EMS.EventBus/EMS.EventBus.csproj", "BuildingBlocks/EMS.EventBus/"]
RUN dotnet restore "./Services/AttendanceService/EMS.AttendanceService.API/EMS.AttendanceService.API.csproj"
COPY . .
WORKDIR "/src/Services/AttendanceService/EMS.AttendanceService.API"
RUN dotnet build "./EMS.AttendanceService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EMS.AttendanceService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EMS.AttendanceService.API.dll"]
