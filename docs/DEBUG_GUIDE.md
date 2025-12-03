# 🐛 Guia de Debug - Trade Risk Classification API

## ⚡ Quick Start (5 minutos)

### 1. Preparação
```powershell
# Instale a extensão C# Dev Kit (se não tiver)
# - Ctrl + Shift + X
# - Procure "C# Dev Kit"
# - Clique Install

# Abra a pasta do projeto
cd D:\GitHub\Desafio-Tecnico-.NET-API-de-Classificacao-de-Risco-de-Trades
code .
```

### 2. Debugar a API (F5)
```
1. Pressione F5 (ou Debug → Start Debugging)
2. Se perguntado, selecione ".NET Core"
3. Clique em ".NET Core Launch (web)"
4. A API abrirá em http://localhost:7000
5. Vá para http://localhost:7000/swagger para ver endpoints
```

### 3. Adicionar Breakpoint
```
1. Abra: src/TradeRiskAPI.Web/Controllers/TradesController.cs
2. Clique na linha 52 (dentro de Classify())
3. Um ponto vermelho aparecerá
4. Envie uma requisição POST para /api/trades/classify
5. A execução pausará naquele ponto
```

### 4. Navegar no Debug
```
F5   = Continuar
F10  = Próxima linha (sem entrar em funções)
F11  = Entrar na função
Shift+F11 = Sair da função
```

---

## 🎯 Cenários Comuns de Debug

### Debugar a Classificação de Trades

**Objetivo:** Entender como um trade é classificado

**Passos:**
1. Pressione F5 para iniciar a API
2. Abra `src/TradeRiskAPI.Web/Controllers/TradesController.cs` (linha ~52)
3. Clique para adicionar breakpoint no início de `Classify()`
4. Abra `api.http` e envie:
```http
POST http://localhost:7000/api/trades/classify
Content-Type: application/json

[
  { "value": 500000, "clientSector": "Public" }
]
```
5. A execução pausará no breakpoint
6. Pressione F11 para entrar em `ClassifyTrades()` no serviço
7. Veja as variáveis no painel esquerdo

---

### Debugar Validações

**Objetivo:** Ver como erros são validados

**Passos:**
1. Pressione F5
2. Adicione breakpoint em `TradeClassificationService.cs` na validação
3. Envie requisição com dados inválidos:
```http
POST http://localhost:7000/api/trades/classify
Content-Type: application/json

[
  { "value": -100000, "clientSector": "Public" }
]
```
4. Veja o erro ser capturado
5. Pressione F10 para ver próxima linha

---

### Debugar Testes

**Objetivo:** Executar testes com debugger

**Passos:**
1. Abra `tests/TradeRiskAPI.Tests/TradeRiskApiIntegrationTests.cs`
2. Pressione F5
3. Selecione `.NET Core Launch (Unit Tests)`
4. Os testes executarão com debugger
5. Adicione breakpoints dentro dos testes
6. Veja valores de variáveis em tempo real

---

## 📊 Painel de Debug

### Variáveis Locais
```
Panel esquerdo mostra:
- Nome da variável
- Tipo
- Valor atual
- Expandir para ver propriedades
```

**Exemplo:**
```
trades: List<Trade> (Count: 1)
  ├─ [0]: Trade
  │  ├─ value: 500000
  │  └─ clientSector: "Public"
result: ClassificationResult
  ├─ categories: List<string> (Count: 1)
  └─ message: "Successfully classified"
```

### Watch (Monitorar Expressões)
```
1. Clique em "Watch" no painel de Debug
2. Clique "+"
3. Digite: trades?.Count
4. Veja o valor ser atualizado a cada passo
```

### Call Stack
```
Mostra pilha de chamadas (functions):
- Classify() [TradesController.cs:52]
  └─ ClassifyTrades() [TradeClassificationService.cs:45]
    └─ Validate() [TradeValidator.cs:20]

Clique em qualquer função para ver seu código
```

---

## 🎮 Atalhos de Debug

| Atalho | Ação | Resultado |
|--------|------|-----------|
| **F5** | Start/Continue | Inicia ou retoma a execução |
| **F6** | Pause | Pausa a execução |
| **F10** | Step Over | Próxima linha (sem entrar funções) |
| **F11** | Step Into | Entra na função chamada |
| **Shift+F11** | Step Out | Sai da função atual |
| **Ctrl+Shift+D** | Debug Panel | Abre painel de Debug |
| **Ctrl+K Ctrl+I** | Quick Info | Info sobre variável sob cursor |
| **Shift+F10** | Run to Cursor | Executa até a linha do cursor |
| **Ctrl+Shift+F5** | Restart | Reinicia debug do início |
| **Shift+F5** | Stop | Para o debug |

---

## 🔍 Inspecionando Valores

### Hover sobre Variável
```
Posicione o mouse sobre uma variável
Um tooltip mostrará seu valor
```

### Expanded View (Expandir Objetos)
```
Variáveis complexas mostram seta "▶"
Clique para expandir e ver propriedades
```

### Debug Console
```
Ctrl + Shift + Y para abrir console
Digite: trades[0].value
Pressione Enter para ver o valor
```

---

## 🐛 Dicas de Debug

### 1. Breakpoint Condicional
```
1. Clique com botão direito no ponto vermelho
2. "Add Conditional Breakpoint"
3. Digite condição: value > 1000000
4. O breakpoint só para se a condição for true
```

### 2. Logpoint (Breakpoint com Log)
```
1. Clique com botão direito no ponto vermelho
2. "Add Logpoint"
3. Digite mensagem: "Trade: {value}"
4. Mensagem aparecerá no console sem pausar
```

### 3. Função de Debug (Watch)
```
Watch permite monitorar:
- Variáveis: trades
- Propriedades: trades[0].value
- Expressões: trades.Count > 0
- Cálculos: totalValue / trades.Count
```

---

## ⚙️ Configurações de Debug

### Arquivo: `.vscode/launch.json`

```json
{
  "configurations": [
    {
      "name": ".NET Core Launch (web)",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",  // Build antes de iniciar
      "program": "...bin/Debug/net8.0/TradeRiskAPI.Web.dll",
      "stopAtEntry": false,      // Não para no entry point
      "console": "integratedTerminal"  // Console integrado
    }
  ]
}
```

### Arquivo: `.vscode/tasks.json`

```json
{
  "tasks": [
    {
      "label": "build",
      "command": "dotnet",
      "type": "process",
      "args": ["build", "TradeRiskAPI.sln"]
    },
    {
      "label": "run-tests",
      "command": "dotnet",
      "type": "process",
      "args": ["test"]
    }
  ]
}
```

---

## 🚨 Problemas Comuns

### Problema: "Debugger not connected"
**Solução:**
```
1. Feche o VS Code
2. Abra a pasta do projeto novamente
3. Pressione F5
4. Instale a extensão "C# Dev Kit" se solicitado
```

### Problema: Breakpoint não para
**Solução:**
```
1. Certifique-se de que F5 iniciou com a mesma configuração
2. Verifique se o código está sendo executado
3. Tente adicionar novo breakpoint
4. Reinicie com Ctrl+Shift+F5
```

### Problema: Variáveis mostram "<No variables>"
**Solução:**
```
1. Otimização pode estar ocultando variáveis
2. Use Debug = build em vez de Release
3. Compile com: dotnet build -c Debug
```

### Problema: Console não mostra output
**Solução:**
```
1. Abra Output panel: Ctrl+Shift+U
2. Selecione "Integrated Terminal"
3. Ou use Debug Console: Ctrl+Shift+Y
```

---

## 📱 Debug em Diferentes Contextos

### 1. Debugar API Inteira
```
F5 → .NET Core Launch (web)
```

### 2. Debugar Um Teste Específico
```
F5 → .NET Core Launch (Unit Tests)
```

### 3. Debugar com Dados Reais
```
1. F5 para iniciar API
2. Abra api.http
3. Clique "Send Request"
4. Breakpoints na API pausarão a execução
```

---

## 📊 Exemplo Completo de Debug

### Cenário: Debugar Classificação de Trade

```
1. Pressione F5
2. Selecione ".NET Core Launch (web)"
3. API inicia em http://localhost:7000

4. Abra TradesController.cs linha 52
5. Clique na linha para adicionar breakpoint

6. Abra api.http
7. Clique "Send Request" na primeira requisição POST

8. VS Code pausa na linha 52
9. Painel esquerdo mostra:
   - trades: List<Trade> (Count: 1)
   - logger: ILogger<TradesController>

10. Pressione F11 para entrar em ClassifyTrades()
11. Você está em TradeClassificationService.cs
12. Pressione F10 para próxima linha
13. Painel esquerdo agora mostra:
    - tradeList: List<Trade>
    - categories: List<string>

14. Continue com F10 até ver o resultado
15. Pressione F5 para continuar (retorna resposta HTTP)

16. Em api.http você vê:
    HTTP/1.1 200 OK
    {
      "statusCode": 200,
      "categories": ["LOWRISK"],
      ...
    }
```

---

## ✅ Checklist de Debug

- ✅ Extensão C# Dev Kit instalada
- ✅ Pasta do projeto aberta no VS Code
- ✅ F5 inicia sem erros
- ✅ API responde em http://localhost:7000
- ✅ Breakpoints funcionam
- ✅ Variáveis aparecem no painel
- ✅ Watch pode monitorar expressões
- ✅ Tests podem rodar com debugger

---

**Última atualização:** Dezembro 3, 2025  
**Versão:** 1.0
