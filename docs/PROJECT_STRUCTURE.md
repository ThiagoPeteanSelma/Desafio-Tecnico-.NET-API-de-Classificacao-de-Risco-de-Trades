# Project Structure & Setup

## Complete Directory Tree

```
Desafio-Tecnico-.NET-API-de-Classificacao-de-Risco-de-Trades/
│
├── src/                                    # Source code
│   │
│   ├── TradeRiskAPI.Domain/               # Domain layer (entities, enums)
│   │   ├── TradeRiskAPI.Domain.csproj
│   │   ├── Entities/
│   │   │   ├── Trade.cs                   # Trade entity
│   │   │   └── RiskSummary.cs             # Risk statistics
│   │   └── Enums/
│   │       ├── RiskCategory.cs            # LOWRISK, MEDIUMRISK, HIGHRISK
│   │       └── ClientSector.cs            # Public, Private
│   │
│   ├── TradeRiskAPI.Application/          # Application layer (business logic)
│   │   ├── TradeRiskAPI.Application.csproj
│   │   ├── Interfaces/
│   │   │   └── ITradeClassificationService.cs
│   │   ├── Services/
│   │   │   └── TradeClassificationService.cs
│   │   └── DTOs/
│   │       └── ClassificationResult.cs
│   │
│   └── TradeRiskAPI.Web/                  # Web/API layer (REST endpoints)
│       ├── TradeRiskAPI.Web.csproj
│       ├── Controllers/
│       │   └── TradesController.cs        # API endpoints
│       ├── Program.cs                     # Startup configuration
│       ├── appsettings.json
│       └── appsettings.Development.json
│
├── tests/                                  # Test projects
│   └── TradeRiskAPI.Tests/
│       ├── TradeRiskAPI.Tests.csproj
│       ├── TradeClassificationServiceTests.cs       # 25+ unit tests
│       └── TradeRiskApiIntegrationTests.cs          # 10+ integration tests
│
├── docs/                                   # Documentation
│   ├── prompt.md                          # Technical requirements
│   ├── DEVELOPMENT.md                     # Detailed development guide
│   ├── API_TESTING.md                     # Testing examples
│   └── PROJECT_STRUCTURE.md               # This file
│
├── Dockerfile                             # Docker image definition
├── docker-compose.yml                     # Multi-container configuration
├── TradeRiskAPI.sln                       # Visual Studio solution
├── README.md                              # Main documentation
├── TODO.md                                # Task tracking
└── .gitignore                             # Git ignore rules
```

---

## File Descriptions

### Source Code Structure

#### Domain Layer (`src/TradeRiskAPI.Domain/`)

| File | Purpose |
|------|---------|
| `Entities/Trade.cs` | Represents a trade with value and client sector |
| `Entities/RiskSummary.cs` | Statistical summary (count, total, top client) |
| `Enums/RiskCategory.cs` | Risk categories: LOWRISK, MEDIUMRISK, HIGHRISK |
| `Enums/ClientSector.cs` | Client sector types: Public, Private |

**Key Points:**
- No external dependencies
- Pure business entities
- Strongly typed enumerations
- XML documentation for all members

#### Application Layer (`src/TradeRiskAPI.Application/`)

| File | Purpose |
|------|---------|
| `Interfaces/ITradeClassificationService.cs` | Service contract |
| `Services/TradeClassificationService.cs` | Core classification logic (200+ lines) |
| `DTOs/ClassificationResult.cs` | Response data transfer object |

**Key Points:**
- Implements business rules
- Single-pass O(n) algorithm
- Performance optimized for 100k trades
- Comprehensive logging
- Input validation

#### Web/API Layer (`src/TradeRiskAPI.Web/`)

| File | Purpose |
|------|---------|
| `Controllers/TradesController.cs` | REST API endpoints (3 endpoints) |
| `Program.cs` | Startup and DI configuration |
| `appsettings.json` | Production configuration |
| `appsettings.Development.json` | Development configuration |

**Endpoints:**
- `POST /api/trades/classify` - Basic classification
- `POST /api/trades/classify-with-analysis` - With statistics
- `GET /api/trades/health` - Health check

### Test Files (`tests/TradeRiskAPI.Tests/`)

| File | Tests | Coverage |
|------|-------|----------|
| `TradeClassificationServiceTests.cs` | 25+ unit tests | Business logic |
| `TradeRiskApiIntegrationTests.cs` | 10+ integration tests | API endpoints |

**Test Categories:**
- ✅ Positive cases
- ✅ Negative cases
- ✅ Edge cases
- ✅ Performance tests
- ✅ Error handling

### Documentation Files

| File | Purpose |
|------|---------|
| `README.md` | Overview and quick start guide |
| `DEVELOPMENT.md` | Detailed development guide (500+ lines) |
| `API_TESTING.md` | Testing examples and load testing |
| `TODO.md` | Task tracking and status |
| `docs/prompt.md` | Original requirements |

### Docker Files

| File | Purpose |
|------|---------|
| `Dockerfile` | Multi-stage build for production |
| `docker-compose.yml` | Development environment setup |

---

## Setup Instructions

### Prerequisites

```bash
# Check .NET SDK version
dotnet --version
# Output: 8.0.x or higher

# Check Git
git --version

# Optional: Docker
docker --version
docker-compose --version
```

### Initial Setup

#### Step 1: Clone Repository

```bash
git clone https://github.com/ThiagoPeteanSelma/Desafio-Tecnico-.NET-API-de-Classificacao-de-Risco-de-Trades.git
cd Desafio-Tecnico-.NET-API-de-Classificacao-de-Risco-de-Trades
```

#### Step 2: Restore Dependencies

```bash
dotnet restore
```

This restores NuGet packages for all three projects:
- TradeRiskAPI.Domain
- TradeRiskAPI.Application
- TradeRiskAPI.Web
- TradeRiskAPI.Tests

#### Step 3: Build Solution

```bash
dotnet build
```

Builds all projects in Release configuration.

#### Step 4: Run Tests

```bash
dotnet test
```

Executes all unit and integration tests (35+ test cases).

#### Step 5: Run API

```bash
dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj
```

API will be available at:
- HTTP: `http://localhost:7000`
- HTTPS: `https://localhost:7001`
- Swagger UI: `http://localhost:7000`

---

## Project Dependencies

### NuGet Packages

#### TradeRiskAPI.Web

```xml
<PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="8.0.0" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.4.10" />
<PackageReference Include="Serilog.AspNetCore" Version="8.0.1" />
```

#### TradeRiskAPI.Application

```xml
<PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="8.0.1" />
```

#### TradeRiskAPI.Tests

```xml
<PackageReference Include="xunit" Version="2.6.3" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.5.3" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.2" />
<PackageReference Include="Moq" Version="4.20.70" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
```

### Framework

- **.NET 8.0** - Latest LTS release
- Targets `net8.0` across all projects

---

## Code Metrics

### Lines of Code

| Component | LOC | Purpose |
|-----------|-----|---------|
| Domain | ~50 | Entities and enums |
| Application Service | ~200 | Core classification logic |
| Web Controller | ~150 | API endpoints |
| Unit Tests | ~400 | Business logic tests |
| Integration Tests | ~300 | API endpoint tests |
| **Total** | **~1,100** | Production-ready code |

### Test Coverage

- **Unit Tests:** 25 test cases
- **Integration Tests:** 10 test cases
- **Edge Cases:** Boundary values, large datasets
- **Error Scenarios:** Validation, invalid input
- **Performance:** 100k trade processing

### Documentation

- **README:** 400+ lines
- **DEVELOPMENT:** 500+ lines
- **API_TESTING:** 300+ lines
- **Total:** 1,200+ lines

---

## Configuration Management

### Environment Variables

```bash
ASPNETCORE_ENVIRONMENT=Development      # Development or Production
ASPNETCORE_URLS=http://+:80            # Server URLs
```

### Configuration Files

#### appsettings.json (Production)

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

#### appsettings.Development.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## Build & Publish

### Build Release Configuration

```bash
dotnet build -c Release
```

### Publish Application

```bash
dotnet publish -c Release -o ./publish
```

### Create Docker Image

```bash
docker build -t trade-risk-api:1.0 .
docker tag trade-risk-api:1.0 trade-risk-api:latest
```

---

## Development Workflow

### Using Visual Studio 2022

1. **Open Solution**
   - File → Open → TradeRiskAPI.sln

2. **Build**
   - Build → Build Solution (Ctrl+Shift+B)

3. **Run**
   - Debug → Start Debugging (F5)
   - Set `TradeRiskAPI.Web` as startup project

4. **Test**
   - Test → Run All Tests (Ctrl+R, A)
   - View results in Test Explorer

### Using VS Code

1. **Open Workspace**
   ```bash
   code .
   ```

2. **Install Extensions**
   - C# (by Microsoft)
   - REST Client

3. **Build & Test**
   - Press Ctrl+Shift+` for terminal
   - `dotnet build`
   - `dotnet test`

4. **Run**
   - `dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj`

### Using Command Line

```bash
# Restore
dotnet restore

# Build
dotnet build

# Test
dotnet test

# Run
dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj

# Publish
dotnet publish -c Release
```

---

## Continuous Integration

### GitHub Actions Example

```yaml
name: Build and Test

on: [push, pull_request]

jobs:
  build:
    runs-on: ubuntu-latest
    
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      
      - name: Restore
        run: dotnet restore
      
      - name: Build
        run: dotnet build -c Release
      
      - name: Test
        run: dotnet test --no-build -c Release
      
      - name: Publish
        run: dotnet publish -c Release -o ./publish
```

---

## Troubleshooting

### Build Issues

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build

# Or remove lock files
rm -r .vs
rm -r bin
rm -r obj
dotnet build
```

### Test Issues

```bash
# Run with verbose output
dotnet test --verbosity diagnostic

# Run specific test
dotnet test --filter "TestClassName=TradeClassificationServiceTests"
```

### Runtime Issues

```bash
# Check available ports
netstat -ano | findstr :7000

# Kill process using port
taskkill /PID <PID> /F

# Restart API
dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj
```

---

## Performance Profiling

### Using dotnet-trace

```bash
# Install
dotnet tool install -g dotnet-trace

# Collect trace
dotnet-trace collect --processid <PID>

# Analyze
```

### Using dotnet-dump

```bash
# Collect memory dump
dotnet-dump collect --processid <PID>
```

---

## Deployment Checklist

- [ ] All tests passing
- [ ] Build succeeds in Release configuration
- [ ] Documentation updated
- [ ] Docker image built and tested
- [ ] Environment variables configured
- [ ] Logging configured for production
- [ ] Security review completed
- [ ] Performance benchmarks verified
- [ ] Health check endpoint working
- [ ] Swagger/OpenAPI documentation available

---

## Project Maintenance

### Update Dependencies

```bash
# List outdated packages
dotnet outdated

# Update specific package
dotnet package update <PackageName>

# Update all packages
dotnet package update
```

### Security Updates

```bash
# Check for vulnerabilities
dotnet package search --query security

# Update vulnerable packages
dotnet outdated --format json | jq '.[] | select(.new_version != null)'
```

---

**Last Updated:** December 3, 2024  
**Version:** 1.0.0  
**Status:** ✅ Complete

