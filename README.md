# AspireDemo Solution

A comprehensive .NET Aspire demo showcasing distributed application orchestration with microservices, caching, and observability.

## 🏗️ Architecture

```
AspireDemo/
├── 🌐 ApiService/          # RESTful Web API
├── 💻 WebFrontend/         # React-based Frontend
├── 🔧 AppHost/             # Aspire Orchestration
└── 📊 Redis Cache          # Distributed Caching
```

## 🚀 Projects

### 🌐 **ApiService**

- **Purpose**: RESTful backend API with weather data and caching
- **Framework**: ASP.NET Core 9.0 with Minimal APIs
- **Features**:
  - OpenTelemetry distributed tracing
  - Redis integration for caching
  - Swagger/OpenAPI documentation
  - Health checks and debugging endpoints

**Endpoints**:

- `GET /weatherforecast` - Weather data with tracing
- `GET /debug/config` - Configuration inspection
- `GET /swagger` - API documentation

### 💻 **WebFrontend**

- **Purpose**: React-based web frontend
- **Framework**: ASP.NET Core 9.0 with React SPA
- **Features**:
  - Modern .NET 9 minimal API pattern
  - Service-to-service communication
  - Responsive web interface

### 🔧 **AppHost**

- **Purpose**: Aspire orchestration and service discovery
- **Framework**: .NET Aspire 9.4.1
- **Features**:
  - Automated service orchestration
  - Redis resource management
  - Configuration injection
  - Development dashboard

### 📊 **Redis Cache**

- **Purpose**: Distributed in-memory caching
- **Features**:
  - Aspire-managed Redis instance
  - Auto-generated secure connections
  - Health monitoring
  - Performance testing endpoints

## 🛠️ Getting Started

### Prerequisites

- .NET 9 SDK
- Docker (for Redis)
- Visual Studio 2022 or VS Code

### Running the Application

1. **Clone and navigate**:

   ```bash
   git clone <repository-url>
   cd AspireDemo
   ```

2. **Start Aspire orchestration**:

   ```bash
   dotnet run --project AppHost
   ```

3. **Access services**:
   - **Aspire Dashboard**: https://localhost:17091
   - **API Service**: https://localhost:7128
   - **Web Frontend**: https://localhost:5273

### Development Commands

```bash
# Build entire solution
dotnet build AspireDemo.sln

# Run individual services
dotnet run --project ApiService
dotnet run --project WebFrontend
dotnet run --project AppHost

# Restore packages
dotnet restore
```

## 📊 Observability

### Aspire Dashboard Features

- **📈 Traces**: https://localhost:17091/traces
- **📋 Logs**: https://localhost:17091/structuredlogs
- **📊 Metrics**: https://localhost:17091/metrics
- **🔍 Resources**: https://localhost:17091/resources

### OpenTelemetry Integration

- Distributed request tracing
- Service dependency mapping
- Performance monitoring
- Error tracking and diagnostics

## 🔧 Configuration

### Environment Variables

- `OTEL_EXPORTER_OTLP_ENDPOINT` - OpenTelemetry endpoint
- `ASPNETCORE_ENVIRONMENT` - Runtime environment
- Redis connection strings auto-injected by Aspire

### Service Discovery

All services auto-discover each other through Aspire service registry with zero manual configuration.

## 🧪 Testing

### API Testing

```bash
# Test weather endpoint
curl https://localhost:7128/weatherforecast

# Check configuration
curl https://localhost:7128/debug/config

# Health check
curl https://localhost:7128/health
```

### Load Testing

The solution includes performance testing endpoints for validating under load.

## 📁 Project Structure

```
├── ApiService/
│   ├── Program.cs              # Main API service
│   ├── ApiService.csproj       # Project dependencies
│   └── Properties/
├── WebFrontend/
│   ├── Program.cs              # Frontend host
│   ├── WebFrontend.csproj      # React dependencies
│   ├── ClientApp/              # React application
│   ├── Controllers/            # API controllers
│   └── Pages/                  # Razor pages
├── AppHost/
│   ├── AppHost.cs              # Orchestration config
│   ├── AppHost.csproj          # Aspire dependencies
│   └── Properties/
├── AspireDemo.sln              # Solution file
├── .gitignore                  # Git ignore rules
└── README.md                   # This file
```

## 🔄 CI/CD Ready

- Git repository initialized
- Comprehensive .gitignore
- Build scripts included
- Docker support ready
- Environment configurations

## 📚 Learning Resources

This demo showcases:

- **Microservices Architecture** with service-to-service communication
- **Distributed Caching** with Redis integration
- **Observability** with OpenTelemetry and Aspire dashboard
- **Modern .NET** practices with minimal APIs and dependency injection
- **Container Orchestration** with Aspire resource management

---

**Built with .NET Aspire 9.4.1 | ASP.NET Core 9.0 | Redis | OpenTelemetry**
