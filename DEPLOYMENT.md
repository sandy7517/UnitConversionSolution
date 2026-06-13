# Deployment Guide

This guide provides step-by-step instructions for deploying the Unit Conversion API to various environments.

## Table of Contents

1. [Local Development Deployment](#local-development-deployment)
2. [Docker Deployment](#docker-deployment)
3. [Azure App Service Deployment](#azure-app-service-deployment)
4. [Kubernetes Deployment](#kubernetes-deployment)
5. [IIS Deployment](#iis-deployment)
6. [Environment Configuration](#environment-configuration)

---

## Local Development Deployment

### Prerequisites
- .NET 8 SDK installed
- Visual Studio 2022 or VS Code

### Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd UnitConversionApi
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   cd UnitConversion.Api
   dotnet run
   ```

5. **Access the API**
   - Swagger UI: `https://localhost:5001`
   - API Endpoint: `https://localhost:5001/api/conversions`

---

## Docker Deployment

### Prerequisites
- Docker Desktop installed
- Docker Compose (included with Docker Desktop)

### Option 1: Using Docker Compose (Recommended)

1. **Build and run the container**
   ```bash
   docker-compose up -d --build
   ```

2. **View logs**
   ```bash
   docker-compose logs -f
   ```

3. **Access the API**
   - API Endpoint: `http://localhost:8080/api/conversions`
   - Health Check: `http://localhost:8080/api/conversions/health`

4. **Stop the container**
   ```bash
   docker-compose down
   ```

### Option 2: Using Docker CLI

1. **Build the image**
   ```bash
   docker build -t unitconversion-api:latest .
   ```

2. **Run the container**
   ```bash
   docker run -d \
     --name unitconversion-api \
     -p 8080:8080 \
     -e ASPNETCORE_ENVIRONMENT=Production \
     unitconversion-api:latest
   ```

3. **View logs**
   ```bash
   docker logs -f unitconversion-api
   ```

4. **Stop the container**
   ```bash
   docker stop unitconversion-api
   docker rm unitconversion-api
   ```

### Docker Hub Deployment

1. **Tag the image**
   ```bash
   docker tag unitconversion-api:latest yourusername/unitconversion-api:latest
   docker tag unitconversion-api:latest yourusername/unitconversion-api:1.0.0
   ```

2. **Push to Docker Hub**
   ```bash
   docker login
   docker push yourusername/unitconversion-api:latest
   docker push yourusername/unitconversion-api:1.0.0
   ```

3. **Pull and run on any server**
   ```bash
   docker pull yourusername/unitconversion-api:latest
   docker run -d -p 8080:8080 yourusername/unitconversion-api:latest
   ```

---

## Azure App Service Deployment

### Prerequisites
- Azure account
- Azure CLI installed

### Option 1: Using Azure Portal

1. **Create App Service**
   - Navigate to Azure Portal
   - Create a new App Service
   - Runtime: .NET 8
   - Operating System: Linux or Windows
   - Region: Choose closest to your users

2. **Configure Application Settings**
   - Go to Configuration
   - Add application settings:
     ```
     ASPNETCORE_ENVIRONMENT = Production
     ```

3. **Deploy using Visual Studio**
   - Right-click on `UnitConversion.Api` project
   - Select "Publish"
   - Choose "Azure"
   - Select your App Service
   - Click "Publish"

### Option 2: Using Azure CLI

1. **Login to Azure**
   ```bash
   az login
   ```

2. **Create Resource Group**
   ```bash
   az group create --name UnitConversionRG --location eastus
   ```

3. **Create App Service Plan**
   ```bash
   az appservice plan create \
     --name UnitConversionPlan \
     --resource-group UnitConversionRG \
     --sku B1 \
     --is-linux
   ```

4. **Create Web App**
   ```bash
   az webapp create \
     --resource-group UnitConversionRG \
     --plan UnitConversionPlan \
     --name unitconversion-api \
     --runtime "DOTNETCORE:8.0"
   ```

5. **Deploy the application**
   ```bash
   cd UnitConversion.Api
   dotnet publish -c Release -o ./publish
   cd publish
   zip -r ../app.zip .
   cd ..

   az webapp deployment source config-zip \
     --resource-group UnitConversionRG \
     --name unitconversion-api \
     --src app.zip
   ```

6. **Access the API**
   - URL: `https://unitconversion-api.azurewebsites.net`

### Option 3: Using Azure Container Registry + App Service

1. **Create Azure Container Registry**
   ```bash
   az acr create \
     --resource-group UnitConversionRG \
     --name unitconversionacr \
     --sku Basic
   ```

2. **Build and push Docker image**
   ```bash
   az acr build \
     --registry unitconversionacr \
     --image unitconversion-api:latest \
     --file Dockerfile .
   ```

3. **Create App Service from container**
   ```bash
   az webapp create \
     --resource-group UnitConversionRG \
     --plan UnitConversionPlan \
     --name unitconversion-api \
     --deployment-container-image-name unitconversionacr.azurecr.io/unitconversion-api:latest
   ```

---

## Kubernetes Deployment

### Prerequisites
- Kubernetes cluster (AKS, EKS, GKE, or local Minikube)
- kubectl installed
- Docker image pushed to a registry

### Create Kubernetes Manifests

1. **Create namespace**
   ```yaml
   # namespace.yaml
   apiVersion: v1
   kind: Namespace
   metadata:
     name: unitconversion
   ```

2. **Create deployment**
   ```yaml
   # deployment.yaml
   apiVersion: apps/v1
   kind: Deployment
   metadata:
     name: unitconversion-api
     namespace: unitconversion
   spec:
     replicas: 3
     selector:
       matchLabels:
         app: unitconversion-api
     template:
       metadata:
         labels:
           app: unitconversion-api
       spec:
         containers:
         - name: api
           image: yourusername/unitconversion-api:latest
           ports:
           - containerPort: 8080
           env:
           - name: ASPNETCORE_ENVIRONMENT
             value: "Production"
           resources:
             requests:
               memory: "128Mi"
               cpu: "100m"
             limits:
               memory: "256Mi"
               cpu: "500m"
           livenessProbe:
             httpGet:
               path: /api/conversions/health
               port: 8080
             initialDelaySeconds: 15
             periodSeconds: 20
           readinessProbe:
             httpGet:
               path: /api/conversions/health
               port: 8080
             initialDelaySeconds: 5
             periodSeconds: 10
   ```

3. **Create service**
   ```yaml
   # service.yaml
   apiVersion: v1
   kind: Service
   metadata:
     name: unitconversion-api-service
     namespace: unitconversion
   spec:
     type: LoadBalancer
     selector:
       app: unitconversion-api
     ports:
     - protocol: TCP
       port: 80
       targetPort: 8080
   ```

4. **Create ingress (optional)**
   ```yaml
   # ingress.yaml
   apiVersion: networking.k8s.io/v1
   kind: Ingress
   metadata:
     name: unitconversion-api-ingress
     namespace: unitconversion
     annotations:
       nginx.ingress.kubernetes.io/rewrite-target: /
   spec:
     rules:
     - host: api.unitconversion.com
       http:
         paths:
         - path: /
           pathType: Prefix
           backend:
             service:
               name: unitconversion-api-service
               port:
                 number: 80
   ```

### Deploy to Kubernetes

```bash
# Apply all manifests
kubectl apply -f namespace.yaml
kubectl apply -f deployment.yaml
kubectl apply -f service.yaml
kubectl apply -f ingress.yaml

# Check deployment status
kubectl get deployments -n unitconversion
kubectl get pods -n unitconversion
kubectl get services -n unitconversion

# View logs
kubectl logs -f deployment/unitconversion-api -n unitconversion

# Scale deployment
kubectl scale deployment unitconversion-api --replicas=5 -n unitconversion
```

---

## IIS Deployment

### Prerequisites
- Windows Server with IIS installed
- .NET 8 Hosting Bundle installed

### Steps

1. **Install .NET 8 Hosting Bundle**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Install the ASP.NET Core Runtime & Hosting Bundle

2. **Publish the application**
   ```bash
   dotnet publish -c Release -o C:\inetpub\UnitConversionApi
   ```

3. **Create IIS Site**
   - Open IIS Manager
   - Right-click "Sites" ? "Add Website"
   - Site name: `UnitConversionApi`
   - Physical path: `C:\inetpub\UnitConversionApi`
   - Binding: HTTP, Port 80 (or HTTPS, Port 443 with SSL certificate)

4. **Configure Application Pool**
   - No Managed Code (use .NET Core)
   - Identity: ApplicationPoolIdentity or custom account

5. **Set Permissions**
   - Grant IIS_IUSRS read access to the application folder

6. **Configure Environment**
   - Edit `web.config` if needed
   - Or set environment variables in IIS

7. **Test the deployment**
   - Navigate to `http://localhost/api/conversions/health`

---

## Environment Configuration

### Development Environment

**appsettings.Development.json**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Production Environment

**appsettings.Production.json**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Error",
      "UnitConversion": "Information"
    }
  },
  "AllowedHosts": "api.yourcompany.com"
}
```

### Environment Variables

Set these in your deployment environment:

```bash
# Required
ASPNETCORE_ENVIRONMENT=Production

# Optional
ASPNETCORE_URLS=http://+:8080
ASPNETCORE_HTTPS_PORT=8081

# Logging (for cloud environments)
APPLICATIONINSIGHTS_CONNECTION_STRING=<your-connection-string>
```

---

## SSL/TLS Configuration

### Development (Self-Signed Certificate)

```bash
dotnet dev-certs https --trust
```

### Production (Let's Encrypt with Nginx)

1. **Install Certbot**
   ```bash
   sudo apt-get install certbot python3-certbot-nginx
   ```

2. **Obtain Certificate**
   ```bash
   sudo certbot --nginx -d api.yourcompany.com
   ```

3. **Auto-renewal**
   ```bash
   sudo certbot renew --dry-run
   ```

### Production (Azure App Service)

- Azure provides free SSL certificates
- Go to App Service ? TLS/SSL settings ? Private Key Certificates
- Upload or create a free App Service Managed Certificate

---

## Health Checks & Monitoring

### Health Check Endpoint

```
GET /api/conversions/health
```

**Response**:
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-15T10:30:00.000Z",
  "version": "1.0.0"
}
```

### Monitoring Setup

**Azure Application Insights**:
1. Add NuGet package: `Microsoft.ApplicationInsights.AspNetCore`
2. Add to `Program.cs`: `builder.Services.AddApplicationInsightsTelemetry();`
3. Configure connection string in environment variables

**Prometheus + Grafana** (Kubernetes):
1. Install Prometheus operator
2. Add ServiceMonitor for the API
3. Configure Grafana dashboards

---

## Scaling Considerations

### Horizontal Scaling
- **Docker**: Use Docker Swarm or Kubernetes
- **Azure**: Scale out in App Service settings
- **Load Balancer**: Nginx, HAProxy, or cloud load balancers

### Vertical Scaling
- Increase CPU/Memory in container settings
- Upgrade App Service Plan tier
- Increase Kubernetes resource limits

---

## Rollback Strategy

### Docker
```bash
# Tag previous version
docker tag unitconversion-api:latest unitconversion-api:rollback

# Deploy specific version
docker-compose down
docker-compose up -d unitconversion-api:v1.0.0
```

### Azure App Service
- Use deployment slots
- Swap slots for instant rollback

### Kubernetes
```bash
# Rollback to previous revision
kubectl rollout undo deployment/unitconversion-api -n unitconversion

# Rollback to specific revision
kubectl rollout undo deployment/unitconversion-api --to-revision=2 -n unitconversion
```

---

## Troubleshooting

### Common Issues

1. **Port already in use**
   ```bash
   # Change port in docker-compose.yml or appsettings.json
   ```

2. **Container health check failing**
   ```bash
   docker logs <container-id>
   # Check if app is listening on correct port
   ```

3. **502 Bad Gateway (IIS)**
   - Ensure .NET 8 Hosting Bundle is installed
   - Check application pool is running
   - Verify web.config is correct

4. **Connection refused**
   - Check firewall rules
   - Verify port is exposed
   - Check security group rules (cloud)

---

## Security Checklist

- [ ] HTTPS enabled
- [ ] Environment variables secured (not in source control)
- [ ] API authentication implemented (if required)
- [ ] Rate limiting configured
- [ ] CORS properly configured
- [ ] Error messages don't leak sensitive information
- [ ] Health check endpoint doesn't expose sensitive data
- [ ] Docker container runs as non-root user
- [ ] Dependencies are up to date
- [ ] Security headers configured (HSTS, CSP, etc.)

---

## Performance Tuning

### .NET Runtime
```bash
# Set in environment or Dockerfile
ENV DOTNET_EnableDiagnostics=0
ENV DOTNET_TieredPGO=1
ENV DOTNET_ReadyToRun=1
```

### Docker
```dockerfile
# Use Alpine for smaller image size
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
```

### Kubernetes
```yaml
# Add horizontal pod autoscaler
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: unitconversion-api-hpa
spec:
  scaleTargetRef:
    apiVersion: apps/v1
    kind: Deployment
    name: unitconversion-api
  minReplicas: 2
  maxReplicas: 10
  metrics:
  - type: Resource
    resource:
      name: cpu
      target:
        type: Utilization
        averageUtilization: 70
```

---

## Backup & Disaster Recovery

### Stateless Application
- No database = minimal backup needed
- Container images versioned in registry
- Configuration in environment variables or config management

### Future (With Database)
- Regular database backups
- Replication to multiple regions
- Point-in-time recovery
- Disaster recovery plan documented

---

## Support

For deployment assistance, contact the DevOps team or refer to the main README.md file.
