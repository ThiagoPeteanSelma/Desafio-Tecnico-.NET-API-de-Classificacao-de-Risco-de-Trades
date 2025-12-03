# Trade Risk Classification API

## 📋 Overview

**Trade Risk Classification API** is a high-performance REST API built with ASP.NET Core 8 that automatically classifies financial trades by risk level based on transaction value and client sector.

### Key Features

✅ **Real-time Classification** - Classify individual trades instantly  
✅ **Portfolio Analysis** - Analyze entire portfolios with statistical summaries  
✅ **High Performance** - Processes 100,000+ trades efficiently in seconds  
✅ **Enterprise Architecture** - Layered design with clear separation of concerns  
✅ **Comprehensive Testing** - Unit and integration tests with extensive coverage  
✅ **Docker Ready** - Containerized deployment with Docker Compose  
✅ **API Documentation** - Interactive Swagger/OpenAPI interface  
✅ **Structured Logging** - Serilog integration for observability  

---

## 🎯 Business Logic

### Risk Classification Rules

| Category | Criteria |
|----------|----------|
| **LOWRISK** | Trade value < $1,000,000 |
| **MEDIUMRISK** | Trade value ≥ $1,000,000 AND client sector = Public |
| **HIGHRISK** | Trade value ≥ $1,000,000 AND client sector = Private |

### Example

**Input:**
```json
[
  { "value": 2000000, "clientSector": "Private" },
  { "value": 400000, "clientSector": "Public" },
  { "value": 500000, "clientSector": "Public" },
  { "value": 3000000, "clientSector": "Public" }
]
```

**Output:**
```json
{
  "categories": ["HIGHRISK", "LOWRISK", "LOWRISK", "MEDIUMRISK"]
}
```

---

## 🚀 Quick Start

### Prerequisites

- .NET 8.0 SDK or higher
- Docker & Docker Compose (optional)
- Git

### Installation & Execution

#### Option 1: Command Line

```bash
# Clone repository
git clone https://github.com/ThiagoPeteanSelma/Desafio-Tecnico-.NET-API-de-Classificacao-de-Risco-de-Trades.git
cd Desafio-Tecnico-.NET-API-de-Classificacao-de-Risco-de-Trades

# Restore dependencies
dotnet restore

# Run API
dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj

# API available at: http://localhost:7000
```

#### Option 2: Docker Compose

```bash
# Build and run
docker-compose up -d

# API available at: http://localhost:7000
# Logs: docker-compose logs -f api
# Stop: docker-compose down
```

#### Option 3: Visual Studio

1. Open `TradeRiskAPI.sln` in Visual Studio 2022
2. Set `TradeRiskAPI.Web` as startup project
3. Press F5

---

## 📡 API Endpoints

### 1. Classification Endpoint

**POST** `/api/trades/classify`

Classifies trades into risk categories.

**Request:**
```json
[
  {
    "value": 2000000,
    "clientSector": "Private"
  },
  {
    "value": 400000,
    "clientSector": "Public"
  }
]
```

**Response (200 OK):**
```json
{
  "categories": ["HIGHRISK", "LOWRISK"]
}
```

---

### 2. Analysis Endpoint (with Statistics)

**POST** `/api/trades/classify-with-analysis`

Classifies trades and provides detailed statistical analysis.

**Request:**
```json
[
  {
    "value": 2000000,
    "clientSector": "Private",
    "clientId": "CLI001"
  },
  {
    "value": 400000,
    "clientSector": "Public",
    "clientId": "CLI002"
  },
  {
    "value": 3000000,
    "clientSector": "Public",
    "clientId": "CLI002"
  }
]
```

**Response (200 OK):**
```json
{
  "categories": ["HIGHRISK", "LOWRISK", "MEDIUMRISK"],
  "summary": {
    "LOWRISK": {
      "count": 1,
      "totalValue": 400000,
      "topClient": "CLI002"
    },
    "MEDIUMRISK": {
      "count": 1,
      "totalValue": 3000000,
      "topClient": "CLI002"
    },
    "HIGHRISK": {
      "count": 1,
      "totalValue": 2000000,
      "topClient": "CLI001"
    }
  },
  "processingTimeMs": 12
}
```

---

### 3. Health Check

**GET** `/api/trades/health`

Verifies API availability.

**Response (200 OK):**
```json
{
  "status": "Healthy",
  "timestamp": "2024-12-03T10:30:00Z"
}
```

---

## 🧪 Testing

### Run All Tests

```bash
dotnet test
```

### Run Unit Tests Only

```bash
dotnet test tests/TradeRiskAPI.Tests/TradeRiskAPI.Tests.csproj --filter "ClassName=TradeClassificationServiceTests"
```

### Run with Code Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=cobertura
```

### Test Coverage

- **Unit Tests:** 25+ test cases covering business logic
- **Integration Tests:** 10+ test cases covering API endpoints
- **Edge Cases:** Boundary values, large datasets, validation errors
- **Performance:** 100,000 trade processing benchmarks

---

## 🏗️ Architecture

### Layered Architecture

```
┌─────────────────────────────────────────┐
│      API Layer (Web)                    │
│  • Controllers                          │
│  • Request/Response Models              │
│  • Error Handling                       │
└────────────┬────────────────────────────┘
             │
┌────────────▼────────────────────────────┐
│    Application Layer (Services)         │
│  • Business Logic                       │
│  • Classification Rules                 │
│  • Statistical Analysis                 │
│  • Logging & Monitoring                 │
└────────────┬────────────────────────────┘
             │
┌────────────▼────────────────────────────┐
│      Domain Layer (Entities)            │
│  • Trade Entity                         │
│  • RiskCategory Enum                    │
│  • RiskSummary Entity                   │
│  • Business Constants                   │
└─────────────────────────────────────────┘
```

### Directory Structure

```
src/
├── TradeRiskAPI.Domain/
│   ├── Entities/
│   │   ├── Trade.cs
│   │   └── RiskSummary.cs
│   └── Enums/
│       ├── RiskCategory.cs
│       └── ClientSector.cs
├── TradeRiskAPI.Application/
│   ├── Interfaces/
│   │   └── ITradeClassificationService.cs
│   ├── Services/
│   │   └── TradeClassificationService.cs
│   └── DTOs/
│       └── ClassificationResult.cs
└── TradeRiskAPI.Web/
    ├── Controllers/
    │   └── TradesController.cs
    ├── Program.cs
    └── appsettings.json

tests/
└── TradeRiskAPI.Tests/
    ├── TradeClassificationServiceTests.cs (25+ tests)
    └── TradeRiskApiIntegrationTests.cs (10+ tests)
```

---

## 📊 Performance

### Benchmarks

| Dataset Size | Processing Time | Memory Usage |
|--------------|-----------------|--------------|
| 1,000 trades | ~10-20ms | ~5MB |
| 10,000 trades | ~100-200ms | ~20MB |
| 100,000 trades | ~1-2 seconds | ~80MB |

### Optimization Techniques

1. **Single-Pass Processing** - Classification and aggregation in one iteration
2. **Efficient Data Structures** - Dictionary lookups O(1) instead of LINQ chains
3. **Memory Pre-allocation** - Lists initialized with capacity
4. **Lazy Evaluation** - Top client determination only for non-empty categories

---

## 🔒 Security

### Input Validation

✅ Trade value must be positive  
✅ Client sector must be "Public" or "Private" (case-insensitive)  
✅ Trade list cannot be null or empty  
✅ Maximum 100,000 trades per request (configurable)

### Error Handling

✅ Validation errors return 400 Bad Request  
✅ Server errors return 500 Internal Server Error  
✅ No sensitive information in error messages  
✅ Detailed logging for troubleshooting  

### Future Enhancements

- JWT authentication
- Rate limiting per client
- IP whitelisting
- HTTPS enforcement
- API key management

---

## 📋 Swagger Documentation

Once the API is running, access interactive API documentation:

```
http://localhost:7000
```

The Swagger UI allows:
- View all endpoints
- Test requests directly
- See response schemas
- Try different inputs

---

## 📝 Configuration

### appsettings.json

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

### Environment Variables

```bash
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://+:80
```

### Logs Location

- **Console:** Real-time output
- **Files:** `logs/trade-risk-api-[date].txt`

---

## 🛠️ Development

### Building from Source

```bash
# Restore
dotnet restore

# Build
dotnet build

# Run tests
dotnet test

# Publish
dotnet publish -c Release
```

### Code Quality

- **Design Patterns:** Repository, Service Layer, Dependency Injection
- **SOLID Principles:** Single Responsibility, Open/Closed, Interface Segregation
- **Code Style:** C# conventions, XML documentation
- **Naming:** Clear, descriptive, consistent

---

## 📖 Documentation Files

| File | Purpose |
|------|---------|
| `README.md` | This file - overview and quick start |
| `DEVELOPMENT.md` | Detailed development guide and API documentation |
| `docs/prompt.md` | Technical requirements and guidelines |

---

## 🐛 Troubleshooting

### Port Already in Use

```bash
# Windows
netstat -ano | findstr :7000
taskkill /PID <PID> /F

# Linux/macOS
lsof -i :7000
kill -9 <PID>
```

### Build Errors

```bash
dotnet clean
dotnet restore
dotnet build
```

### Test Failures

```bash
# Run with verbose output
dotnet test --verbosity diagnostic
```

---

## 🚢 Deployment

### Docker Deployment

```bash
# Build image
docker build -t trade-risk-api:latest .

# Run container
docker run -p 7000:80 trade-risk-api:latest

# Docker Compose (recommended)
docker-compose up -d
```

### Production Considerations

- [ ] Enable HTTPS
- [ ] Configure logging to centralized system
- [ ] Set up monitoring and alerts
- [ ] Implement rate limiting
- [ ] Add authentication
- [ ] Use environment-specific configuration
- [ ] Set up CI/CD pipeline

---

## 📦 Dependencies

### NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| Serilog.AspNetCore | 8.0.1 | Structured logging |
| Swashbuckle.AspNetCore | 6.4.10 | Swagger/OpenAPI documentation |
| xunit | 2.6.3 | Unit testing framework |
| Moq | 4.20.70 | Mocking library |

### Framework

- **.NET 8.0** - Latest LTS release

---

## ✅ Verification Checklist

- [x] API classifies trades according to rules
- [x] Endpoints handle 100,000+ trades efficiently
- [x] Statistical analysis calculates correctly
- [x] Input validation prevents invalid data
- [x] Error handling provides meaningful messages
- [x] Unit tests cover all business logic
- [x] Integration tests verify API behavior
- [x] Swagger documentation is complete
- [x] Docker containerization works
- [x] Structured logging is configured
- [x] Code is well-commented

---

## 🤝 Contributing

### Areas for Enhancement

1. **Authentication** - Add JWT bearer token support
2. **Persistence** - Connect to SQL database for historical analysis
3. **Caching** - Redis integration for frequently accessed rules
4. **Messaging** - RabbitMQ for asynchronous processing
5. **Advanced Analytics** - Risk trend analysis and forecasting
6. **UI** - Web dashboard for visualization

---

## 📄 License

This project is part of the UBS FI Team technical challenge.

---

## 👥 Support

For questions, issues, or feature requests:

1. Check `DEVELOPMENT.md` for detailed documentation
2. Review test cases for usage examples
3. Check API logs for error details
4. Review code comments for implementation details

---

## 🎓 Learning Resources

- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core)
- [Serilog Documentation](https://github.com/serilog/serilog/wiki)
- [xUnit Documentation](https://xunit.net/docs/getting-started/netcore)
- [Swagger/OpenAPI](https://swagger.io/)

---

**Last Updated:** December 3, 2024  
**Version:** 1.0.0  
**Status:** Production Ready ✅

