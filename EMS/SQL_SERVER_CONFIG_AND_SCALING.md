# SQL Server Configuration & Application Scaling Guide

## Part 1: How SQL Server Password is Created

### You DID Configure It! Here's Where:

The SQL Server password is configured in your `docker-compose.yml` file. Let me show you:

```yaml
sqlserver:
  image: mcr.microsoft.com/mssql/server:2022-latest
  container_name: ems-sqlserver
  environment:
    - ACCEPT_EULA=Y
    - MSSQL_SA_PASSWORD=Your_password123  # ← THIS IS WHERE YOU SET THE PASSWORD
```

### How It Works:

1. **Environment Variable**: `MSSQL_SA_PASSWORD=Your_password123`
   - This tells SQL Server container to create the `sa` (System Administrator) user with password `Your_password123`
   - `sa` is the default admin user in SQL Server (like `root` in MySQL)

2. **When Container Starts**:
   - Docker reads the environment variable
   - SQL Server initializes with this password
   - The password is set ONLY on first startup
   - If you change it later, you need to recreate the container

3. **Services Connect Using This Password**:
   ```yaml
   employee-service:
     environment:
       - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EMS_EmployeeDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True
   ```
   - Each service uses the same password to connect
   - `User Id=sa` - uses the sa account
   - `Password=Your_password123` - must match the SQL Server password

### How to Change SQL Server Password

#### Method 1: Change Before First Run (Easiest)

1. **Edit docker-compose.yml** BEFORE first `docker-compose up`:
   ```yaml
   sqlserver:
     environment:
       - MSSQL_SA_PASSWORD=MyNewSecurePassword123!
   ```

2. **Update all service connection strings**:
   ```yaml
   employee-service:
     environment:
       - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EMS_EmployeeDb;User Id=sa;Password=MyNewSecurePassword123!;TrustServerCertificate=True
   ```

3. **Start services**:
   ```cmd
   docker-compose up -d
   ```

#### Method 2: Change After Already Running

1. **Stop all services**:
   ```cmd
   docker-compose down
   ```

2. **Remove SQL Server volume** (WARNING: Deletes all data!):
   ```cmd
   docker volume rm ems-sqldata
   ```

3. **Edit docker-compose.yml** with new password

4. **Start services** (SQL Server will initialize with new password):
   ```cmd
   docker-compose up -d
   ```

#### Method 3: Change Password Without Losing Data

1. **Connect to SQL Server**:
   ```cmd
   docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C
   ```

2. **Change password**:
   ```sql
   ALTER LOGIN sa WITH PASSWORD = 'MyNewSecurePassword123!';
   GO
   EXIT
   ```

3. **Update docker-compose.yml** with new password in:
   - `MSSQL_SA_PASSWORD` environment variable
   - All service connection strings

4. **Restart services**:
   ```cmd
   docker-compose restart
   ```

### Creating Additional SQL Server Users (Recommended for Production)

Instead of using `sa` for everything, create separate users:

```cmd
# Connect to SQL Server
docker exec -it ems-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Your_password123 -C
```

```sql
-- Create login for Employee Service
CREATE LOGIN employee_user WITH PASSWORD = 'EmployeePass123!';
GO

-- Switch to Employee database
USE EMS_EmployeeDb;
GO

-- Create user and grant permissions
CREATE USER employee_user FOR LOGIN employee_user;
GO
ALTER ROLE db_owner ADD MEMBER employee_user;
GO

-- Repeat for other services...
EXIT
```

Then update connection strings:
```yaml
employee-service:
  environment:
    - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EMS_EmployeeDb;User Id=employee_user;Password=EmployeePass123!;TrustServerCertificate=True
```

---

## Part 2: How to Scale Your Application

### Understanding Scaling

**Vertical Scaling (Scale Up)**: Add more resources to existing containers
**Horizontal Scaling (Scale Out)**: Add more container instances

### Option 1: Scale Individual Services (Horizontal Scaling)

#### Using Docker Compose

```cmd
# Scale Employee Service to 3 instances
docker-compose up -d --scale employee-service=3

# Scale multiple services
docker-compose up -d --scale employee-service=3 --scale department-service=2
```

**Problem**: Port conflicts! All instances try to use the same port.

**Solution**: Remove fixed ports and use a load balancer.

#### Step-by-Step: Proper Horizontal Scaling

1. **Create new docker-compose file for scaling** (`docker-compose.scale.yml`):

```yaml
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: ems-sqlserver
    environment:
      - ACCEPT_EULA=Y
      - MSSQL_SA_PASSWORD=Your_password123
    ports:
      - "1433:1433"
    volumes:
      - ems-sqldata:/var/opt/mssql
    healthcheck:
      test: [ "CMD", "/opt/mssql-tools18/bin/sqlcmd", "-U", "sa", "-P", "Your_password123", "-C", "-Q", "SELECT 1" ]
      interval: 10s
      timeout: 5s
      retries: 5

  rabbitmq:
    image: rabbitmq:3.12-management
    container_name: ems-rabbitmq
    ports:
      - "5672:5672"
      - "15672:15672"
    environment:
      - RABBITMQ_DEFAULT_USER=guest
      - RABBITMQ_DEFAULT_PASS=guest

  # Remove container_name and fixed ports for scalable services
  employee-service:
    build:
      context: .
      dockerfile: Services/EmployeeService/EMS.EmployeeService.API/Dockerfile
    # No container_name - Docker will auto-generate
    # No ports - will be accessed through load balancer
    environment:
      - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EMS_EmployeeDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True
      - RabbitMQ__Host=rabbitmq
    depends_on:
      sqlserver:
        condition: service_healthy
      rabbitmq:
        condition: service_started

  department-service:
    build:
      context: .
      dockerfile: Services/DepartmentService/EMS.DepartmentService.API/Dockerfile
    environment:
      - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EMS_DepartmentDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True
      - RabbitMQ__Host=rabbitmq
    depends_on:
      sqlserver:
        condition: service_healthy
      rabbitmq:
        condition: service_started

  # Add Nginx as Load Balancer
  nginx:
    image: nginx:alpine
    container_name: ems-loadbalancer
    ports:
      - "80:80"
      - "5001:5001"
      - "5002:5002"
    volumes:
      - ./nginx.conf:/etc/nginx/nginx.conf:ro
    depends_on:
      - employee-service
      - department-service

volumes:
  ems-sqldata:
```

2. **Create Nginx configuration** (`nginx.conf`):

```nginx
events {
    worker_connections 1024;
}

http {
    # Employee Service Load Balancer
    upstream employee_backend {
        least_conn;  # Load balancing method
        server employee-service:8080;
        # Docker Compose will resolve to all instances
    }

    # Department Service Load Balancer
    upstream department_backend {
        least_conn;
        server department-service:8080;
    }

    # Employee Service Proxy
    server {
        listen 5001;
        
        location / {
            proxy_pass http://employee_backend;
            proxy_set_header Host $host;
            proxy_set_header X-Real-IP $remote_addr;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        }
    }

    # Department Service Proxy
    server {
        listen 5002;
        
        location / {
            proxy_pass http://department_backend;
            proxy_set_header Host $host;
            proxy_set_header X-Real-IP $remote_addr;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        }
    }
}
```

3. **Scale services**:

```cmd
# Start with 3 employee service instances
docker-compose -f docker-compose.scale.yml up -d --scale employee-service=3 --scale department-service=2

# Check running instances
docker-compose -f docker-compose.scale.yml ps
```

4. **Test load balancing**:
```cmd
# All requests go through Nginx on port 5001
curl http://localhost:5001/swagger/index.html
```

### Option 2: Using Docker Swarm (Production-Ready)

Docker Swarm provides built-in orchestration and scaling.

#### Initialize Swarm

```cmd
# Initialize Swarm mode
docker swarm init
```

#### Create Stack File (`docker-stack.yml`)

```yaml
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - MSSQL_SA_PASSWORD=Your_password123
    ports:
      - "1433:1433"
    volumes:
      - ems-sqldata:/var/opt/mssql
    deploy:
      replicas: 1
      placement:
        constraints:
          - node.role == manager

  employee-service:
    image: ems-employee-service:latest
    environment:
      - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EMS_EmployeeDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True
    deploy:
      replicas: 3  # Run 3 instances
      update_config:
        parallelism: 1
        delay: 10s
      restart_policy:
        condition: on-failure
    ports:
      - "5001:8080"

  department-service:
    image: ems-department-service:latest
    environment:
      - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EMS_DepartmentDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True
    deploy:
      replicas: 2  # Run 2 instances
      restart_policy:
        condition: on-failure
    ports:
      - "5002:8080"

volumes:
  ems-sqldata:
```

#### Deploy Stack

```cmd
# Build images first
docker-compose build

# Tag images
docker tag ems-employee-service ems-employee-service:latest
docker tag ems-department-service ems-department-service:latest

# Deploy stack
docker stack deploy -c docker-stack.yml ems

# View services
docker stack services ems

# View running containers
docker stack ps ems

# Scale a service
docker service scale ems_employee-service=5

# Remove stack
docker stack rm ems
```

### Option 3: Using Kubernetes (Enterprise-Level)

For large-scale production deployments.

#### Create Kubernetes Deployment (`k8s-employee-deployment.yml`)

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: employee-service
spec:
  replicas: 3  # Number of instances
  selector:
    matchLabels:
      app: employee-service
  template:
    metadata:
      labels:
        app: employee-service
    spec:
      containers:
      - name: employee-service
        image: ems-employee-service:latest
        ports:
        - containerPort: 8080
        env:
        - name: ConnectionStrings__DefaultConnection
          value: "Server=sqlserver,1433;Database=EMS_EmployeeDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True"
---
apiVersion: v1
kind: Service
metadata:
  name: employee-service
spec:
  type: LoadBalancer
  ports:
  - port: 5001
    targetPort: 8080
  selector:
    app: employee-service
```

#### Deploy to Kubernetes

```cmd
# Apply deployment
kubectl apply -f k8s-employee-deployment.yml

# Scale deployment
kubectl scale deployment employee-service --replicas=5

# View pods
kubectl get pods

# View services
kubectl get services
```

### Option 4: Vertical Scaling (Increase Resources)

#### Limit and Reserve Resources in Docker Compose

```yaml
employee-service:
  build:
    context: .
    dockerfile: Services/EmployeeService/EMS.EmployeeService.API/Dockerfile
  deploy:
    resources:
      limits:
        cpus: '2.0'      # Max 2 CPU cores
        memory: 2G       # Max 2GB RAM
      reservations:
        cpus: '0.5'      # Reserve 0.5 CPU cores
        memory: 512M     # Reserve 512MB RAM
```

### Scaling Best Practices

#### 1. Database Scaling Considerations

**Problem**: All services share one SQL Server instance.

**Solutions**:

**Option A: Read Replicas**
```yaml
sqlserver-primary:
  image: mcr.microsoft.com/mssql/server:2022-latest
  # Primary for writes

sqlserver-replica:
  image: mcr.microsoft.com/mssql/server:2022-latest
  # Replica for reads
```

**Option B: Separate Database Servers per Service**
```yaml
employee-db:
  image: mcr.microsoft.com/mssql/server:2022-latest
  environment:
    - MSSQL_SA_PASSWORD=EmployeeDbPass123

department-db:
  image: mcr.microsoft.com/mssql/server:2022-latest
  environment:
    - MSSQL_SA_PASSWORD=DepartmentDbPass123
```

**Option C: Use Managed Database (Azure SQL, AWS RDS)**
- Better for production
- Automatic scaling
- Built-in backups

#### 2. Caching Layer (Reduce Database Load)

Add Redis for caching:

```yaml
redis:
  image: redis:alpine
  ports:
    - "6379:6379"

employee-service:
  environment:
    - Redis__ConnectionString=redis:6379
```

#### 3. API Gateway (Single Entry Point)

Use Ocelot or YARP for API Gateway:

```yaml
api-gateway:
  build: ./ApiGateway
  ports:
    - "80:80"
  environment:
    - EmployeeService=http://employee-service:8080
    - DepartmentService=http://department-service:8080
```

### Monitoring Scaled Applications

#### Add Prometheus and Grafana

```yaml
prometheus:
  image: prom/prometheus
  ports:
    - "9090:9090"
  volumes:
    - ./prometheus.yml:/etc/prometheus/prometheus.yml

grafana:
  image: grafana/grafana
  ports:
    - "3000:3000"
  environment:
    - GF_SECURITY_ADMIN_PASSWORD=admin
```

### Quick Scaling Commands Reference

```cmd
# Scale single service to 3 instances
docker-compose up -d --scale employee-service=3

# Scale multiple services
docker-compose up -d --scale employee-service=3 --scale department-service=2 --scale attendance-service=2

# View scaled instances
docker-compose ps

# View logs from all instances
docker-compose logs -f employee-service

# Stop scaled services
docker-compose down
```

### When to Scale What?

| Scenario | Scale This | How |
|----------|-----------|-----|
| High employee API traffic | Employee Service | Horizontal (3-5 instances) |
| Complex payroll calculations | Payroll Service | Vertical (more CPU/RAM) |
| Many concurrent users | All services + Add load balancer | Horizontal |
| Database slow | Add read replicas or cache | Redis + DB replicas |
| Need high availability | All services | Horizontal (min 2 instances) |

### Cost-Effective Scaling Strategy

1. **Start Small**: 1 instance per service
2. **Monitor**: Add Prometheus/Grafana
3. **Identify Bottlenecks**: Which service is slow?
4. **Scale Specific Service**: Only scale what needs it
5. **Add Caching**: Redis for frequently accessed data
6. **Database Optimization**: Indexes, query optimization
7. **Scale Database Last**: Most expensive to scale

### Production Deployment Checklist

- [ ] Change default passwords
- [ ] Use environment-specific config files
- [ ] Add HTTPS/SSL certificates
- [ ] Implement API authentication (JWT)
- [ ] Add rate limiting
- [ ] Set up monitoring (Prometheus/Grafana)
- [ ] Configure log aggregation (ELK stack)
- [ ] Set up automated backups
- [ ] Implement health checks
- [ ] Use managed database service
- [ ] Set up CI/CD pipeline
- [ ] Configure auto-scaling rules
- [ ] Add API Gateway
- [ ] Implement circuit breakers
- [ ] Set up disaster recovery plan

## Summary

### SQL Server Password:
- **Configured in**: `docker-compose.yml` → `MSSQL_SA_PASSWORD` environment variable
- **Default user**: `sa` (System Administrator)
- **Your current password**: `Your_password123`
- **Change it**: Edit docker-compose.yml before first run, or use ALTER LOGIN command

### Scaling:
- **Simple scaling**: `docker-compose up -d --scale employee-service=3`
- **With load balancer**: Add Nginx + remove fixed ports
- **Production**: Use Docker Swarm or Kubernetes
- **Best practice**: Scale horizontally (more instances) + Add caching + Optimize database
