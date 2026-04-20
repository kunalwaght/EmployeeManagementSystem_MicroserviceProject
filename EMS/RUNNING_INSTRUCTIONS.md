# EMS (Employee Management System) - Complete Documentation

## Overview

EMS is a microservices-based Employee Management System built with .NET 8, following Clean Architecture principles and Domain-Driven Design (DDD). The system manages employees, departments, attendance, leave requests, and payroll processing.

## Current Status: ✅ RUNNING

All services are successfully running and accessible via Swagger UI.

## System Architecture

### Microservices Architecture
The system is divided into 5 independent microservices, each with its own database (Database-per-Service pattern):

1. **Employee Service** - Manages employee information
2. **Department Service** - Manages organizational departments
3. **Attendance Service** - Tracks employee attendance
4. **Leave Management Service** - Handles leave requests and approvals
5. **Payroll Service** - Processes salary calculations and payslips

### Why Microservices?
- **Independent Deployment**: Each service can be deployed separately
- **Scalability**: Scale individual services based on load
- **Technology Flexibility**: Each service can use different technologies if needed
- **Fault Isolation**: Failure in one service doesn't affect others
- **Team Autonomy**: Different teams can work on different services

## Technology Stack & Purpose

### Backend Framework
- **.NET 8** - Latest version of Microsoft's cross-platform framework
  - **Purpose**: High-performance, modern web API development
  - **Benefits**: Cross-platform, excellent performance, strong typing

### Database
- **SQL Server 2022** - Microsoft's relational database
  - **Purpose**: Store all application data (employees, departments, attendance, etc.)
  - **Why SQL Server**: ACID compliance, strong consistency, excellent tooling
  - **Data Storage Location**: Docker volume `ems-sqldata` (persists even when containers stop)
  - **Connection**: Each service connects to its own database on the same SQL Server instance

### Database Access
- **Entity Framework Core 8** - Object-Relational Mapper (ORM)
  - **Purpose**: Map C# objects to database tables, handle migrations
  - **Benefits**: Type-safe queries, automatic migrations, change tracking
  - **Code-First Approach**: Database schema is generated from C# classes

### Message Broker (Currently Disabled)
- **RabbitMQ 3.12** - Message queue for asynchronous communication
  - **Purpose**: Enable event-driven communication between services
  - **Why RabbitMQ**: Reliable message delivery, supports multiple patterns
  - **Status**: ⚠️ Currently disabled due to MassTransit licensing

- **MassTransit** - .NET library for message-based communication
  - **Purpose**: Simplify RabbitMQ integration with .NET
  - **Status**: ⚠️ Currently disabled due to licensing requirements

### Design Patterns & Architecture

#### Clean Architecture (Layered Architecture)
Each service follows a 4-layer structure:

```
┌─────────────────────────────────────┐
│   API Layer (Controllers)           │  ← HTTP Endpoints, Swagger
├─────────────────────────────────────┤
│   Application Layer                 │  ← Commands, Queries, DTOs
│   (Business Logic)                  │     MediatR Handlers
├─────────────────────────────────────┤
│   Domain Layer                      │  ← Entities, Enums, Interfaces
│   (Core Business Rules)             │     Repository Interfaces
├─────────────────────────────────────┤
│   Infrastructure Layer              │  ← EF Core, Repositories
│   (Data Access)                     │     Database Migrations
└─────────────────────────────────────┘
```

**Benefits**:
- **Separation of Concerns**: Each layer has a specific responsibility
- **Testability**: Easy to unit test business logic
- **Maintainability**: Changes in one layer don't affect others
- **Flexibility**: Easy to swap implementations (e.g., change database)

#### CQRS Pattern (Command Query Responsibility Segregation)
- **Commands**: Operations that change state (Create, Update, Delete)
- **Queries**: Operations that read data (Get, List)
- **Implementation**: Using MediatR library
- **Benefits**: Clear separation between reads and writes, easier to optimize

#### Repository Pattern
- **Purpose**: Abstract data access logic
- **Benefits**: Easier to test, can swap data sources
- **Example**: `IEmployeeRepository` interface with `EmployeeRepository` implementation

### Containerization
- **Docker** - Container platform
  - **Purpose**: Package each service with its dependencies
  - **Benefits**: Consistent environments, easy deployment, isolation

- **Docker Compose** - Multi-container orchestration
  - **Purpose**: Define and run all services together
  - **Benefits**: Single command to start entire system

## Data Storage Explained

### Where is Data Stored?

#### 1. Database Data (Persistent)
- **Location**: Docker volume named `ems-sqldata`
- **Physical Location**: 
  - Windows: `C:\ProgramData\Docker\volumes\ems-sqldata\_data`
  - Linux: `/var/lib/docker/volumes/ems-sqldata/_data`
- **Persistence**: Data survives container restarts and rebuilds
- **Databases**:
  - `EMS_EmployeeDb` - Employee information
  - `EMS_DepartmentDb` - Department information
  - `EMS_AttendanceDb` - Attendance records
  - `EMS_LeaveManagementDb` - Leave requests
  - `EMS_PayrollDb` - Salary profiles and payslips

#### 2. Application Logs
- **Location**: Inside each container at `/app/logs` (if configured)
- **Persistence**: Lost when container is removed
- **Access**: Use `docker logs <container-name>`

#### 3. RabbitMQ Messages (When Enabled)
- **Location**: RabbitMQ container memory
- **Persistence**: Can be configured for disk persistence
- **Purpose**: Temporary message storage for inter-service communication

### Database Schema per Service

#### Employee Service Database
```
Tables:
- Employees (Id, FirstName, LastName, Email, Phone, Address, 
             JobTitle, DepartmentId, HireDate, Salary, Status)
- __EFMigrationsHistory (tracks applied migrations)
```

#### Department Service Database
```
Tables:
- Departments (Id, Name, Description, ManagerId, EmployeeIds)
- __EFMigrationsHistory
```

#### Attendance Service Database
```
Tables:
- AttendanceRecords (Id, EmployeeId, Date, CheckInTime, 
                     CheckOutTime, Status, Notes)
- __EFMigrationsHistory
```

#### Leave Management Service Database
```
Tables:
- LeaveRequests (Id, EmployeeId, LeaveType, StartDate, EndDate,
                 Reason, Status, ApprovedBy, ApprovedDate)
- __EFMigrationsHistory
```

#### Payroll Service Database
```
Tables:
- SalaryProfiles (Id, EmployeeId, BaseSalary, Allowances, Deductions)
- Payslips (Id, EmployeeId, Month, Year, GrossSalary, NetSalary,
            Deductions, PaymentDate)
- __EFMigrationsHistory
```

## Service Endpoints

| Service | Port | Swagger URL |
|---------|------|-------------|
| Employee Service | 5001 | http://localhost:5001/swagger |
| Department Service | 5002 | http://localhost:5002/swagger |
| Attendance Service | 5003 | http://localhost:5003/swagger |
| Leave Management Service | 5004 | http://localhost:5004/swagger |
| Payroll Service | 5005 | http://localhost:5005/swagger |

## Infrastructure Services

| Service | Port | Access |
|---------|------|--------|
| SQL Server | 1433 | Server: localhost,1433<br>User: sa<br>Password: Your_password123 |
| RabbitMQ Management | 15672 | http://localhost:15672<br>User: guest<br>Password: guest |
| RabbitMQ AMQP | 5672 | amqp://localhost:5672 |

## How to Run the Project

### Prerequisites
1. **Docker Desktop** installed and running
2. **Git** (to clone the repository)
3. **Ports Available**: 1433, 5001-5005, 5672, 15672

### First Time Setup

1. **Navigate to Project Directory**
   ```cmd
   cd C:\Users\kunal\Music\EMS
   ```

2. **Start All Services**
   ```cmd
   docker-compose up -d
   ```
   
   This command will:
   - Pull required Docker images (SQL Server, RabbitMQ)
   - Build all 5 microservices
   - Create databases and apply migrations
   - Start all containers in detached mode

3. **Wait for Services to Start** (30-60 seconds)
   ```cmd
   docker ps
   ```
   All containers should show "Up" status

4. **Verify Services are Running**
   - Open browser: http://localhost:5001/swagger (Employee Service)
   - Open browser: http://localhost:5002/swagger (Department Service)
   - Open browser: http://localhost:5003/swagger (Attendance Service)
   - Open browser: http://localhost:5004/swagger (Leave Management Service)
   - Open browser: http://localhost:5005/swagger (Payroll Service)

### Daily Usage

#### Start Services
```cmd
docker-compose up -d
```

#### Stop Services
```cmd
docker-compose down
```

#### View All Running Containers
```cmd
docker ps
```

#### View Service Logs
```cmd
# View logs for a specific service
docker logs ems-employee-service

# Follow logs in real-time
docker logs -f ems-employee-service

# View last 50 lines
docker logs --tail 50 ems-employee-service
```

## Rebuilding Individual Services

### When to Rebuild a Single Service?
- You made code changes to one service
- You want to test changes without rebuilding everything
- Faster development cycle

### Method 1: Rebuild and Restart Single Service

#### Example: Rebuild Employee Service Only

1. **Stop the specific service**
   ```cmd
   docker-compose stop employee-service
   ```

2. **Rebuild the service**
   ```cmd
   docker-compose build employee-service
   ```

3. **Start the service**
   ```cmd
   docker-compose up -d employee-service
   ```

4. **Verify it's running**
   ```cmd
   docker ps | findstr employee
   docker logs ems-employee-service --tail 20
   ```

#### All Services Commands

**Employee Service:**
```cmd
docker-compose stop employee-service
docker-compose build employee-service
docker-compose up -d employee-service
```

**Department Service:**
```cmd
docker-compose stop department-service
docker-compose build department-service
docker-compose up -d department-service
```

**Attendance Service:**
```cmd
docker-compose stop attendance-service
docker-compose build attendance-service
docker-compose up -d attendance-service
```

**Leave Management Service:**
```cmd
docker-compose stop leave-management-service
docker-compose build leave-management-service
docker-compose up -d leave-management-service
```

**Payroll Service:**
```cmd
docker-compose stop payroll-service
docker-compose build payroll-service
docker-compose up -d payroll-service
```

### Method 2: One-Line Rebuild (Faster)

```cmd
# Rebuild and restart in one command
docker-compose up -d --build employee-service

# This will:
# 1. Build the new image
# 2. Stop the old container
# 3. Start the new container
```

### Method 3: Force Rebuild (Clean Build)

If you're having caching issues:

```cmd
# Remove the old container and image
docker-compose rm -f employee-service
docker rmi ems-employee-service

# Rebuild from scratch
docker-compose build --no-cache employee-service
docker-compose up -d employee-service
```

### Development Workflow Example

Let's say you're working on the Employee Service:

1. **Make code changes** in Visual Studio/VS Code
   - Edit files in `Services/EmployeeService/`

2. **Rebuild only Employee Service**
   ```cmd
   docker-compose up -d --build employee-service
   ```

3. **Check logs for errors**
   ```cmd
   docker logs -f ems-employee-service
   ```

4. **Test in Swagger**
   - Open http://localhost:5001/swagger
   - Test your changes

5. **Repeat** steps 1-4 as needed

### Troubleshooting Individual Services

#### Service Won't Start
```cmd
# Check logs
docker logs ems-employee-service

# Check if port is in use
netstat -ano | findstr :5001

# Remove and recreate
docker-compose rm -f employee-service
docker-compose up -d employee-service
```

#### Database Migration Issues
```cmd
# The service auto-applies migrations on startup
# If there's an issue, check logs:
docker logs ems-employee-service | findstr "Migration"

# To manually run migrations (if needed):
# 1. Stop the service
# 2. Fix migration files
# 3. Rebuild and restart
```

#### Build Errors
```cmd
# View detailed build output
docker-compose build --progress=plain employee-service

# Check if .NET SDK is accessible in container
docker run --rm ems-employee-service dotnet --version
```

## How to Run the Project

## Common Operations

### Start All Services
```cmd
docker-compose up -d
```

### Stop All Services
```cmd
docker-compose down
```

### Rebuild All Services
```cmd
docker-compose up --build -d
```

### Restart All Services
```cmd
docker-compose restart
```

### View All Logs
```cmd
docker-compose logs -f
```

### Remove Everything (Including Data)
```cmd
# WARNING: This deletes all data!
docker-compose down -v

# The -v flag removes volumes (database data will be lost)
```

### Check Service Health
```cmd
# View all containers
docker ps

# Check specific service
docker inspect ems-employee-service

# Test endpoint
curl http://localhost:5001/swagger/index.html
```

## Database Management

### Accessing SQL Server

#### Using SQL Server Management Studio (SSMS)
- **Server**: localhost,1433
- **Authentication**: SQL Server Authentication
- **Login**: sa
- **Password**: Your_password123

#### Using Azure Data Studio
- **Connection String**: Server=localhost,1433;User Id=sa;Password=Your_password123;TrustServerCertificate=True

#### Using Docker Command Line
```cmd
docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C

# Once connected, run SQL:
SELECT name FROM sys.databases;
GO
```

### Backup Database
```cmd
# Backup all databases
docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -Q "BACKUP DATABASE EMS_EmployeeDb TO DISK = '/var/opt/mssql/backup/EMS_EmployeeDb.bak'"
```

### View Database Tables
```cmd
docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -Q "USE EMS_EmployeeDb; SELECT * FROM INFORMATION_SCHEMA.TABLES;"
```

## RabbitMQ Management

### Access RabbitMQ Management UI
- **URL**: http://localhost:15672
- **Username**: guest
- **Password**: guest

### View Queues and Messages
1. Open http://localhost:15672
2. Login with guest/guest
3. Navigate to "Queues" tab
4. View message rates, consumers, etc.

## Performance Monitoring

### View Resource Usage
```cmd
# View CPU and memory usage
docker stats

# View specific service
docker stats ems-employee-service
```

### View Container Details
```cmd
docker inspect ems-employee-service
```

## Important Notes

### MassTransit/RabbitMQ Event Bus
⚠️ **Currently Disabled** - The MassTransit event bus configuration has been commented out in all services due to licensing requirements. 

**Impact**: Inter-service communication via events is not functional. Services can still be used independently via their REST APIs.

**Event-Driven Communication (When Enabled)**:
- Employee Created → Notifies Attendance & Payroll Services
- Leave Approved → Notifies Attendance Service
- Department Changed → Notifies Employee Service

**To Enable**:
1. Obtain a MassTransit license or use the free tier
2. Uncomment the MassTransit configuration blocks in all `Program.cs` files:
   - `Services/EmployeeService/EMS.EmployeeService.API/Program.cs`
   - `Services/DepartmentService/EMS.DepartmentService.API/Program.cs`
   - `Services/AttendanceService/EMS.AttendanceService.API/Program.cs`
   - `Services/LeaveManagementService/EMS.LeaveManagementService.API/Program.cs`
   - `Services/PayrollService/EMS.PayrollService.API/Program.cs`
3. Rebuild the affected services:
   ```cmd
   docker-compose up -d --build
   ```

### Database Migrations
✅ All database migrations are automatically applied on service startup. Each service has its own database:
- EMS_EmployeeDb
- EMS_DepartmentDb
- EMS_AttendanceDb
- EMS_LeaveManagementDb
- EMS_PayrollDb

**Adding New Migrations**:
1. Make changes to entity classes
2. Open terminal in the Infrastructure project directory
3. Run:
   ```cmd
   dotnet ef migrations add MigrationName --startup-project ../EMS.EmployeeService.API
   ```
4. Rebuild the service - migration will auto-apply on startup

### Data Persistence
- **Database data** is stored in Docker volume `ems-sqldata`
- **Data survives** container restarts and rebuilds
- **To reset data**: `docker-compose down -v` (WARNING: Deletes all data!)

### Port Conflicts
If ports are already in use:
1. Check what's using the port: `netstat -ano | findstr :5001`
2. Either stop that process or change ports in `docker-compose.yml`

### Swagger in Production
Currently, Swagger is enabled in all environments (Development and Production) for easier testing. In a real production environment, you should disable Swagger by adding the environment check back:
```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## Testing the APIs

You can test the APIs using:
1. **Swagger UI** - Navigate to any service's Swagger URL (see table above)
2. **Postman/Insomnia** - Import the `.http` files from each service's API project
3. **curl** or any HTTP client
4. **Visual Studio HTTP Client** - Use the `.http` files directly

### Example API Calls

#### 1. Create an Employee
```bash
curl -X POST "http://localhost:5001/api/employees" ^
  -H "Content-Type: application/json" ^
  -d "{\"firstName\":\"John\",\"lastName\":\"Doe\",\"email\":\"john.doe@example.com\",\"phone\":\"1234567890\",\"address\":\"123 Main St\",\"jobTitle\":\"Developer\",\"departmentId\":1,\"hireDate\":\"2024-01-01\",\"salary\":75000}"
```

#### 2. Get Employee by ID
```bash
curl -X GET "http://localhost:5001/api/employees/1"
```

#### 3. Create a Department
```bash
curl -X POST "http://localhost:5002/api/departments" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\":\"Engineering\",\"description\":\"Software Development Team\",\"managerId\":1}"
```

#### 4. Check In Attendance
```bash
curl -X POST "http://localhost:5003/api/attendance/checkin" ^
  -H "Content-Type: application/json" ^
  -d "{\"employeeId\":1,\"checkInTime\":\"2024-02-21T09:00:00\"}"
```

#### 5. Submit Leave Request
```bash
curl -X POST "http://localhost:5004/api/leaverequests" ^
  -H "Content-Type: application/json" ^
  -d "{\"employeeId\":1,\"leaveType\":\"Vacation\",\"startDate\":\"2024-03-01\",\"endDate\":\"2024-03-05\",\"reason\":\"Family vacation\"}"
```

#### 6. Calculate Salary
```bash
curl -X POST "http://localhost:5005/api/payroll/calculate" ^
  -H "Content-Type: application/json" ^
  -d "{\"employeeId\":1,\"month\":2,\"year\":2024}"
```

### Using Swagger UI (Recommended for Testing)

1. **Open Swagger**: http://localhost:5001/swagger
2. **Expand an endpoint** (e.g., POST /api/employees)
3. **Click "Try it out"**
4. **Fill in the request body**:
   ```json
   {
     "firstName": "Jane",
     "lastName": "Smith",
     "email": "jane.smith@example.com",
     "phone": "9876543210",
     "address": "456 Oak Ave",
     "jobTitle": "Manager",
     "departmentId": 1,
     "hireDate": "2024-02-01",
     "salary": 90000
   }
   ```
5. **Click "Execute"**
6. **View the response**

### Testing Workflow

#### Complete Employee Onboarding Flow:
1. Create Department (Department Service)
2. Create Employee (Employee Service)
3. Create Salary Profile (Payroll Service)
4. Employee Checks In (Attendance Service)
5. Employee Submits Leave (Leave Management Service)
6. Manager Approves Leave (Leave Management Service)
7. Calculate Monthly Salary (Payroll Service)

## Project Structure

```
EMS/
├── docker-compose.yml              # Orchestrates all services
├── EMS.sln                         # Solution file
├── BuildingBlocks/
│   └── EMS.EventBus/              # Shared event bus library
│       └── RabbitMqSettings.cs    # RabbitMQ configuration
├── Services/
│   ├── EmployeeService/
│   │   ├── EMS.EmployeeService.API/
│   │   │   ├── Controllers/       # REST API endpoints
│   │   │   ├── Program.cs         # Service configuration
│   │   │   ├── Dockerfile         # Container definition
│   │   │   └── appsettings.json   # Configuration
│   │   ├── EMS.EmployeeService.Application/
│   │   │   ├── Commands/          # CQRS Commands
│   │   │   ├── Queries/           # CQRS Queries
│   │   │   └── DTOs/              # Data Transfer Objects
│   │   ├── EMS.EmployeeService.Domain/
│   │   │   ├── Entities/          # Domain models
│   │   │   ├── Enums/             # Enumerations
│   │   │   └── Repositories/      # Repository interfaces
│   │   └── EMS.EmployeeService.Infrastructure/
│   │       ├── Data/              # DbContext
│   │       ├── Repositories/      # Repository implementations
│   │       └── Migrations/        # EF Core migrations
│   ├── DepartmentService/         # Same structure as above
│   ├── AttendanceService/         # Same structure as above
│   ├── LeaveManagementService/    # Same structure as above
│   └── PayrollService/            # Same structure as above
└── RUNNING_INSTRUCTIONS.md        # This file
```

## Development Guidelines

### Adding a New Feature to a Service

Example: Adding "Update Employee" functionality

1. **Domain Layer** - Add method to repository interface
   ```csharp
   // IEmployeeRepository.cs
   Task UpdateAsync(Employee employee);
   ```

2. **Infrastructure Layer** - Implement repository method
   ```csharp
   // EmployeeRepository.cs
   public async Task UpdateAsync(Employee employee)
   {
       _context.Employees.Update(employee);
       await _context.SaveChangesAsync();
   }
   ```

3. **Application Layer** - Create command
   ```csharp
   // UpdateEmployeeCommand.cs
   public class UpdateEmployeeCommand : IRequest<EmployeeDto>
   {
       public int Id { get; set; }
       public string FirstName { get; set; }
       // ... other properties
   }
   ```

4. **Application Layer** - Create command handler
   ```csharp
   // UpdateEmployeeCommandHandler.cs
   public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, EmployeeDto>
   {
       // Implementation
   }
   ```

5. **API Layer** - Add controller endpoint
   ```csharp
   // EmployeesController.cs
   [HttpPut("{id}")]
   public async Task<ActionResult<EmployeeDto>> Update(int id, UpdateEmployeeCommand command)
   {
       command.Id = id;
       var result = await _mediator.Send(command);
       return Ok(result);
   }
   ```

6. **Rebuild the service**
   ```cmd
   docker-compose up -d --build employee-service
   ```

7. **Test in Swagger**
   - Open http://localhost:5001/swagger
   - Test the new PUT endpoint

### Adding a New Migration

When you modify entity classes:

```cmd
# Navigate to Infrastructure project
cd Services/EmployeeService/EMS.EmployeeService.Infrastructure

# Add migration
dotnet ef migrations add AddEmployeePhotoField --startup-project ../EMS.EmployeeService.API

# Migration will auto-apply on next service start
```

### Code Style Guidelines

- Use **async/await** for all I/O operations
- Follow **SOLID principles**
- Use **dependency injection** for all dependencies
- Keep controllers **thin** - business logic in handlers
- Use **DTOs** for API responses (never expose entities directly)
- Add **XML comments** for public APIs
- Use **meaningful names** for variables and methods

## Troubleshooting

### Service Won't Start
```cmd
# Check logs
docker logs ems-employee-service

# Common issues:
# 1. Port already in use
# 2. Database connection failed
# 3. Migration error
```

### Database Connection Issues
```cmd
# Check if SQL Server is running
docker ps | findstr sqlserver

# Check SQL Server logs
docker logs ems-sqlserver

# Test connection
docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -Q "SELECT 1"
```

### Build Failures
```cmd
# Clear Docker cache
docker system prune -a

# Rebuild from scratch
docker-compose build --no-cache employee-service
```

### Port Already in Use
```cmd
# Find what's using the port
netstat -ano | findstr :5001

# Kill the process (replace PID)
taskkill /PID <PID> /F

# Or change port in docker-compose.yml
```

## Security Considerations

### Current Setup (Development)
- ⚠️ SQL Server uses default password
- ⚠️ RabbitMQ uses default credentials
- ⚠️ No authentication on APIs
- ⚠️ Swagger enabled in production

### For Production
1. **Change default passwords** in docker-compose.yml
2. **Add API authentication** (JWT tokens)
3. **Disable Swagger** in production
4. **Use HTTPS** with valid certificates
5. **Add rate limiting**
6. **Implement API gateway** (e.g., Ocelot, YARP)
7. **Add logging and monitoring** (e.g., Serilog, ELK stack)
8. **Use secrets management** (e.g., Azure Key Vault)

## Next Steps

### Recommended Enhancements
1. **Add Authentication & Authorization** (JWT, Identity Server)
2. **Implement API Gateway** (Ocelot, YARP)
3. **Add Logging** (Serilog, ELK Stack)
4. **Add Monitoring** (Prometheus, Grafana)
5. **Add Unit Tests** (xUnit, NUnit)
6. **Add Integration Tests** (TestContainers)
7. **Enable MassTransit** for event-driven communication
8. **Add Caching** (Redis)
9. **Add Health Checks** (ASP.NET Core Health Checks)
10. **CI/CD Pipeline** (GitHub Actions, Azure DevOps)

## Support & Resources

### Documentation
- [.NET 8 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Docker Documentation](https://docs.docker.com/)
- [MediatR](https://github.com/jbogard/MediatR)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

### Common Commands Reference
```cmd
# Start everything
docker-compose up -d

# Stop everything
docker-compose down

# Rebuild single service
docker-compose up -d --build employee-service

# View logs
docker logs -f ems-employee-service

# Access SQL Server
docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C

# Check running containers
docker ps

# Check resource usage
docker stats

# Remove everything including data
docker-compose down -v
```
