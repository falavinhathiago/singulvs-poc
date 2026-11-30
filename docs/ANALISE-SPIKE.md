# Spike — Disponibilização do Singulvs em plataformas WebApp

**Contexto:** o assistente conversacional Singulvs foi desenvolvido para ser chamado pelo TOTVS Moda dentro do Uniface (épico DVAIND-20516). O Uniface limita a interação com o usuário; a disponibilização em WebApps pode permitir experiências mais flexíveis, inclusive em dispositivos móveis.

**Plataformas elegíveis (em ordem):** 1) Minhas Operações, 2) Moda Industrial, 3) Coletor.Moda.

**Natureza do documento:** análise e recomendação técnica. A implementação da integração e das capacidades listadas **não** faz parte do escopo da spike; as funcionalidades adicionais são **possibilidades a avaliar**, não requisitos aprovados. A POC deste repositório serve apenas para validar a experiência e a arquitetura propostas.

---

## 1. Premissas

| # | Premissa | Como validar |
|---|---|---|
| P1 | O Singulvs (ou seu backend) pode ser exposto por uma API HTTP chamável fora do Uniface | Confirmar com o time responsável pelo Singulvs |
| P2 | As três plataformas são aplicações web (ou WebViews) capazes de carregar JavaScript de terceiros/compartilhado | Levantar a stack de cada plataforma (framework, versão, CSP, empacotamento mobile) |
| P3 | Existe (ou existirá) um mecanismo de identidade comum (SSO/OIDC) que permita propagar o usuário para a API do assistente | Confirmar com arquitetura/segurança |
| P4 | As respostas do assistente podem ser estruturadas (texto + dados tabulares + sugestões) | Validar o contrato de saída atual do Singulvs |
| P5 | A conversa é independente da tela atual: o assistente **não** precisa ler nem manipular a operação em andamento | Premissa definida no escopo da spike |

---

## 2. Alternativas de arquitetura avaliadas

### 2.1. Frontend (como o assistente aparece em cada plataforma)

| Alternativa | Descrição | Prós | Contras |
|---|---|---|---|
| **A. Componente nativo em cada plataforma** | Cada time implementa sua UI de chat consumindo a API | Integração visual máxima | Triplica esforço, comportamento divergente, manutenção cara |
| **B. Angular Library (npm)** | Widget publicado como biblioteca Angular | Reuso real, tipagem, tree-shaking, DI do Angular | Só serve a hosts Angular; acoplamento de versão do Angular |
| **C. Web Component (`@angular/elements`)** | Widget compilado como Custom Element `<singulvs-assistant>` | Agnóstico de framework (Angular, React, Uniface Web, HTML puro), isolamento por Shadow DOM, um único artefato | Bundle maior se o host não for Angular; integração de tema via CSS variables; atenção a zone.js / versão |
| **D. Micro-frontend via iframe** | App de chat hospedada separadamente e embutida em `iframe` | Isolamento total (CSS, JS, deploy independente), funciona em qualquer host | Comunicação via `postMessage`, UX de sobreposição e responsividade mais difícil, permissões de microfone/download exigem atributos `allow`, acessibilidade e foco mais complexos |
| **E. Module Federation** | Widget carregado em runtime como remote | Deploy independente com integração nativa | Exige que todos os hosts usem bundler compatível; complexidade operacional |

### 2.2. Backend (como o assistente é exposto)

| Alternativa | Descrição | Avaliação |
|---|---|---|
| **1. Chamada direta do frontend ao Singulvs** | Cada WebApp chama o serviço do assistente | Expõe credenciais/endpoints, sem ponto central de segurança, contexto e auditoria |
| **2. BFF/API dedicada do assistente (recomendada)** | API própria (C#/.NET) entre as plataformas e o Singulvs | Ponto único de autenticação, autorização, auditoria, contexto de conversa, geração de Excel, rate limiting e adaptação de contratos |
| **3. Integração via backend de cada plataforma** | Cada backend repassa as chamadas | Duplicação de lógica; útil apenas se houver restrição de rede |

---

## 3. Arquitetura recomendada

```mermaid
flowchart TB
    subgraph Hosts["Plataformas hospedeiras"]
        MO["Minhas Operações"]
        MI["Moda Industrial"]
        CM["Coletor.Moda (mobile / WebView)"]
    end

    subgraph Widget["Widget Singulvs (compartilhado)"]
        LIB["Angular Library<br/>(hosts Angular)"]
        WC["Web Component<br/>(demais hosts)"]
    end

    MO --> LIB
    MI --> WC
    CM --> WC

    LIB --> API
    WC --> API

    subgraph API["API do Assistente (.NET, Clean Architecture)"]
        UC["Casos de uso<br/>conversa, contexto, exportação"]
        PORTS["Portas: IAssistantEngine, IConversationRepository, ISpreadsheetExporter"]
    end

    API --> SING["Singulvs (motor atual)"]
    API --> DB[("Persistência das conversas<br/>SQL Server / Redis")]
    API --> IDP["SSO / OIDC"]
```

> O mapeamento plataforma → Library/Web Component acima é ilustrativo; depende do levantamento da stack de cada plataforma (P2).

**Decisões:**

1. **Uma API do assistente compartilhada** pelas três plataformas (alternativa backend 2), em .NET com Clean Architecture/DDD — como na POC. A plataforma de origem é um atributo da conversa (`Platform`), permitindo regras, métricas e permissões por plataforma.
2. **Um único widget**, desenvolvido em Angular e distribuído em dois formatos a partir do mesmo código:
   - **Angular Library** para hosts Angular (melhor integração e menor bundle);
   - **Web Component** para hosts não Angular ou WebViews.
   - **iframe** fica como alternativa de contingência para hosts com restrições severas (ex.: CSP rígida, conflito de versões).
3. **Contrato de integração mínimo com o host** (`SINGULVS_CONFIG` na POC): URL da API, provedor de token/usuário e identificação da plataforma. O widget **não** conhece telas nem rotas do host (atende P5).
4. **Motor do assistente atrás de uma porta (`IAssistantEngine`)**: a API pode evoluir de um adaptador para o Singulvs atual para outros motores sem impactar as plataformas.

**Conclusão sobre compartilhamento:** a solução **pode ser compartilhada** (API + widget). Abordagens específicas serão necessárias apenas na **camada de integração**: empacotamento (Library vs. Web Component), autenticação do host, tema visual e particularidades mobile do Coletor.Moda (tela cheia, teclado virtual, permissões de microfone em WebView).

---

## 4. Experiência de interação durante a navegação

| Requisito | Solução proposta (validada na POC) | Observações |
|---|---|---|
| Abrir, minimizar, expandir, ocultar sem interromper a operação | Widget flutuante não modal (`aria-modal="false"`) com estados `closed`, `open`, `expanded`, `minimized`, `hidden`; atalhos <kbd>Alt</kbd>+<kbd>S</kbd> e <kbd>Esc</kbd> | Nenhum estado bloqueia o conteúdo do host; o atalho deve ser validado para não conflitar com atalhos existentes |
| Preservar estado e contexto ao alternar | Widget fora da área roteada; estado em serviço singleton; estado visual em `sessionStorage`; id da conversa em `localStorage`; histórico persistido na API | Em hosts multi-página (sem SPA), a restauração via API garante continuidade após recarregar |
| Independência entre conversa e tela atual | Widget recebe apenas usuário/plataforma; não lê DOM nem rota do host | Integrações com recursos da plataforma (seção 5.6) seriam opt-in e explícitas |
| Navegação | Respostas não navegam o host automaticamente | Eventuais *deep links* sugeridos pelo assistente devem ser ações explícitas do usuário |
| Desempenho | Lazy loading do widget (carregar o bundle só no primeiro clique), `OnPush`/Signals, paginação/virtualização para tabelas grandes | Medir impacto no *bundle* inicial de cada host |
| Acessibilidade | `role="log"` + `aria-live="polite"`, foco gerenciado, contraste, navegação por teclado, `prefers-reduced-motion`, rótulos em todos os botões | Validar com leitor de tela (NVDA/VoiceOver) e WCAG 2.1 AA |
| Dispositivos móveis | Abaixo de 768 px o painel ocupa a tela inteira; lançador respeita *safe areas*; tabelas com rolagem horizontal | Coletor.Moda: validar teclado virtual, orientação, leitores de código de barras e uso com luvas/tela pequena |

---

## 5. Viabilidade das capacidades

### 5.1. Comandos de voz

| Abordagem | Viabilidade | Considerações |
|---|---|---|
| **Web Speech API** no navegador (usada na POC) | Alta em Chrome/Edge; parcial em Safari; sem reconhecimento no Firefox | Custo zero; em alguns navegadores o áudio é processado por serviço do fornecedor do navegador (avaliar LGPD); requer HTTPS e permissão de microfone |
| **STT/TTS no servidor** (serviço de fala em nuvem ou on-premise) | Alta, independe do navegador | Custo por uso, latência, captura de áudio via `MediaRecorder`, controle sobre dados e vocabulário do domínio (referências, cores, tamanhos) |
| **Leitura de respostas (TTS)** | `speechSynthesis` amplamente suportado | Qualidade de voz varia por SO; respostas com tabelas devem ter resumo falado |

**Recomendação:** começar com Web Speech API com detecção de suporte (degradação elegante, como na POC) e manter uma porta para trocar por STT/TTS no servidor se houver requisitos de precisão, privacidade ou suporte a navegadores.

### 5.2. Tabelas a partir das respostas

Viável. Requer que o Singulvs devolva **dados estruturados** (colunas + linhas, tipos) em vez de texto formatado. Para grandes volumes: paginação no servidor e virtualização no cliente. Na POC: `TabularData` (domínio) → `TableDto` → `DataTableComponent`.

### 5.3. Planilhas Excel

| Abordagem | Prós | Contras |
|---|---|---|
| **Servidor (ClosedXML/OpenXML)** — usada na POC | Formatação rica, tipos numéricos, auditoria, controle de permissão, não pesa no bundle | Ida ao servidor; armazenar ou regenerar o resultado |
| Cliente (bibliotecas JS de planilha) | Offline, sem custo de servidor | Aumenta o bundle; avaliar licenças e manutenção da biblioteca |

**Recomendação:** geração no servidor (mais segura e consistente entre plataformas). CSV/JSON podem ser gerados no cliente.

### 5.4. Respostas estruturadas e exportação

Definir um **contrato versionado** de resposta (ex.: `text`, `table`, `suggestions`, futuramente `chart`, `actions`), validado por schema. Exportações: Excel (servidor), CSV/JSON (cliente), cópia para a área de transferência.

### 5.5. Manutenção de contexto e sugestões

- **Contexto**: conversa persistida no servidor; a API envia ao motor uma **janela de contexto** (`ContextWindow`, últimas N mensagens) — controle de custo/tamanho e base para sumarização futura.
- **Sugestões**: cada resposta pode trazer próximas perguntas/ações; o widget as exibe como *chips*.
- **Retenção**: definir política de expiração/arquivamento (LGPD).

### 5.6. Integração com recursos das plataformas

Possibilidades (sujeitas a análise de permissões, segurança e viabilidade): abrir telas por *deep link*, pré-preencher filtros, compartilhar resultado, usar câmera/leitor no Coletor.Moda.

**Recomendação:** modelo **explícito e opt-in** — o host registra "ações" permitidas (contrato de eventos/`CustomEvent` ou `postMessage`), o assistente apenas **sugere**, e o usuário confirma. O assistente nunca executa operações de negócio implicitamente e sempre respeita as permissões do usuário na plataforma.

---

## 6. Segurança

- Autenticação via token do SSO da plataforma (OIDC/JWT) propagado à API; nenhuma credencial do Singulvs no frontend.
- Autorização por usuário/empresa/plataforma em todas as consultas (na POC: verificação de dono da conversa → `403`).
- Dados respondidos devem respeitar as permissões do usuário no ERP (o motor deve consultar dados no contexto do usuário).
- Proteção contra *prompt injection* e vazamento de dados entre empresas/tenants.
- LGPD: retenção, anonimização de logs, consentimento para voz.
- CSP dos hosts: permitir o domínio da API e, se aplicável, o script do Web Component.
- Rate limiting, auditoria (eventos de domínio) e observabilidade (logs, métricas, *tracing*).

---

## 7. Desafios, dependências e limitações

| Tipo | Item |
|---|---|
| Dependência | Disponibilidade de uma API do Singulvs desacoplada do Uniface (P1) |
| Dependência | SSO/OIDC comum entre plataformas (P3) |
| Dependência | Levantamento da stack, CSP e ciclo de deploy de cada plataforma (P2) |
| Desafio | Respostas estruturadas e consistentes do motor (P4) |
| Desafio | Versão do Angular divergente entre hosts (mitigada pelo Web Component) |
| Desafio | Conflito de estilos/atalhos com o host (mitigado por Shadow DOM, prefixos e CSS variables) |
| Limitação | Reconhecimento de voz no navegador depende do navegador/SO |
| Limitação | WebViews mobile podem bloquear microfone, downloads ou `localStorage` |
| Limitação | Tabelas muito grandes exigem paginação/virtualização |

---

## 8. Riscos

| Risco | Probabilidade | Impacto | Mitigação |
|---|---|---|---|
| Singulvs fortemente acoplado ao Uniface | Média | Alto | Validar P1 cedo; criar adaptador na API |
| Respostas não estruturadas impedem tabelas/Excel | Média | Alto | Definir contrato de saída com o time do Singulvs |
| Exposição indevida de dados entre usuários/empresas | Baixa | Muito alto | Autorização na API, testes de segurança, revisão de LGPD |
| Baixa adoção do recurso de voz por suporte irregular | Média | Médio | Degradação elegante; avaliar STT no servidor |
| Impacto de desempenho no host | Baixa | Médio | Lazy loading do widget, medição de *bundle* |
| Divergência de UX entre plataformas | Média | Médio | Widget único e *design tokens* compartilhados |

---

## 9. Pontos em aberto

1. Qual é o contrato atual de entrada/saída do Singulvs e onde ele roda?
2. Qual a stack exata (framework/versão) de Minhas Operações, Moda Industrial e Coletor.Moda? O Coletor.Moda roda em navegador, PWA ou WebView nativa?
3. Existe SSO comum? Quais *claims* identificam usuário, empresa e permissões?
4. Onde as conversas devem ser persistidas e por quanto tempo?
5. Há requisitos de uso offline (relevante para o Coletor.Moda)?
6. Quais ações do host poderiam ser expostas ao assistente (seção 5.6) e quem aprova?
7. Voz: há restrições de privacidade para processar áudio em serviços externos?
8. Quais métricas de sucesso (adoção, tempo de resposta, satisfação)?

---

## 10. Próximos passos sugeridos

1. Validar as premissas P1–P4 com os times do Singulvs, das plataformas e de segurança.
2. Definir o **contrato de resposta estruturada** (texto, tabela, sugestões) e versioná-lo.
3. Implementar o adaptador `IAssistantEngine` para o Singulvs real e persistência das conversas.
4. Integrar autenticação SSO na API e no widget.
5. Extrair o widget para Angular Library + Web Component e realizar um piloto em **Minhas Operações** (prioridade 1).
6. Testes de acessibilidade, desempenho e mobile; em seguida, expandir para Moda Industrial e Coletor.Moda.
7. Reavaliar voz (navegador vs. servidor) com base nos dados do piloto.

---

## 11. Relação com a POC

| Item da análise | Artefato na POC |
|---|---|
| API compartilhada com Clean Architecture/DDD | `backend/src/*` |
| Porta para o motor do assistente | `IAssistantEngine` + `MockSingulvsAssistantEngine` |
| Contexto de conversa | `Conversation.ContextWindow`, `SortPreviousTableIntent` |
| Excel no servidor | `ClosedXmlSpreadsheetExporter` |
| Widget independente da tela | `frontend/src/app/singulvs` + `SINGULVS_CONFIG` |
| Estados de interação e persistência | `WidgetStateStore`, `ConversationStore` |
| Voz | `SpeechService` |
| Plataforma como atributo da conversa | `Platform` (domínio) + cabeçalho `X-Platform` |
