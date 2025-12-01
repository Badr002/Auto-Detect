# Deployment Guide

## Prerequisites

- Docker and Docker Compose installed
- .NET 8.0 SDK
- SQL Server 2019+ (or Azure SQL)
- Node.js 18+

## Deployment Environments

### Development
```bash
# Local development with watch mode
dotnet run --project Backend/ApiGateway

# Angular dev server
cd Frontend/AngularDashboard
npm start
```

### Staging
```bash
# Build Docker images
docker-compose build

# Run services
docker-compose up
```

### Production
```bash
# Build production images
docker build -f Backend/ApiGateway/Dockerfile -t autodetect-api:latest .

# Push to registry
docker push your-registry/autodetect-api:latest

# Deploy to Kubernetes or container service
kubectl apply -f k8s/deployment.yaml
```

## Database Deployment

### SQL Server Setup

1. **Create Database**
```sql
CREATE DATABASE AutoDetectDB;
USE AutoDetectDB;
```

2. **Run Schema**
```bash
cd Backend/ApiGateway
dotnet ef database update
```

3. **Backup**
```bash
# Full backup
BACKUP DATABASE AutoDetectDB 
TO DISK = 'D:\Backups\AutoDetectDB_Full.bak';

# Transaction log backup
BACKUP LOG AutoDetectDB 
TO DISK = 'D:\Backups\AutoDetectDB_Log.trn';
```

### Azure SQL Database

1. Create Azure SQL Database instance
2. Update connection string:
```json
{
  "ConnectionStrings": {
    "AutoDetectConnection": "Server=tcp:your-server.database.windows.net,1433;Initial Catalog=AutoDetectDB;Persist Security Info=False;User ID=sqladmin;Password=YourPassword;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  }
}
```

## Docker Deployment

### Build Images
```bash
# Build all services
docker-compose build

# Build specific service
docker build -f Backend/ApiGateway/Dockerfile -t autodetect-api:1.0.0 .
```

### Run Containers
```bash
# Start services
docker-compose up -d

# View logs
docker-compose logs -f api-gateway

# Stop services
docker-compose down
```

### Registry Deployment
```bash
# Tag image
docker tag autodetect-api:latest myregistry.azurecr.io/autodetect-api:1.0.0

# Push to registry
docker push myregistry.azurecr.io/autodetect-api:1.0.0

# Pull from registry
docker pull myregistry.azurecr.io/autodetect-api:1.0.0
```

## Configuration Management

### Environment Variables
```bash
# Create .env file
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080
ConnectionStrings__AutoDetectConnection=Server=db-server;Database=AutoDetectDB;...
JWT_SECRET_KEY=your-secret-key
OPENAI_API_KEY=sk-your-api-key
```

### Configuration Files
```bash
# Create appsettings.Production.json
cp Backend/ApiGateway/appsettings.json Backend/ApiGateway/appsettings.Production.json
# Edit with production values
```

## Application Server Setup

### IIS Deployment (.NET Framework)
1. Install IIS
2. Install .NET Hosting Bundle
3. Create IIS Application Pool (.NET CLR)
4. Create Website and configure
5. Set up SSL certificate
6. Configure web.config

### Kestrel Server (ASP.NET Core)
1. Create systemd service (Linux):
```ini
[Unit]
Description=Auto-Detect API Gateway
After=network.target

[Service]
Type=notify
User=www-data
WorkingDirectory=/var/www/autodetect
ExecStart=/usr/bin/dotnet /var/www/autodetect/AutoDetect.ApiGateway.dll
Restart=always

[Install]
WantedBy=multi-user.target
```

2. Enable and start service:
```bash
sudo systemctl enable autodetect-api
sudo systemctl start autodetect-api
```

## Reverse Proxy Setup (Nginx)

```nginx
upstream autodetect_api {
    server localhost:5000;
}

server {
    listen 80;
    server_name api.autodetect.com;
    
    # Redirect to HTTPS
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl;
    server_name api.autodetect.com;
    
    ssl_certificate /etc/ssl/certs/autodetect.crt;
    ssl_certificate_key /etc/ssl/private/autodetect.key;
    
    location / {
        proxy_pass http://autodetect_api;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

## Monitoring & Logging

### Application Insights (Azure)
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Prometheus Metrics
```bash
# Add Prometheus exporter
dotnet add package OpenTelemetry.Exporter.Prometheus
```

### Log Aggregation
- ELK Stack (Elasticsearch, Logstash, Kibana)
- Azure Log Analytics
- Splunk
- Datadog

## Health Checks

```csharp
// Add health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AutoDetectDbContext>()
    .AddCheck("API", () => HealthCheckResult.Healthy());

// Map endpoint
app.MapHealthChecks("/health");
```

## Scaling

### Horizontal Scaling
```bash
# Run multiple instances
docker run -d -p 5000:8080 autodetect-api
docker run -d -p 5001:8080 autodetect-api
docker run -d -p 5002:8080 autodetect-api

# Use load balancer (nginx/HAProxy)
```

### Load Balancing
```nginx
upstream backend {
    server api1.local:5000 weight=5;
    server api2.local:5000 weight=3;
    server api3.local:5000 weight=2;
}
```

## Backup & Recovery

### Backup Strategy
1. **Daily Backups** - Full database backup
2. **Hourly Logs** - Transaction log backups
3. **Weekly Archive** - Off-site storage
4. **Monthly Test** - Recovery drills

### Restore Process
```sql
-- Restore from backup
RESTORE DATABASE AutoDetectDB 
FROM DISK = 'D:\Backups\AutoDetectDB_Full.bak' 
WITH REPLACE;

-- Restore logs if needed
RESTORE LOG AutoDetectDB 
FROM DISK = 'D:\Backups\AutoDetectDB_Log.trn';
```

## Troubleshooting

### Connection Issues
```bash
# Test connectivity
telnet db-server 1433
sqlcmd -S db-server -U sa -P password

# Check logs
docker logs api-gateway
```

### Performance Issues
```bash
# Monitor resources
docker stats

# Check database query performance
SELECT * FROM sys.dm_exec_query_stats
```

### Container Restart
```bash
# View restart history
docker ps -a

# Check restart policy
docker inspect container-name | grep RestartPolicy

# Set restart policy
docker update --restart unless-stopped container-name
```

## Security Deployment

- [ ] HTTPS enabled
- [ ] Database encrypted
- [ ] Secrets in Azure Key Vault
- [ ] Network policies configured
- [ ] Firewall rules set
- [ ] VPN access only
- [ ] Regular security updates

## Post-Deployment

1. Run smoke tests
2. Monitor application metrics
3. Verify backups
4. Document deployment
5. Notify stakeholders
6. Schedule post-deployment review
