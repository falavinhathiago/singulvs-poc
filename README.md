# POC Singulvs — Assistente conversacional em WebApp

Prova de conceito (POC) que demonstra como o assistente conversacional **Singulvs**, hoje chamado pelo TOTVS Moda dentro do Uniface (épico DVAIND-20516), pode ser disponibilizado em plataformas **WebApp**: **Minhas Operações**, **Moda Industrial** e **Coletor.Moda**.

A POC tem dois objetivos:

1. **Validar a experiência**: um widget de conversa que pode ser aberto, minimizado, expandido ou ocultado **sem interromper a operação normal do sistema**, preservando o estado e o contexto da conversa durante a navegação.
2. **Validar a arquitetura**: um frontend **Angular** e uma **API em C# (.NET 8)** organizados com **Clean Architecture**, **DDD**, **SOLID** e **Clean Code**.

> A análise técnica completa da spike (alternativas, arquitetura recomendada, riscos, premissas, dependências, pontos em aberto e próximos passos) está em [`docs/ANALISE-SPIKE.md`](docs/ANALISE-SPIKE.md).
>
> **Importante:** o motor do assistente na POC é **simulado** (respostas com dados fictícios). A integração com o Singulvs real e as funcionalidades adicionais são possibilidades avaliadas, não requisitos aprovados.

---

## Sumário

- [1. O que a POC demonstra](#1-o-que-a-poc-demonstra)
- [2. Pré-requisitos](#2-pré-requisitos)
- [3. Passo a passo para executar](#3-passo-a-passo-para-executar)
- [4. Roteiro de teste da experiência](#4-roteiro-de-teste-da-experiência)
- [5. Executando os testes automatizados](#5-executando-os-testes-automatizados)
- [6. Estrutura do repositório](#6-estrutura-do-repositório)
- [7. Backend em detalhes (C# / .NET 8)](#7-backend-em-detalhes-c--net-8)
- [8. Frontend em detalhes (Angular 18)](#8-frontend-em-detalhes-angular-18)
- [9. Como SOLID, DDD e Clean Code foram aplicados](#9-como-solid-ddd-e-clean-code-foram-aplicados)
- [10. Referência da API](#10-referência-da-api)
- [11. Como evoluir a POC](#11-como-evoluir-a-poc)
- [12. Solução de problemas](#12-solução-de-problemas)

---

## 1. O que a POC demonstra

| Capacidade avaliada na spike | Como aparece na POC |
|---|---|
| Abrir, minimizar, expandir e ocultar a conversa sem interromper a operação | Widget flutuante com 5 estados (`closed`, `open`, `expanded`, `minimized`, `hidden`), atalho <kbd>Alt</kbd>+<kbd>S</kbd> e <kbd>Esc</kbd> |
| Preservação do estado e do contexto ao alternar entre conversa e sistema | Widget fica **fora** do `<router-outlet>`; estado visual em `sessionStorage`; id da conversa em `localStorage`; histórico recarregado da API |
| Independência entre a conversa e a tela atual | O widget não conhece rotas nem telas; recebe apenas usuário e plataforma via configuração |
| Comandos de voz e leitura das respostas | Web Speech API (`SpeechRecognition` + `speechSynthesis`) em pt-BR, com detecção de suporte |
| Geração e visualização de tabelas | Respostas estruturadas (`TabularData`) renderizadas em tabela ordenável e responsiva |
| Geração e download de Excel | Endpoint gera `.xlsx` no servidor com **ClosedXML** |
| Respostas estruturadas e exportação | Exportação CSV e JSON no cliente; contrato tipado na API |
| Manutenção de contexto e sugestões | Histórico enviado ao motor (janela de contexto); "Ordenar do maior para o menor" atua na tabela anterior; sugestões de próximas perguntas |
| Compartilhamento entre plataformas | Mesma API e mesmo widget; seletor de plataforma simula as 3 aplicações (tema e cabeçalho `X-Platform`) |
| Mobile e acessibilidade | Painel em tela cheia abaixo de 768 px, `aria-live`, foco visível, navegação por teclado, `prefers-reduced-motion` |

---

## 2. Pré-requisitos

| Ferramenta | Versão usada | Verificação |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0.x | `dotnet --version` |
| [Node.js](https://nodejs.org/) | 20.x LTS (18.19+ também funciona) | `node -v` |
| npm | 10.x | `npm -v` |
| Navegador | Chrome ou Edge (para testar voz) | — |
| Git | qualquer | `git --version` |

> O Angular CLI **não** precisa estar instalado globalmente: os scripts usam a versão local do projeto via `npm`.

---

## 3. Passo a passo para executar

### 3.1. Clonar o repositório

```bash
git clone <url-do-repositorio> singulvs-poc
cd singulvs-poc
```

### 3.2. Subir a API (.NET)

Em um terminal:

```bash
cd backend
dotnet restore
dotnet run --project src/Singulvs.Api --launch-profile http
```

Saída esperada:

```
Now listening on: http://localhost:5080
```

Verifique:

- Health check: <http://localhost:5080/health> → `Healthy`
- Swagger: <http://localhost:5080/swagger>

> No Visual Studio / Rider: abra `backend/Singulvs.sln`, defina `Singulvs.Api` como projeto de inicialização e execute o perfil **http**.

### 3.3. Subir o frontend (Angular)

Em **outro** terminal:

```bash
cd frontend
npm install
npm start
```

Abra <http://localhost:4200>.

O `npm start` executa `ng serve` com o arquivo `proxy.conf.json`, que redireciona `/api/*` para `http://localhost:5080`. Assim o navegador conversa com a API sem problemas de CORS (a API também libera `http://localhost:4200` em `appsettings.json`, caso o proxy não seja usado).

### 3.4. (Opcional) Testar a API sem o frontend

Pelo Swagger ou pelo arquivo `backend/src/Singulvs.Api/Singulvs.Api.http` (VS Code com REST Client, Visual Studio ou Rider), ou com `curl`:

```bash
# 1) Iniciar conversa
curl -s -X POST http://localhost:5080/api/conversations \
  -H "X-User-Id: usuario.demo" -H "X-Platform: MinhasOperacoes"

# 2) Enviar mensagem (substitua <ID>)
curl -s -X POST http://localhost:5080/api/conversations/<ID>/messages \
  -H "Content-Type: application/json" -H "X-User-Id: usuario.demo" \
  -d '{ "text": "Qual o faturamento por mês?", "inputMode": "Text" }'

# 3) Baixar a tabela da resposta em Excel (substitua <ID> e <MESSAGE_ID>)
curl -s -o faturamento.xlsx \
  http://localhost:5080/api/conversations/<ID>/messages/<MESSAGE_ID>/export/xlsx \
  -H "X-User-Id: usuario.demo"
```

---

## 4. Roteiro de teste da experiência

1. Na tela **Início**, clique no botão redondo **✦** (canto inferior direito) ou pressione <kbd>Alt</kbd>+<kbd>S</kbd>.
2. Clique na sugestão **"Qual o faturamento por mês?"** → o assistente responde com texto + **tabela**.
3. Clique na sugestão **"Ordenar do maior para o menor"** → o assistente usa o **contexto** (a tabela anterior) e devolve a tabela ordenada.
4. Clique em **Excel** abaixo da tabela → download do `.xlsx`. Teste também **CSV**, **JSON**, **Copiar** e **Ouvir**.
5. Clique nos cabeçalhos da tabela para ordenar no próprio navegador.
6. Clique em **— (Minimizar)** → a conversa vira uma barra compacta.
7. Navegue até **Pedidos**, preencha e salve um pedido → a operação acontece normalmente, sem interferência do assistente.
8. Restaure a conversa pela barra → o histórico continua lá.
9. Pressione **F5** → o estado do widget e o histórico são restaurados.
10. Use **⤢ (Expandir)** para uma área maior e **⊘ (Ocultar)** para esconder totalmente o assistente (reabra com <kbd>Alt</kbd>+<kbd>S</kbd> ou com o botão **✦ Assistente** no topo).
11. Troque a plataforma no seletor do topo (**Minhas Operações / Moda Industrial / Coletor.Moda**) → muda o tema e a conversa passa a ser da plataforma escolhida (cada plataforma tem seu próprio histórico).
12. Clique no **microfone** (Chrome/Edge), autorize o uso e diga, por exemplo, *"mostrar estoque crítico"*.
13. Reduza a janela para menos de 768 px (ou use o modo dispositivo do DevTools) → o painel ocupa a tela inteira, como seria no Coletor.Moda.

Perguntas reconhecidas pelo motor simulado: `olá`, `ajuda`, `faturamento` / `vendas`, `estoque`, `ordens de produção`, `ordenar`, `exportar para Excel`.

---

## 5. Executando os testes automatizados

```bash
# Backend: testes de domínio e de casos de uso (xUnit + NSubstitute)
cd backend
dotnet test

# Frontend: testes de unidade (Jasmine + Karma)
cd frontend
npm test -- --watch=false --browsers=ChromeHeadless
```

| Projeto | O que é testado |
|---|---|
| `Singulvs.Domain.Tests` | Invariantes do agregado `Conversation` (título, ordem das mensagens, conversa arquivada, janela de contexto), `MessageText` e `TabularData` |
| `Singulvs.Application.Tests` | Casos de uso: resposta com tabela, uso de contexto, conversa inexistente (404), conversa de outro usuário (403), exportação Excel |
| Frontend (`*.spec.ts`) | Máquina de estados do widget, contagem de não lidas, ordenação pt-BR da tabela, exportação CSV |

---

## 6. Estrutura do repositório

```
singulvs-poc/
├── README.md                     ← este arquivo
├── docs/
│   └── ANALISE-SPIKE.md          ← análise e recomendação técnica da spike
├── backend/
│   ├── Singulvs.sln
│   ├── src/
│   │   ├── Singulvs.Domain/          ← regras de negócio puras (sem dependências)
│   │   ├── Singulvs.Application/     ← casos de uso, portas (interfaces) e DTOs
│   │   ├── Singulvs.Infrastructure/  ← adaptadores: repositório, motor simulado, Excel
│   │   └── Singulvs.Api/             ← ASP.NET Core: controllers, DI, Swagger, CORS
│   └── tests/
│       ├── Singulvs.Domain.Tests/
│       └── Singulvs.Application.Tests/
└── frontend/
    ├── proxy.conf.json
    └── src/app/
        ├── core/                 ← serviços do "sistema hospedeiro" simulado
        ├── pages/                ← telas de negócio simuladas (Início, Pedidos, Estoque, Produção)
        └── singulvs/             ← feature autocontida do assistente (candidata a biblioteca/Web Component)
            ├── models/
            ├── services/         ← API, interceptor, voz, downloads
            ├── state/            ← stores com Signals (widget e conversa)
            ├── components/       ← widget, lista de mensagens, tabela, composer, sugestões
            └── singulvs.config.ts← contrato de configuração com a plataforma hospedeira
```

---

## 7. Backend em detalhes (C# / .NET 8)

### 7.1. Clean Architecture

```mermaid
flowchart LR
    Api["Singulvs.Api<br/>(Controllers, DI, HTTP)"] --> Application
    Infrastructure["Singulvs.Infrastructure<br/>(Repositório, Motor simulado, ClosedXML)"] --> Application
    Application["Singulvs.Application<br/>(Casos de uso, Portas, DTOs)"] --> Domain["Singulvs.Domain<br/>(Agregados, Value Objects, Eventos)"]
    Api --> Infrastructure
```

A **regra de dependência** aponta sempre para dentro: o domínio não conhece nada; a aplicação conhece apenas o domínio; infraestrutura e API dependem das camadas internas. Assim é possível trocar o banco, o motor do assistente ou o gerador de planilhas sem tocar nas regras de negócio.

| Camada | Responsabilidade | Principais tipos |
|---|---|---|
| **Domain** | Regras e invariantes da conversa | `Conversation` (Aggregate Root), `Message` (Entity), `MessageText`, `TabularData`, `AssistantReply`, `ConversationId`, `MessageId` (Value Objects), `ConversationStarted`, `MessageAdded`, `ConversationArchived` (Domain Events), `IConversationRepository` |
| **Application** | Orquestra casos de uso; define portas | `StartConversation`, `SendMessage`, `GetConversation`, `ListConversations`, `ExportTableToExcel`, `ArchiveConversation`; `IAssistantEngine`, `ISpreadsheetExporter`, `ICurrentUser`, `IClock`; `Result<T>`/`Error` |
| **Infrastructure** | Implementa as portas (adaptadores) | `InMemoryConversationRepository`, `MockSingulvsAssistantEngine` + `IIntentHandler` (estratégias), `ClosedXmlSpreadsheetExporter`, `SystemClock` |
| **Api** | Entrada HTTP | `ConversationsController`, `HttpCurrentUser`, `DomainExceptionHandler`, `ResultExtensions`, Swagger, CORS, Health Check |

### 7.2. DDD (Domain-Driven Design) — padrões táticos usados

- **Aggregate Root – `Conversation`**: única porta de entrada para alterar mensagens. Garante as invariantes:
  - o usuário é obrigatório e a plataforma deve ser válida;
  - o assistente só responde **depois** de uma mensagem do usuário;
  - conversas arquivadas não aceitam novas mensagens;
  - o título é gerado a partir da primeira pergunta;
  - `ContextWindow(n)` define quais mensagens formam o contexto enviado ao motor.
- **Entity – `Message`**: possui identidade (`MessageId`), papel (usuário/assistente), modo de entrada (texto/voz), tabela e sugestões.
- **Value Objects** – `MessageText` (não vazio, máx. 2.000 caracteres), `TabularData` (todas as linhas com o mesmo número de colunas), `ConversationId`/`MessageId` (ids fortemente tipados, evitando trocar um `Guid` por outro).
- **Domain Events** – `ConversationStarted`, `MessageAdded`, `ConversationArchived`, acumulados no agregado (base para auditoria, métricas e integrações futuras).
- **Repository** – a interface `IConversationRepository` pertence ao domínio; a implementação fica na infraestrutura.
- **Linguagem ubíqua** – conversa, mensagem, resposta do assistente, sugestão, tabela, plataforma, contexto.

### 7.3. Fluxo de "enviar mensagem"

```mermaid
sequenceDiagram
    participant UI as Widget Angular
    participant C as ConversationsController
    participant UC as SendMessage (caso de uso)
    participant R as IConversationRepository
    participant D as Conversation (agregado)
    participant E as IAssistantEngine

    UI->>C: POST /api/conversations/{id}/messages
    C->>UC: ExecuteAsync(input)
    UC->>R: GetByIdAsync(id)
    UC->>D: AddUserMessage(texto, modo)
    UC->>E: ReplyAsync(pergunta, plataforma, ContextWindow())
    E-->>UC: AssistantReply (texto, tabela?, sugestões)
    UC->>D: AddAssistantReply(reply)
    UC->>R: SaveAsync(conversa)
    UC-->>C: Result<SendMessageResultDto>
    C-->>UI: 200 OK (mensagem do usuário + resposta)
```

### 7.4. Motor simulado do assistente

`MockSingulvsAssistantEngine` implementa `IAssistantEngine`. Ele normaliza o texto (minúsculas, sem acentos) e escolhe a primeira estratégia (`IIntentHandler`) capaz de tratar a pergunta, por ordem de prioridade:

| Ordem | Estratégia | Exemplo |
|---|---|---|
| 10 | `GreetingIntent` | "olá", "bom dia" |
| 20 | `HelpIntent` | "ajuda" |
| 50 | `SortPreviousTableIntent` | "ordenar do maior para o menor" (usa a **última tabela** do contexto) |
| 60 | `ExportIntent` | "exportar para Excel" |
| 100 | `SalesIntent` | "faturamento por mês" |
| 110 | `StockIntent` | "estoque crítico" |
| 120 | `ProductionOrdersIntent` | "ordens de produção" |
| ∞ | `FallbackIntent` | qualquer outra frase |

Para integrar o Singulvs real basta criar, por exemplo, um `SingulvsHttpAssistantEngine : IAssistantEngine` e registrá-lo em `Infrastructure/DependencyInjection.cs` no lugar do mock. Nenhuma outra camada muda.

### 7.5. Outras decisões

- **Result Pattern** (`Result<T>` + `Error`): fluxos esperados (não encontrado, sem permissão) não usam exceções; o `ResultExtensions` converte para `404`/`403`/`400` com **ProblemDetails** (RFC 9110).
- **Exceções de domínio** (`DomainException`) são convertidas em `400` pelo `DomainExceptionHandler` (`IExceptionHandler` do .NET 8).
- **Excel no servidor** com **ClosedXML** (MIT, sem necessidade do Office instalado): números pt-BR viram células numéricas, cabeçalho congelado, estilo de tabela e colunas ajustadas.
- **Usuário e plataforma** chegam pelos cabeçalhos `X-User-Id` e `X-Platform` (`HttpCurrentUser`). Em produção, devem vir das *claims* do token SSO/OIDC da plataforma — apenas essa classe muda.
- **Enums como texto** no JSON (`JsonStringEnumConverter`) para um contrato legível.
- **Persistência em memória** para a POC (os dados se perdem ao reiniciar a API).

---

## 8. Frontend em detalhes (Angular 18)

### 8.1. Tecnologias

- **Angular 18** com **standalone components** (sem `NgModule`), **novo control flow** (`@if`, `@for`, `@switch`), **Signals** (`signal`, `computed`, `effect`, `input`, `output`, `viewChild`) e `ChangeDetectionStrategy.OnPush`.
- **HttpClient** com **interceptor funcional** (`singulvsHeadersInterceptor`) que adiciona `X-User-Id` e `X-Platform`.
- **Lazy loading** das telas de negócio (`loadComponent`).
- **Web Speech API** para voz e **Blob/URL.createObjectURL** para downloads.
- SCSS com **CSS custom properties** (`--sg-primary` etc.), permitindo que cada plataforma aplique sua identidade visual.

### 8.2. Componentes do assistente

| Componente / serviço | Papel |
|---|---|
| `SingulvsWidgetComponent` | Container (smart): estados do widget, atalhos de teclado, ações das mensagens |
| `MessageListComponent` | Apresentação do histórico (`role="log"`, `aria-live="polite"`), rolagem automática, ações por mensagem |
| `DataTableComponent` | Tabela responsiva com ordenação local (números pt-BR e texto) e `aria-sort` |
| `ComposerComponent` | Campo de texto (Enter envia, Shift+Enter quebra linha) e botão de microfone |
| `SuggestionChipsComponent` | Sugestões de próximas perguntas |
| `WidgetStateStore` | Máquina de estados visual + contador de respostas não lidas (persistido em `sessionStorage`) |
| `ConversationStore` | Estado da conversa, envio otimista, restauração por plataforma (`localStorage` + API), tratamento de erros |
| `SpeechService` | Reconhecimento de voz pt-BR e síntese de fala, com detecção de suporte e mensagens de erro (ex.: permissão negada) |
| `FileDownloadService` | Download de Excel (vindo da API), CSV (com BOM e `;`, compatível com Excel pt-BR) e JSON |
| `SINGULVS_CONFIG` / `provideSingulvs()` | Contrato com o hospedeiro: `apiBaseUrl`, `userId` e `platform` |

### 8.3. Por que a conversa não se perde ao navegar

1. O `<sg-singulvs-widget>` é declarado em `app.component.html` **fora** do `<router-outlet>`: trocar de rota não destrói o componente.
2. Os stores são serviços `providedIn: 'root'` (singletons): o estado sobrevive mesmo que o widget seja recriado.
3. O estado visual fica em `sessionStorage` e o id da conversa em `localStorage` (por plataforma); após um F5 o histórico é buscado na API.
4. O widget **não** observa a rota nem a tela atual — atende ao requisito de independência entre conversa e operação.

---

## 9. Como SOLID, DDD e Clean Code foram aplicados

| Princípio | Onde ver no código |
|---|---|
| **S** – Responsabilidade Única | Um caso de uso por classe (`SendMessage`, `ExportTableToExcel`…); uma intenção por classe (`SalesIntent`, `StockIntent`…); no frontend, stores separados para estado visual e estado da conversa |
| **O** – Aberto/Fechado | Novas intenções = novas classes `IIntentHandler`, sem alterar o `MockSingulvsAssistantEngine`; novo formato de exportação = nova implementação de `ISpreadsheetExporter` |
| **L** – Substituição de Liskov | Qualquer `IAssistantEngine` (mock ou real) ou `IConversationRepository` (memória, SQL, Redis) pode substituir outro sem quebrar os casos de uso — os testes usam as mesmas abstrações |
| **I** – Segregação de Interfaces | Interfaces pequenas (`IClock`, `ICurrentUser`, `ISpreadsheetExporter`); cada ação do controller recebe via `[FromServices]` apenas o caso de uso de que precisa |
| **D** – Inversão de Dependência | Aplicação depende de abstrações; implementações são registradas em `AddInfrastructure()`; no frontend o widget depende do token `SINGULVS_CONFIG`, não da plataforma concreta |

**Clean Code**: nomes expressivos na linguagem do domínio; métodos curtos; *guard clauses* (`Guard`); sem números mágicos (`MessageText.MaxLength`, `DefaultContextWindow`); imutabilidade com `record` e coleções somente leitura; controllers "magros"; comentários apenas onde explicam o **porquê**; testes automatizados cobrindo regras e casos de uso.

---

## 10. Referência da API

Base: `http://localhost:5080`. Cabeçalhos opcionais: `X-User-Id` (padrão `usuario.demo`) e `X-Platform` (`MinhasOperacoes` | `ModaIndustrial` | `ColetorModa`, padrão `MinhasOperacoes`).

| Método | Rota | Descrição | Respostas |
|---|---|---|---|
| `POST` | `/api/conversations` | Inicia uma conversa | `201` |
| `GET` | `/api/conversations` | Lista conversas ativas do usuário na plataforma | `200` |
| `GET` | `/api/conversations/{id}` | Obtém a conversa com o histórico | `200`, `403`, `404` |
| `POST` | `/api/conversations/{id}/messages` | Envia `{ "text": "...", "inputMode": "Text" \| "Voice" }` e recebe a resposta | `200`, `400`, `403`, `404` |
| `GET` | `/api/conversations/{id}/messages/{messageId}/export/xlsx` | Baixa a tabela da mensagem em Excel | `200`, `403`, `404` |
| `DELETE` | `/api/conversations/{id}` | Arquiva a conversa | `204`, `403`, `404` |
| `GET` | `/health` | Health check | `200` |

Exemplo de resposta de `POST /messages` (resumido):

```json
{
  "userMessage": { "id": "…", "role": "User", "text": "Qual o faturamento por mês?", "inputMode": "Text" },
  "assistantMessage": {
    "id": "…",
    "role": "Assistant",
    "text": "Aqui está o faturamento dos últimos 6 meses…",
    "table": {
      "title": "Faturamento por mês",
      "columns": ["Mês", "Pedidos", "Peças", "Faturamento (R$)"],
      "rows": [["Junho", "412", "9.870", "487.320,50"]]
    },
    "suggestions": ["Ordenar do maior para o menor", "Exportar para Excel", "Mostrar estoque crítico"]
  }
}
```

---

## 11. Como evoluir a POC

| Evolução | Onde mexer |
|---|---|
| Integrar o Singulvs real | Nova classe `IAssistantEngine` em `Infrastructure/Assistant` + registro em `DependencyInjection.cs` |
| Persistir conversas (SQL Server / Redis) | Nova implementação de `IConversationRepository` |
| Autenticação SSO/OIDC | `AddAuthentication().AddJwtBearer(...)` na API e trocar `HttpCurrentUser` para ler *claims* |
| Respostas em streaming | Endpoint SSE/SignalR na API e leitura incremental no `ConversationStore` |
| Distribuir o widget para outras plataformas | Extrair `src/app/singulvs` para uma **Angular Library** e/ou empacotar como **Web Component** com `@angular/elements` (ver `docs/ANALISE-SPIKE.md`) |
| Voz em navegadores sem Web Speech | Adaptador de STT/TTS no servidor (ex.: serviço de fala em nuvem) por trás de uma porta própria |

---

## 12. Solução de problemas

| Sintoma | Solução |
|---|---|
| "Não foi possível conectar à API do Singulvs" | Verifique se a API está rodando em `http://localhost:5080` e se o frontend foi iniciado com `npm start` (proxy) |
| Porta 5080 ou 4200 ocupada | Altere `applicationUrl` em `backend/src/Singulvs.Api/Properties/launchSettings.json` (e o `target` em `frontend/proxy.conf.json`) ou rode `npm start -- --port 4300` (e inclua a nova origem em `Cors:AllowedOrigins`) |
| Microfone não aparece | O navegador não suporta `SpeechRecognition` (ex.: Firefox). Use Chrome ou Edge |
| Microfone não funciona | Autorize o microfone no navegador; o reconhecimento exige `localhost` ou HTTPS |
| Histórico sumiu | A persistência é em memória: reiniciar a API apaga as conversas. O frontend inicia uma nova conversa automaticamente |
| `dotnet` não encontrado | Instale o .NET 8 SDK e reabra o terminal |
