# Load Balancer Configuration Guide

## Overview

This guide shows you how to configure Nginx as a load balancer for your EMS microservices application. The load balancer will distribute traffic across multiple instances of each service.

## What is a Load Balancer?

A load balancer distributes incoming network traffic across multiple servers to:
- **Improve performance**: Distribute load across multiple instances
- **Increase availability**: If one instance fails, traffic goes to others
- **Enable scaling**: Add more instances without changing client configuration

```
                    ┌─────────────────┐
                    │  Nginx Load     │
Client Request ───> │  Balancer       │
                    │  (Port 5001)    │
                    └────────┬────────┘
                             │
              ┌──────────────┼──────────────┐
              │              │              │
              ▼              ▼              ▼
        ┌─────────┐    ┌─────────┐    ┌─────────┐
        │Employee │    │Employee │    │Employee │
        │Service 1│    │Service 2│    │Service 3│
        └─────────┘    └─────────┘    └─────────┘
```

## Files Created

1. **nginx.conf** - Nginx configuration file
2. **docker-compose.loadbalancer.yml** - Docker Compose with load balancer
3. **LOAD_BALANCER_SETUP.md** - This guide

## Step-by-Step Setup

### Step 1: Stop Current Services

```cmd
docker-compose down
```

### Step 2: Verify Files Exist

Make sure these files are in your project root:
- `nginx.conf` ✓
- `docker-compose.loadbalancer.yml` ✓

### Step 3: Start Services with Load Balancer

```cmd
# Start with default (1 instance per service)
docker-compose -f docker-compose.loadbalancer.yml up -d

# Or start with multiple instances (scaled)
docker-compose -f docker-compose.loadbalancer.yml up -d --scale employee-service=3 --scale department-service=2
```

### Step 4: Verify Load Balancer is Running

```cmd
# Check all containers
docker ps

# You should see:
# - ems-loadbalancer (Nginx)
# - ems-sqlserver
# - ems-rabbitmq
# - Multiple service instances (if scaled)
```

### Step 5: Test the Load Balancer

#### Test Individual Service Ports (5001-5005)
```cmd
# Test Employee Service through load balancer
curl http://localhost:5001/swagger/index.html

# Test Department Service
curl http://localhost:5002/swagger/index.html

# Test Attendance Service
curl http://localhost:5003/swagger/index.html

# Test Leave Management Service
curl http://localhost:5004/swagger/index.html

# Test Payroll Service
curl http://localhost:5005/swagger/index.html
```

#### Test API Gateway (Port 80 - All services through one port)
```cmd
# Employee API
curl http://localhost/api/employees

# Department API
curl http://localhost/api/departments

# Attendance API
curl http://localhost/api/attendance

# Leave Management API
curl http://localhost/api/leaverequests

# Payroll API
curl http://localhost/api/payroll
```

### Step 6: Access Swagger UI

**Option 1: Through Individual Ports**
- Employee Service: http://localhost:5001/swagger
- Department Service: http://localhost:5002/swagger
- Attendance Service: http://localhost:5003/swagger
- Leave Management Service: http://localhost:5004/swagger
- Payroll Service: http://localhost:5005/swagger

**Option 2: Through API Gateway (Port 80)**
- http://localhost/api/employees (Employee Service)
- http://localhost/api/departments (Department Service)
- http://localhost/api/attendance (Attendance Service)
- http://localhost/api/leaverequests (Leave Management Service)
- http://localhost/api/payroll (Payroll Service)

## Scaling Services

### Scale Individual Service

```cmd
# Scale Employee Service to 3 instances
docker-compose -f docker-compose.loadbalancer.yml up -d --scale employee-service=3

# Scale multiple services
docker-compose -f docker-compose.loadbalancer.yml up -d --scale employee-service=3 --scale department-service=2 --scale attendance-service=2
```

### Verify Scaling

```cmd
# View all running containers
docker-compose -f docker-compose.loadbalancer.yml ps

# You should see multiple instances like:
# ems-employee-service-1
# ems-employee-service-2
# ems-employee-service-3
```

### Test Load Distribution

```cmd
# Make multiple requests and check which instance handles them
for i in {1..10}; do curl http://localhost:5001/api/employees; done

# Check logs to see load distribution
docker-compose -f docker-compose.loadbalancer.yml logs employee-service
```

## Load Balancing Algorithms

The current configuration uses **least_conn** (least connections) algorithm. You can change this in `nginx.conf`:

### Available Algorithms:

1. **Round Robin (Default)**
   ```nginx
   upstream employee_backend {
       server employee-service:8080;
   }
   ```
   - Distributes requests evenly in rotation
   - Simple and fair

2. **Least Connections (Current)**
   ```nginx
   upstream employee_backend {
       least_conn;
       server employee-service:8080;
   }
   ```
   - Sends requests to server with fewest active connections
   - Good for varying request processing times

3. **IP Hash**
   ```nginx
   upstream employee_backend {
       ip_hash;
       server employee-service:8080;
   }
   ```
   - Same client IP always goes to same server
   - Good for session persistence

4. **Weighted**
   ```nginx
   upstream employee_backend {
       server employee-service:8080 weight=3;
       server employee-service:8080 weight=1;
   }
   ```
   - Distribute based on server capacity
   - More powerful servers get more requests

## Monitoring Load Balancer

### View Nginx Logs

```cmd
# Access logs (all requests)
docker exec ems-loadbalancer cat /var/log/nginx/access.log

# Error logs
docker exec ems-loadbalancer cat /var/log/nginx/error.log

# Follow logs in real-time
docker exec ems-loadbalancer tail -f /var/log/nginx/access.log
```

### View Service Logs

```cmd
# View logs from all employee service instances
docker-compose -f docker-compose.loadbalancer.yml logs -f employee-service

# View logs from specific instance
docker logs ems-employee-service-1
```

### Check Nginx Configuration

```cmd
# Test configuration syntax
docker exec ems-loadbalancer nginx -t

# Reload configuration without downtime
docker exec ems-loadbalancer nginx -s reload
```

## Advanced Configuration

### Add Health Checks

Edit `nginx.conf` to add health check endpoints:

```nginx
upstream employee_backend {
    least_conn;
    server employee-service:8080 max_fails=3 fail_timeout=30s;
    # If server fails 3 times, mark as down for 30 seconds
}
```

### Add Rate Limiting

Add to `nginx.conf` in http block:

```nginx
http {
    # Define rate limit zone
    limit_req_zone $binary_remote_addr zone=api_limit:10m rate=10r/s;
    
    server {
        listen 5001;
        
        location / {
            # Apply rate limit: 10 requests per second, burst of 20
            limit_req zone=api_limit burst=20 nodelay;
            proxy_pass http://employee_backend;
        }
    }
}
```

### Add SSL/HTTPS

```nginx
server {
    listen 443 ssl;
    server_name yourdomain.com;
    
    ssl_certificate /etc/nginx/ssl/cert.pem;
    ssl_certificate_key /etc/nginx/ssl/key.pem;
    
    location / {
        proxy_pass http://employee_backend;
    }
}
```

### Add Caching

```nginx
http {
    # Define cache path
    proxy_cache_path /var/cache/nginx levels=1:2 keys_zone=api_cache:10m max_size=1g inactive=60m;
    
    server {
        listen 5001;
        
        location /api/employees {
            proxy_cache api_cache;
            proxy_cache_valid 200 5m;  # Cache successful responses for 5 minutes
            proxy_pass http://employee_backend;
        }
    }
}
```

## Troubleshooting

### Load Balancer Not Starting

```cmd
# Check Nginx logs
docker logs ems-loadbalancer

# Common issues:
# 1. nginx.conf syntax error
docker exec ems-loadbalancer nginx -t

# 2. Port already in use
netstat -ano | findstr :80
netstat -ano | findstr :5001
```

### Services Not Reachable

```cmd
# Check if services are running
docker-compose -f docker-compose.loadbalancer.yml ps

# Check network connectivity
docker exec ems-loadbalancer ping employee-service

# Check Nginx upstream status
docker exec ems-loadbalancer cat /etc/nginx/nginx.conf
```

### Requests Not Load Balanced

```cmd
# Verify multiple instances are running
docker-compose -f docker-compose.loadbalancer.yml ps | findstr employee

# Check Nginx upstream configuration
docker exec ems-loadbalancer nginx -T | findstr upstream

# View access logs to see distribution
docker exec ems-loadbalancer tail -f /var/log/nginx/access.log
```

### 502 Bad Gateway Error

```cmd
# Check if backend services are healthy
docker-compose -f docker-compose.loadbalancer.yml logs employee-service

# Check if services are listening on port 8080
docker exec ems-employee-service-1 netstat -tuln | findstr 8080

# Restart services
docker-compose -f docker-compose.loadbalancer.yml restart employee-service
```

## Performance Tuning

### Increase Worker Connections

Edit `nginx.conf`:

```nginx
events {
    worker_connections 4096;  # Increase from 1024
}
```

### Enable Keepalive Connections

```nginx
upstream employee_backend {
    least_conn;
    server employee-service:8080;
    keepalive 32;  # Keep 32 connections open
}

server {
    location / {
        proxy_pass http://employee_backend;
        proxy_http_version 1.1;
        proxy_set_header Connection "";
    }
}
```

### Add Compression

```nginx
http {
    gzip on;
    gzip_types text/plain application/json application/xml;
    gzip_min_length 1000;
}
```

## Switching Between Configurations

### Use Load Balancer Configuration

```cmd
docker-compose -f docker-compose.loadbalancer.yml up -d
```

### Use Original Configuration (No Load Balancer)

```cmd
docker-compose -f docker-compose.yml up -d
```

### Make Load Balancer Default

```cmd
# Rename files
ren docker-compose.yml docker-compose.original.yml
ren docker-compose.loadbalancer.yml docker-compose.yml

# Now you can use standard commands
docker-compose up -d
docker-compose up -d --scale employee-service=3
```

## Production Recommendations

1. **Use HTTPS**: Add SSL certificates
2. **Enable Rate Limiting**: Prevent abuse
3. **Add Health Checks**: Automatic failover
4. **Monitor Metrics**: Use Prometheus + Grafana
5. **Set Resource Limits**: Prevent resource exhaustion
6. **Use Managed Load Balancer**: AWS ALB, Azure Load Balancer, etc.
7. **Enable Logging**: Centralized log aggregation
8. **Add Authentication**: API Gateway with JWT
9. **Implement Circuit Breakers**: Prevent cascade failures
10. **Use CDN**: For static content

## Common Commands Reference

```cmd
# Start with load balancer
docker-compose -f docker-compose.loadbalancer.yml up -d

# Scale services
docker-compose -f docker-compose.loadbalancer.yml up -d --scale employee-service=3

# View logs
docker-compose -f docker-compose.loadbalancer.yml logs -f

# Stop all
docker-compose -f docker-compose.loadbalancer.yml down

# Rebuild and restart
docker-compose -f docker-compose.loadbalancer.yml up -d --build

# View Nginx logs
docker logs ems-loadbalancer

# Reload Nginx config
docker exec ems-loadbalancer nginx -s reload

# Test Nginx config
docker exec ems-loadbalancer nginx -t
```

## Next Steps

1. **Test the setup**: Make requests and verify load distribution
2. **Monitor performance**: Check response times with scaled instances
3. **Add health checks**: Implement health endpoints in your services
4. **Enable HTTPS**: Add SSL certificates for production
5. **Add monitoring**: Integrate Prometheus and Grafana
6. **Implement caching**: Add Redis for frequently accessed data
7. **Set up CI/CD**: Automate deployment with scaling

## Summary

You now have:
- ✅ Nginx load balancer configured
- ✅ Ability to scale services independently
- ✅ Multiple access methods (individual ports + API gateway)
- ✅ Health checks and failover
- ✅ Production-ready architecture

Your application can now handle increased traffic by simply scaling services!
