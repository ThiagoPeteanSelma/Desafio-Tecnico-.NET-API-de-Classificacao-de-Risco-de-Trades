# Trade Risk Classification API - Development

This is the development configuration that enables detailed logging and supports debugging.

## Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 / VS Code with C# extension
- (Optional) Docker and Docker Compose

## Getting Started

### Option 1: Run from Command Line

```bash
# Restore dependencies
dotnet restore

# Run the API
dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj

# The API will be available at:
# - http://localhost:7000 (HTTP)
# - https://localhost:7001 (HTTPS)
# - Swagger UI: http://localhost:7000
```

### Option 2: Run in Visual Studio

1. Open `TradeRiskAPI.sln` in Visual Studio 2022
2. Set `TradeRiskAPI.Web` as the startup project
3. Press F5 or click Debug > Start Debugging

### Option 3: Run with Docker

```bash
# Build and run using Docker Compose
docker-compose up -d

# View logs
docker-compose logs -f api

# Stop the service
docker-compose down
```

## Testing

### Run Unit Tests

```bash
dotnet test tests/TradeRiskAPI.Tests/TradeRiskAPI.Tests.csproj
```

### Run Specific Test Class

```bash
dotnet test tests/TradeRiskAPI.Tests/TradeRiskAPI.Tests.csproj --filter "ClassName=TradeClassificationServiceTests"
```

### Run with Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=cobertura
```

## API Documentation

### Swagger/OpenAPI

Once the API is running, visit: **http://localhost:7000**

The Swagger UI provides interactive documentation and a sandbox for testing endpoints.

### Endpoints

#### 1. Classify Trades

**Endpoint:** `POST /api/trades/classify`

**Description:** Classifies trades based on risk criteria.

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

**Error Response (400 Bad Request):**
```json
{
  "error": "Trade value must be positive"
}
```

---

#### 2. Classify Trades with Analysis

**Endpoint:** `POST /api/trades/classify-with-analysis`

**Description:** Classifies trades and returns comprehensive statistical analysis.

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
  }
]
```

**Response (200 OK):**
```json
{
  "categories": ["HIGHRISK", "LOWRISK"],
  "summary": {
    "LOWRISK": {
      "count": 1,
      "totalValue": 400000,
      "topClient": "CLI002"
    },
    "MEDIUMRISK": {
      "count": 0,
      "totalValue": 0,
      "topClient": null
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

#### 3. Health Check

**Endpoint:** `GET /api/trades/health`

**Response (200 OK):**
```json
{
  "status": "Healthy",
  "timestamp": "2024-12-03T10:30:00Z"
}
```

## Logging

### Configuration

Logs are configured in `appsettings.json` and `appsettings.Development.json`.

### Log Output

- **Console:** All logs are output to the console for development visibility
- **File:** Logs are also written to `logs/trade-risk-api-[date].txt`

### Log Levels

- `Information`: General application flow (default)
- `Debug`: Detailed diagnostic information
- `Warning`: Potentially harmful situations
- `Error`: Error conditions

### View Logs

```bash
# View file logs
tail -f logs/trade-risk-api-*.txt
```

## Project Structure

```
TradeRiskAPI/
├── src/
│   ├── TradeRiskAPI.Domain/           # Domain entities and enums
│   │   ├── Entities/                  # Trade, RiskSummary
│   │   └── Enums/                     # RiskCategory, ClientSector
│   ├── TradeRiskAPI.Application/      # Business logic and services
│   │   ├── Interfaces/                # ITradeClassificationService
│   │   ├── Services/                  # TradeClassificationService
│   │   └── DTOs/                      # ClassificationResult
│   └── TradeRiskAPI.Web/              # ASP.NET Core API
│       ├── Controllers/               # TradesController
│       ├── Program.cs                 # Startup configuration
│       └── appsettings.*.json        # Configuration files
├── tests/
│   └── TradeRiskAPI.Tests/
│       ├── TradeClassificationServiceTests.cs    # Unit tests
│       └── TradeRiskApiIntegrationTests.cs       # Integration tests
├── Dockerfile                         # Docker image definition
├── docker-compose.yml                 # Multi-container configuration
└── README.md                          # Documentation
```

## Design Decisions

### Architecture: Layered (N-Tier)

The project is organized in three layers:

1. **Domain Layer** (`TradeRiskAPI.Domain`)
   - Contains business entities and enums
   - No dependencies on other layers
   - Represents core business concepts

2. **Application Layer** (`TradeRiskAPI.Application`)
   - Implements business logic and use cases
   - Depends on Domain layer
   - Provides services for classification
   - Structured logging for observability

3. **Web/API Layer** (`TradeRiskAPI.Web`)
   - ASP.NET Core REST API
   - HTTP request/response handling
   - Depends on Application and Domain layers
   - Swagger/OpenAPI documentation

### Design Patterns Used

- **Service Layer Pattern:** `TradeClassificationService` encapsulates business logic
- **Repository Pattern Ready:** Easy to add data persistence
- **Dependency Injection:** Using ASP.NET Core built-in DI container
- **SOLID Principles:**
  - **Single Responsibility:** Each class has one reason to change
  - **Open/Closed:** Easy to extend with new classification rules
  - **Liskov Substitution:** Interfaces define contracts
  - **Interface Segregation:** Focused interfaces
  - **Dependency Inversion:** Depends on abstractions

### Performance Optimizations

1. **Single-Pass Algorithm:** Classification and aggregation in one iteration (O(n))
2. **Efficient Data Structures:** Dictionary lookups instead of LINQ chains
3. **Memory Efficiency:** Reusable list allocations
4. **Stopwatch for Timing:** Accurate performance measurement
5. **Supports 100k Trades:** Tested and optimized for large datasets

### Extensibility

To add new classification rules:

1. Modify `TradeClassificationService.ClassifySingleTrade()` method
2. Add new constants (e.g., thresholds) at the class level
3. Update tests to cover new scenarios
4. Logging automatically captures changes

Example of adding a new rule:

```csharp
// Add constant at class level
private const decimal HighRiskThreshold = 5_000_000m;

// Update classification logic
if (trade.Value >= HighRiskThreshold)
{
    return "CRITICALRISK";
}
```

## Security Considerations

### Input Validation

- Trade value must be positive
- Client sector must be "Public" or "Private" (case-insensitive)
- List cannot be null or empty

### Error Handling

- Detailed error messages for validation failures
- Generic error response for unexpected exceptions
- No stack traces exposed to clients

### Future Enhancements

- Rate limiting
- API authentication (JWT)
- HTTPS enforcement
- CORS configuration
- Input sanitization

## Performance Metrics

### Benchmark Results

- **1,000 trades:** ~10-20ms
- **10,000 trades:** ~100-200ms
- **100,000 trades:** ~1-2 seconds
- **Memory:** ~50-100MB for 100k trades

### Monitoring

Access the `/api/trades/classify-with-analysis` endpoint which returns `processingTimeMs` for each request.

## Troubleshooting

### Issue: Port Already in Use

```bash
# Windows: Find and kill process on port 7000
netstat -ano | findstr :7000
taskkill /PID <PID> /F

# Linux/macOS:
lsof -i :7000
kill -9 <PID>
```

### Issue: Build Failures

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Issue: Tests Not Running

```bash
# Ensure test project is properly referenced
dotnet test --no-build

# Run with verbose output
dotnet test --verbosity diagnostic
```

## CI/CD Pipeline (GitHub Actions)

Recommended workflow:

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
      - run: dotnet restore
      - run: dotnet build
      - run: dotnet test
```

## Dependencies

### NuGet Packages

- **Serilog.AspNetCore** (8.0.1): Structured logging
- **Swashbuckle.AspNetCore** (6.4.10): Swagger/OpenAPI
- **xunit** (2.6.3): Testing framework
- **Moq** (4.20.70): Mocking library

### Framework

- **.NET 8.0**: Latest LTS release

## License

This project is part of the UBS FI Team technical challenge.

## Contact

For questions or issues, contact the UBS FI Team development team.
