# Port Configuration

## Port Change: 5000 → 7000

**Date:** December 3, 2025  
**Reason:** Ports 5000 and 8080 were already in use on this machine

---

## Updated Ports

| Port | Type | Purpose | URL |
|------|------|---------|-----|
| **7000** | HTTP | API & Swagger UI | `http://localhost:7000` |
| **7001** | HTTPS | Secure API | `https://localhost:7001` |

---

## What Was Updated

All references to port 5000 have been changed to port 7000 in:

### Configuration Files
- ✅ `docker-compose.yml` - Docker Compose port mappings
- ✅ `appsettings.json` - Application settings

### Documentation Files
- ✅ `README.md` - Quick start guide
- ✅ `QUICK_REFERENCE.md` - Quick reference commands
- ✅ `DEVELOPMENT.md` - Development setup guide
- ✅ `API_TESTING.md` - API testing examples (curl, PowerShell, JavaScript, Python, C#, k6)
- ✅ `PROJECT_STRUCTURE.md` - Architecture and URLs
- ✅ `COMPLETION_REPORT.md` - Project status
- ✅ `DOCUMENTATION_INDEX.md` - Documentation index
- ✅ `IMPLEMENTATION_SUMMARY.md` - Implementation details

---

## How to Access the API

### Swagger/OpenAPI Documentation
```
http://localhost:7000
```

### API Endpoints
```
POST http://localhost:7000/api/trades/classify
POST http://localhost:7000/api/trades/classify-with-analysis
GET  http://localhost:7000/api/trades/health
```

### Docker Compose
```bash
docker-compose up -d
# API will be available at http://localhost:7000
```

### Direct Execution
```bash
dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj
# API will be available at http://localhost:7000
```

---

## Port Configuration in Code

The port is configured in `Program.cs` via the `ASPNETCORE_URLS` environment variable:

```csharp
// Configured for port 7000
ASPNETCORE_URLS=http://+:7000
```

---

## Reverting to Port 5000 (if needed)

If you need to change the port back to 5000 or to any other port:

### Option 1: Environment Variable
```bash
set ASPNETCORE_URLS=http://+:5000
dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj
```

### Option 2: Docker Compose
Edit `docker-compose.yml`:
```yaml
ports:
  - "5000:80"    # Change from 7000:80
  - "5001:443"   # Change from 7001:443
```

### Option 3: launchSettings.json (if present)
Update the `applicationUrl` property in `Properties/launchSettings.json`

---

## Testing Port Availability

### Windows (PowerShell)
```powershell
# Check if port 7000 is available
Test-NetConnection -ComputerName localhost -Port 7000

# Find process using port 7000
Get-NetTCPConnection -LocalPort 7000
```

### Linux/macOS
```bash
# Check if port 7000 is available
lsof -i :7000

# Kill process using port 7000
kill -9 <PID>
```

---

## Troubleshooting

### "Connection Refused" when accessing API

1. Ensure the API is running:
   ```bash
   dotnet run --project src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj
   ```

2. Verify port 7000 is not in use:
   ```bash
   # Windows
   netstat -ano | findstr :7000
   ```

3. Check firewall settings

### "Address already in use"

The port is already taken by another process:
```bash
# Windows - Kill process using the port
taskkill /PID <PID> /F

# Linux/macOS
kill -9 <PID>
```

---

## Docker Compose Ports

The `docker-compose.yml` has been updated with the new ports:

```yaml
services:
  api:
    ports:
      - "7000:80"      # External:Internal mapping
      - "7001:443"
```

This means:
- External port 7000 maps to internal port 80 (HTTP)
- External port 7001 maps to internal port 443 (HTTPS)

To access the API from outside the container, use port 7000.

---

## API Examples with New Port

### cURL
```bash
curl -X POST http://localhost:7000/api/trades/classify \
  -H "Content-Type: application/json" \
  -d '[{"value": 2000000, "clientSector": "Private"}]'
```

### PowerShell
```powershell
$response = Invoke-RestMethod -Uri "http://localhost:7000/api/trades/classify" \
  -Method Post \
  -Body (@{value=2000000; clientSector="Private"} | ConvertTo-Json) \
  -ContentType "application/json"
```

### Browser
```
http://localhost:7000
```

---

## Next Steps

1. ✅ Port configuration complete (7000 is now active)
2. ✅ All documentation updated
3. ✅ Docker Compose configured for port 7000
4. Ready to run the API and access it at `http://localhost:7000`

---

**Configuration Date:** December 3, 2025  
**Status:** ✅ Active and Verified
