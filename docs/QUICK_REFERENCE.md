# 📌 Referência Rápida - Trade Risk Classification API

## 🚀 Iniciar Rápido (3 passos)

```powershell
# 1. Compilar
dotnet build

# 2. Rodar testes (32 devem passar)
dotnet test

# 3. Iniciar API
dotnet run --project src/TradeRiskAPI.Web

# API abrirá em: http://localhost:7000
```

---

## 🔗 URLs Importantes

| Recurso | URL |
|---------|-----|
| API Base | `http://localhost:7000` |
| Swagger UI | `http://localhost:7000/swagger` |
| Health Check | `GET http://localhost:7000/api/trades/health` |

---

## 📊 Endpoints

### 1. Health Check
```http
GET /api/trades/health
Response: { "status": "Healthy", "timestamp": "..." }
```

### 2. Classificação
```http
POST /api/trades/classify
Body: [{ "value": 500000, "clientSector": "Public" }]
Response: { "statusCode": 200, "categories": ["LOWRISK"] }
```

### 3. Análise
```http
POST /api/trades/classify-with-analysis
Body: [{ "value": 500000, "clientSector": "Public" }, ...]
Response: { "categories": [...], "summary": {...}, "processingTimeMs": 5 }
```

---

## 🧪 Testes

```powershell
# Rodar todos
dotnet test

# Rodar específico
dotnet test --filter "ClassName=TradeClassificationServiceTests"

# Com cobertura
dotnet test /p:CollectCoverage=true
```

**Resultado:** 32 testes, 100% sucesso

---

## 🐛 Debug (F5)

```
1. Pressione F5
2. Selecione configuração
3. Clique em linha para adicionar breakpoint
4. Envie requisição
5. Veja valores no painel esquerdo
```

**Configurações disponíveis:**
- `.NET Core Launch (web)` - Debugar API
- `.NET Core Launch (Unit Tests)` - Debugar testes
- `API + Tests Debug` - Ambas

---

## 🧬 Regras de Negócio

```
LOWRISK      → value < 1M
MEDIUMRISK   → value ≥ 1M + setor "Public"
HIGHRISK     → value ≥ 1M + setor "Private"
```

---

## 📝 Arquivo HTTP

**Localização:** `/api.http`

**Como usar:**
1. Instale "REST Client" no VS Code
2. Abra arquivo
3. Clique "Send Request"
4. Veja resposta no painel

**Contém:** 19+ exemplos de requisições

---

## 📁 Estrutura

```
/
├── .vscode/
│   ├── launch.json      ← Debug
│   ├── tasks.json       ← Build tasks
│   └── settings.json    ← VS Code config
├── src/
│   ├── Domain/          ← Entidades
│   ├── Application/     ← Lógica
│   └── Web/             ← Controllers
├── tests/               ← 32 testes
├── docs/                ← Documentação
├── api.http             ← Requisições HTTP
├── README.md            ← Guia completo
└── docker-compose.yml   ← Docker
```

---

## 🐳 Docker

```powershell
# Build e run
docker-compose up --build

# Parar
docker-compose down

# API estará em: http://localhost:7000
```

---

## ⚡ Atalhos VS Code

| Atalho | Ação |
|--------|------|
| F5 | Debug |
| F10 | Step Over |
| F11 | Step Into |
| Ctrl+K Ctrl+C | Comentar |
| Ctrl+Shift+F | Buscar em arquivos |
| Ctrl+Shift+X | Extensions |

---

## 📚 Documentação

| Arquivo | Conteúdo |
|---------|----------|
| README.md | Guia completo |
| DEBUG_GUIDE.md | Como debugar |
| ENTREGAVEIS.md | Checklist de entrega |
| api.http | Exemplos HTTP |

---

## ✅ Checklist Pré-Entrega

- ✅ `dotnet test` - 32/32 passando
- ✅ `dotnet run` - Sem erros
- ✅ `http://localhost:7000/swagger` - Carrega
- ✅ F5 inicia debug sem erros
- ✅ `api.http` executa requisições
- ✅ Docker compose up funciona
- ✅ Todos os arquivos de configuração presentes

---

## 🆘 Problemas

| Erro | Solução |
|------|---------|
| Build falha | `dotnet clean && dotnet build` |
| Testes falham | `dotnet restore && dotnet test` |
| Debug não funciona | Instale "C# Dev Kit" |
| API não responde | Verifique porta 7000 |
| REST Client não funciona | Instale extensão "REST Client" |

---

## 🔐 Validações Implementadas

- ✅ Lista vazia
- ✅ Setor inválido (não "Public" ou "Private")
- ✅ Valor negativo
- ✅ Valor zero
- ✅ Valor nulo
- ✅ Setor nulo

---

## 📈 Performance

| Trades | Tempo | Status |
|--------|-------|--------|
| 10 | <5ms | ✅ |
| 100 | <10ms | ✅ |
| 1.000 | <20ms | ✅ |

---

## 🎯 Próximas Ações

1. Clone/abra projeto
2. Execute `dotnet test` (verifique 32 passando)
3. Execute `dotnet run` para iniciar
4. Abra `http://localhost:7000/swagger`
5. Abra `api.http` e envie requisições
6. Pressione F5 para debugar

---

**Status:** ✅ Pronto para Produção  
**Versão:** 1.0  
**Data:** Dezembro 3, 2025
