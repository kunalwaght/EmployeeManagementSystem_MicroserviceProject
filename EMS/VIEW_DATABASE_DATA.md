# How to View Database Tables and Data

## Method 1: Using Docker Command Line (Quickest)

### Connect to SQL Server
```cmd
docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C
```

### View All Databases
```sql
SELECT name FROM sys.databases;
GO
```

### Switch to a Database
```sql
USE EMS_EmployeeDb;
GO
```

### View All Tables in Current Database
```sql
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';
GO
```

### View All Data from Employees Table
```sql
SELECT * FROM Employees;
GO
```

### View Specific Columns
```sql
SELECT Id, FirstName, LastName, Email, JobTitle, Salary FROM Employees;
GO
```

### View with Filtering
```sql
-- Find employees with salary > 70000
SELECT * FROM Employees WHERE Salary > 70000;
GO

-- Find employee by email
SELECT * FROM Employees WHERE Email = 'john.doe@example.com';
GO

-- Find employees hired after a date
SELECT * FROM Employees WHERE HireDate > '2024-01-01';
GO
```

### Count Records
```sql
SELECT COUNT(*) as TotalEmployees FROM Employees;
GO
```

### Exit SQL Command Line
```sql
EXIT
```

## Method 2: Using SQL Server Management Studio (SSMS)

### Step 1: Install SSMS
Download from: https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms

### Step 2: Connect to Database
1. Open SSMS
2. In "Connect to Server" dialog:
   - **Server type**: Database Engine
   - **Server name**: localhost,1433
   - **Authentication**: SQL Server Authentication
   - **Login**: sa
   - **Password**: Your_password123
3. Click "Connect"

### Step 3: View Data
1. Expand "Databases" in Object Explorer
2. Expand your database (e.g., EMS_EmployeeDb)
3. Expand "Tables"
4. Right-click on a table (e.g., dbo.Employees)
5. Select "Select Top 1000 Rows"

### Step 4: Run Custom Queries
1. Click "New Query" button
2. Make sure correct database is selected in dropdown
3. Type your SQL query:
   ```sql
   SELECT * FROM Employees;
   ```
4. Press F5 or click "Execute"

## Method 3: Using Azure Data Studio (Cross-Platform)

### Step 1: Install Azure Data Studio
Download from: https://learn.microsoft.com/en-us/azure-data-studio/download-azure-data-studio

### Step 2: Connect to Database
1. Open Azure Data Studio
2. Click "New Connection"
3. Fill in connection details:
   - **Connection type**: Microsoft SQL Server
   - **Server**: localhost,1433
   - **Authentication type**: SQL Login
   - **User name**: sa
   - **Password**: Your_password123
   - **Database**: <Default> or select specific database
   - **Trust server certificate**: Yes
4. Click "Connect"

### Step 3: View Data
1. Expand server in Connections panel
2. Expand "Databases"
3. Expand your database
4. Expand "Tables"
5. Right-click table → "Select Top 1000"

### Step 4: Run Queries
1. Click "New Query"
2. Write SQL and press F5

## Method 4: Using Visual Studio Code with SQL Extension

### Step 1: Install Extension
1. Open VS Code
2. Go to Extensions (Ctrl+Shift+X)
3. Search for "SQL Server (mssql)"
4. Install the extension by Microsoft

### Step 2: Connect
1. Press Ctrl+Shift+P
2. Type "MSSQL: Connect"
3. Create new connection profile:
   - **Server name**: localhost,1433
   - **Database name**: <Default>
   - **Authentication Type**: SQL Login
   - **User name**: sa
   - **Password**: Your_password123
   - **Save Password**: Yes
   - **Profile Name**: EMS Local

### Step 3: Query Data
1. Create new file with .sql extension
2. Write query:
   ```sql
   SELECT * FROM EMS_EmployeeDb.dbo.Employees;
   ```
3. Press Ctrl+Shift+E to execute

## Method 5: Using PowerShell Script

Create a file `query-database.ps1`:

```powershell
# Query database using PowerShell
$query = "SELECT * FROM Employees"
$database = "EMS_EmployeeDb"

docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd `
    -S localhost `
    -U sa `
    -P Your_password123 `
    -C `
    -d $database `
    -Q $query
```

Run it:
```cmd
powershell -File query-database.ps1
```

## Quick Reference: Common SQL Queries

### View All Employees
```sql
USE EMS_EmployeeDb;
GO
SELECT * FROM Employees;
GO
```

### View All Departments
```sql
USE EMS_DepartmentDb;
GO
SELECT * FROM Departments;
GO
```

### View All Attendance Records
```sql
USE EMS_AttendanceDb;
GO
SELECT * FROM AttendanceRecords;
GO
```

### View All Leave Requests
```sql
USE EMS_LeaveManagementDb;
GO
SELECT * FROM LeaveRequests;
GO
```

### View All Payslips
```sql
USE EMS_PayrollDb;
GO
SELECT * FROM Payslips;
GO
```

### View Salary Profiles
```sql
USE EMS_PayrollDb;
GO
SELECT * FROM SalaryProfiles;
GO
```

### Join Queries (Advanced)

#### Get Employee with Department Info
```sql
-- Note: This requires cross-database query or API calls
-- In microservices, you typically call APIs instead

-- If you want to see employee data:
USE EMS_EmployeeDb;
GO
SELECT 
    Id,
    FirstName,
    LastName,
    Email,
    JobTitle,
    DepartmentId,
    Salary,
    HireDate
FROM Employees;
GO
```

#### Get Attendance with Employee Details
```sql
USE EMS_AttendanceDb;
GO
SELECT 
    ar.Id,
    ar.EmployeeId,
    ar.Date,
    ar.CheckInTime,
    ar.CheckOutTime,
    ar.Status
FROM AttendanceRecords ar
ORDER BY ar.Date DESC;
GO
```

## Practical Examples

### Example 1: Check if Employee Exists
```cmd
docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -d EMS_EmployeeDb -Q "SELECT COUNT(*) as EmployeeCount FROM Employees"
```

### Example 2: View Last 10 Employees
```cmd
docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -d EMS_EmployeeDb -Q "SELECT TOP 10 * FROM Employees ORDER BY Id DESC"
```

### Example 3: View Today's Attendance
```cmd
docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -d EMS_AttendanceDb -Q "SELECT * FROM AttendanceRecords WHERE CAST(Date AS DATE) = CAST(GETDATE() AS DATE)"
```

### Example 4: View Pending Leave Requests
```cmd
docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -d EMS_LeaveManagementDb -Q "SELECT * FROM LeaveRequests WHERE Status = 0"
```

## Interactive SQL Session

For an interactive session where you can run multiple queries:

```cmd
# Start interactive session
docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C

# Now you can run multiple queries:
USE EMS_EmployeeDb;
GO

SELECT * FROM Employees;
GO

SELECT COUNT(*) FROM Employees;
GO

SELECT * FROM Employees WHERE Salary > 70000;
GO

# Exit when done
EXIT
```

## Export Data to CSV

### Using sqlcmd
```cmd
docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C -d EMS_EmployeeDb -Q "SELECT * FROM Employees" -o employees.csv -s"," -W
```

### Using PowerShell
```powershell
$query = "SELECT * FROM Employees"
docker exec ems-sqlserver /opt/mssql-tools18/bin/sqlcmd `
    -S localhost -U sa -P Your_password123 -C `
    -d EMS_EmployeeDb -Q $query `
    -s "," -W | Out-File -FilePath "employees.csv"
```

## Troubleshooting

### Can't Connect to Database
```cmd
# Check if SQL Server container is running
docker ps | findstr sqlserver

# Check SQL Server logs
docker logs ems-sqlserver

# Restart SQL Server container
docker restart ems-sqlserver
```

### Table Not Found
```cmd
# Make sure you're in the correct database
USE EMS_EmployeeDb;
GO

# List all tables
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;
GO
```

### No Data in Tables
```cmd
# Check if migrations ran
SELECT * FROM __EFMigrationsHistory;
GO

# If no data, you need to create some via the API
# Use Swagger UI to create test data
```

## Creating Test Data

If your tables are empty, create test data using the APIs:

### Using Swagger UI
1. Open http://localhost:5001/swagger
2. Expand POST /api/employees
3. Click "Try it out"
4. Enter employee data
5. Click "Execute"

### Using curl
```cmd
curl -X POST "http://localhost:5001/api/employees" ^
  -H "Content-Type: application/json" ^
  -d "{\"firstName\":\"John\",\"lastName\":\"Doe\",\"email\":\"john.doe@example.com\",\"phone\":\"1234567890\",\"address\":\"123 Main St\",\"jobTitle\":\"Developer\",\"departmentId\":1,\"hireDate\":\"2024-01-01\",\"salary\":75000}"
```

## Summary of Best Methods

| Method | Best For | Difficulty |
|--------|----------|------------|
| Docker Command Line | Quick checks, automation | Easy |
| SSMS | Windows users, complex queries | Medium |
| Azure Data Studio | Cross-platform, modern UI | Easy |
| VS Code Extension | Developers already using VS Code | Easy |
| PowerShell Script | Automation, reporting | Medium |

## Recommended Workflow

1. **For quick checks**: Use Docker command line
2. **For development**: Use Azure Data Studio or VS Code
3. **For complex analysis**: Use SSMS (Windows) or Azure Data Studio
4. **For automation**: Use PowerShell scripts
