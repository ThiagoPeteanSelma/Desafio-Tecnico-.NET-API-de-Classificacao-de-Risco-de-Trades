# 🚀 Guia de Validação da API REST

## 1. Iniciando a API

### Opção A: Debug com VS Code
1. Abra a Command Palette: `Ctrl + Shift + D`
2. Selecione **"API REST - Debug"** na lista de configurações
3. Clique no botão ▶️ **Play** ou pressione `F5`
4. Aguarde a mensagem: `Now listening on: http://localhost:7000`

### Opção B: Terminal
```powershell
cd "D:\GitHub\Desafio-Tecnico-.NET-API-de-Classificacao-de-Risco-de-Trades"
dotnet run --project src/TradeRiskAPI.Web --configuration Debug
```

---

## 2. Endpoints para Validação

### ✅ Health Check
```http
GET http://localhost:7000/api/trades/health
```
**Resposta esperada (200 OK):**
```json
{
  "status": "Healthy"
}
```

### ✅ Classificação Básica
```http
POST http://localhost:7000/api/trades/classify
Content-Type: application/json

{
  "tradeValue": 100000,
  "counterpartyRiskScore": 3,
  "transactionType": "FX_Spot",
  "settlementDaysCount": 2,
  "numberOfPreviousDefaults": 0
}
```
**Resposta esperada (200 OK):**
```json
{
  "classification": "Low"
}
```

### ✅ Classificação com Análise
```http
POST http://localhost:7000/api/trades/classify-with-analysis
Content-Type: application/json

{
  "tradeValue": 500000,
  "counterpartyRiskScore": 6,
  "transactionType": "Swaps",
  "settlementDaysCount": 5,
  "numberOfPreviousDefaults": 2
}
```
**Resposta esperada (200 OK):**
```json
{
  "classification": "Medium",
  "statistics": {
    "averageRiskScore": 5.25,
    "highRiskTradeCount": 2,
    "mediumRiskTradeCount": 3,
    "lowRiskTradeCount": 1
  }
}
```

---

## 3. Testes de Validação

### ❌ Requisição Inválida - Campo Faltando
```http
POST http://localhost:7000/api/trades/classify
Content-Type: application/json

{
  "tradeValue": 100000
}
```
**Resposta esperada (400 Bad Request):**
```json
{
  "errors": {
    "counterpartyRiskScore": ["The counterpartyRiskScore field is required."]
  }
}
```

### ❌ Requisição Inválida - Valor Negativo
```http
POST http://localhost:7000/api/trades/classify
Content-Type: application/json

{
  "tradeValue": -100000,
  "counterpartyRiskScore": 3,
  "transactionType": "FX_Spot",
  "settlementDaysCount": 2,
  "numberOfPreviousDefaults": 0
}
```
**Resposta esperada (400 Bad Request):**
```json
{
  "errors": {
    "tradeValue": ["Trade value must be positive."]
  }
}
```

### ❌ Requisição Inválida - Risk Score Fora do Intervalo
```http
POST http://localhost:7000/api/trades/classify
Content-Type: application/json

{
  "tradeValue": 100000,
  "counterpartyRiskScore": 15,
  "transactionType": "FX_Spot",
  "settlementDaysCount": 2,
  "numberOfPreviousDefaults": 0
}
```
**Resposta esperada (400 Bad Request):**
```json
{
  "errors": {
    "counterpartyRiskScore": ["Risk score must be between 0 and 10."]
  }
}
```

---

## 4. Opções de Teste

### Via REST Client (VS Code)
1. Abra o arquivo `api.http`
2. Clique em **"Send Request"** acima de cada teste
3. Observe as respostas no painel de output

### Via Postman
1. Abra Postman
2. `File` → `Import`
3. Selecione `postman_collection.json`
4. Clique em qualquer request para executar
5. Verifique as respostas

### Via curl (Terminal)
```powershell
# Health Check
curl -X GET "http://localhost:7000/api/trades/health"

# Classify
curl -X POST "http://localhost:7000/api/trades/classify" `
  -H "Content-Type: application/json" `
  -d '{
    "tradeValue": 100000,
    "counterpartyRiskScore": 3,
    "transactionType": "FX_Spot",
    "settlementDaysCount": 2,
    "numberOfPreviousDefaults": 0
  }'
```

---

## 5. Checklist de Validação

- [ ] API inicia sem erros na porta **7000**
- [ ] Health Check retorna status **Healthy**
- [ ] POST /classify com dados válidos retorna **classification**
- [ ] POST /classify-with-analysis retorna **statistics**
- [ ] Requisições inválidas retornam **400 Bad Request**
- [ ] Campos obrigatórios são validados
- [ ] Ranges de valores são respeitados (Risk: 0-10)
- [ ] Swagger UI está acessível em **http://localhost:7000/swagger**

---

## 6. Solução de Problemas

### Porta 7000 já em uso
```powershell
# Encontrar processo usando a porta
Get-NetTCPConnection -LocalPort 7000

# Encerrar o processo (substitua PID)
Stop-Process -Id <PID> -Force
```

### API não inicia
1. Verifique o build: `dotnet build TradeRiskAPI.sln`
2. Limpe caches: `dotnet clean TradeRiskAPI.sln`
3. Restaure dependências: `dotnet restore TradeRiskAPI.sln`

### Swagger não aparece
- Verifique se a URL é **http://localhost:7000/swagger** (não https)
- Confirme que `ASPNETCORE_URLS` está configurado em `launch.json`

---

## 7. Próximos Passos

✅ Após validar todos os endpoints:
1. Execute os testes unitários: `dotnet test`
2. Verifique coverage de testes
3. Confirme que todos os 32 testes passam
4. Pronto para deployment! 🚀
