# API Testing Guide

## Using Postman to Test the API

### Import Collection

You can test the API using Postman or any HTTP client. Below are example requests.

## Endpoints Summary

| Method | Endpoint | Purpose |
|--------|----------|---------|
| POST | `/api/trades/classify` | Classify trades |
| POST | `/api/trades/classify-with-analysis` | Classify with statistics |
| GET | `/api/trades/health` | Health check |

---

## 1. Classification Endpoint

### Request

```http
POST /api/trades/classify HTTP/1.1
Host: http://localhost:7000
Content-Type: application/json

[
  {
    "value": 2000000,
    "clientSector": "Private"
  },
  {
    "value": 400000,
    "clientSector": "Public"
  },
  {
    "value": 500000,
    "clientSector": "Public"
  },
  {
    "value": 3000000,
    "clientSector": "Public"
  }
]
```

### Expected Response (200 OK)

```json
{
  "categories": [
    "HIGHRISK",
    "LOWRISK",
    "LOWRISK",
    "MEDIUMRISK"
  ]
}
```

---

## 2. Analysis Endpoint

### Request

```http
POST /api/trades/classify-with-analysis HTTP/1.1
Host: http://localhost:7000
Content-Type: application/json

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
    "value": 500000,
    "clientSector": "Public",
    "clientId": "CLI003"
  },
  {
    "value": 3000000,
    "clientSector": "Public",
    "clientId": "CLI002"
  }
]
```

### Expected Response (200 OK)

```json
{
  "categories": [
    "HIGHRISK",
    "LOWRISK",
    "LOWRISK",
    "MEDIUMRISK"
  ],
  "summary": {
    "LOWRISK": {
      "count": 2,
      "totalValue": 900000,
      "topClient": "CLI003"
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
  "processingTimeMs": 45
}
```

---

## 3. Health Check Endpoint

### Request

```http
GET /api/trades/health HTTP/1.1
Host: http://localhost:7000
```

### Expected Response (200 OK)

```json
{
  "status": "Healthy",
  "timestamp": "2024-12-03T10:30:00Z"
}
```

---

## Error Scenarios

### Empty List

**Request:**
```json
[]
```

**Response (400 Bad Request):**
```json
{
  "error": "Trades list cannot be empty"
}
```

---

### Negative Value

**Request:**
```json
[
  {
    "value": -1000,
    "clientSector": "Public"
  }
]
```

**Response (400 Bad Request):**
```json
{
  "error": "Trade value must be positive"
}
```

---

### Invalid Sector

**Request:**
```json
[
  {
    "value": 500000,
    "clientSector": "Invalid"
  }
]
```

**Response (400 Bad Request):**
```json
{
  "error": "Invalid client sector: Invalid. Must be 'Public' or 'Private'"
}
```

---

### Null Sector

**Request:**
```json
[
  {
    "value": 500000,
    "clientSector": null
  }
]
```

**Response (400 Bad Request):**
```json
{
  "error": "Client sector must be specified"
}
```

---

## Performance Testing

### Test with 1,000 Trades

Generate a large batch of trades for performance testing:

```bash
# Using curl
curl -X POST http://localhost:7000/api/trades/classify-with-analysis \
  -H "Content-Type: application/json" \
  -d @large_dataset.json
```

### Expected Performance

- **1,000 trades:** ~10-20ms
- **10,000 trades:** ~100-200ms
- **100,000 trades:** ~1-2 seconds

---

## cURL Examples

### Classify Trades

```bash
curl -X POST http://localhost:7000/api/trades/classify \
  -H "Content-Type: application/json" \
  -d '[
    {"value": 2000000, "clientSector": "Private"},
    {"value": 400000, "clientSector": "Public"}
  ]'
```

### Classify with Analysis

```bash
curl -X POST http://localhost:7000/api/trades/classify-with-analysis \
  -H "Content-Type: application/json" \
  -d '[
    {"value": 2000000, "clientSector": "Private", "clientId": "CLI001"},
    {"value": 400000, "clientSector": "Public", "clientId": "CLI002"}
  ]'
```

### Health Check

```bash
curl http://localhost:7000/api/trades/health
```

---

## PowerShell Examples

### Classify Trades

```powershell
$uri = "http://localhost:7000/api/trades/classify"
$body = @(
    @{value = 2000000; clientSector = "Private"},
    @{value = 400000; clientSector = "Public"}
) | ConvertTo-Json

$response = Invoke-RestMethod -Uri $uri -Method Post -Body $body -ContentType "application/json"
$response | ConvertTo-Json
```

### Classify with Analysis

```powershell
$uri = "http://localhost:7000/api/trades/classify-with-analysis"
$body = @(
    @{value = 2000000; clientSector = "Private"; clientId = "CLI001"},
    @{value = 400000; clientSector = "Public"; clientId = "CLI002"}
) | ConvertTo-Json

$response = Invoke-RestMethod -Uri $uri -Method Post -Body $body -ContentType "application/json"
$response | ConvertTo-Json
```

---

## JavaScript/Node.js Examples

### Classify Trades

```javascript
const url = 'http://localhost:7000/api/trades/classify';
const trades = [
  { value: 2000000, clientSector: 'Private' },
  { value: 400000, clientSector: 'Public' }
];

fetch(url, {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(trades)
})
  .then(res => res.json())
  .then(data => console.log(data))
  .catch(err => console.error(err));
```

### Classify with Analysis

```javascript
const url = 'http://localhost:7000/api/trades/classify-with-analysis';
const trades = [
  { value: 2000000, clientSector: 'Private', clientId: 'CLI001' },
  { value: 400000, clientSector: 'Public', clientId: 'CLI002' }
];

fetch(url, {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(trades)
})
  .then(res => res.json())
  .then(data => console.log(data))
  .catch(err => console.error(err));
```

---

## Test Data Generator

### Python Script

```python
import json
import requests

# Generate 1000 test trades
trades = [
    {
        "value": 500000 if i % 2 == 0 else 2000000,
        "clientSector": "Public" if i % 2 == 0 else "Private",
        "clientId": f"CLI{i % 50}"
    }
    for i in range(1000)
]

# Call API
response = requests.post(
    'http://localhost:7000/api/trades/classify-with-analysis',
    json=trades,
    headers={'Content-Type': 'application/json'}
)

print(f"Status: {response.status_code}")
print(f"Processing Time: {response.json()['processingTimeMs']}ms")
print(f"Summary: {response.json()['summary']}")
```

---

## Troubleshooting

### Connection Refused

- Ensure API is running
- Check port is correct (default: 7000)
- Verify firewall settings

### Invalid JSON

- Use proper JSON format
- Validate with JSONLint
- Check for trailing commas

### 400 Bad Request

- Review error message
- Validate input data
- Check clientSector value ("Public" or "Private")
- Ensure value is positive

### 500 Internal Server Error

- Check API logs
- Verify input format
- Restart API if needed

---

## Integration Examples

### With C# HttpClient

```csharp
using (var client = new HttpClient())
{
    var trades = new List<Trade>
    {
        new Trade { Value = 2000000m, ClientSector = "Private" },
        new Trade { Value = 400000m, ClientSector = "Public" }
    };

    var json = JsonConvert.SerializeObject(trades);
    var content = new StringContent(json, Encoding.UTF8, "application/json");
    
    var response = await client.PostAsync(
        "http://localhost:7000/api/trades/classify",
        content
    );
    
    var result = await response.Content.ReadAsAsync<dynamic>();
    Console.WriteLine(result);
}
```

---

## Load Testing

### Using Apache JMeter

1. Create HTTP Request Sampler
2. Set method to POST
3. Set path to `/api/trades/classify`
4. Add JSON body
5. Set thread count for concurrent users
6. Run and analyze results

### Using k6

```javascript
import http from 'k6/http';
import { check } from 'k6';

export const options = {
  vus: 10,
  duration: '30s',
};

export default function () {
  const trades = [
    { value: 2000000, clientSector: 'Private' },
    { value: 400000, clientSector: 'Public' }
  ];

  const res = http.post(
    'http://localhost:7000/api/trades/classify',
    JSON.stringify(trades),
    { headers: { 'Content-Type': 'application/json' } }
  );

  check(res, {
    'status is 200': (r) => r.status === 200,
    'response time < 500ms': (r) => r.timings.duration < 500,
  });
}
```

---

**Last Updated:** December 3, 2024
