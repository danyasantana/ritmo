# Ritmo Fitness

Aplicação web responsiva para organizar treinos de musculação, registrar sessões e acompanhar evolução.
Interface 100% em português (PT-BR), tema escuro com acento roxo e foco em uso no celular.

![Dashboard do Ritmo Fitness](docs/screenshots/portfolio-dashboard.png)

> Captura de portfólio: dashboard com resumo da semana, último treino, ficha do dia e atalho para iniciar sessão. Outros prints em `docs/screenshots/`.

## Stack

- **Backend:** ASP.NET Core 8 Web API (`src/Ritmo.Api`), em camadas (`Ritmo.Domain`, `Ritmo.Infrastructure`, `Ritmo.Api`)
- **Banco:** PostgreSQL + EF Core (migrações em `src/Ritmo.Infrastructure/Data/Migrations`)
- **Frontend:** React + Vite + TypeScript + Tailwind CSS v4 (`frontend/`)
- **Auth:** JWT bearer + BCrypt
- **Testes:** xUnit + `Microsoft.AspNetCore.Mvc.Testing` (API) e Vitest + Testing Library (frontend)

Somente dependências gratuitas/open-source. **Este repositório é um projeto de portfólio local; não há publicação na web nem serviços pagos.**

## Pré-requisitos

- .NET SDK 8 (`net8.0`)
- Node.js 20+
- PostgreSQL 16+ (local na porta `5432` ou Docker Compose na porta `5433`)

## Como rodar (desenvolvimento local)

### 1. Banco de dados

Por padrão, `src/Ritmo.Api/appsettings.json` aponta para `localhost:5433` (Docker Compose):

```bash
docker compose up -d
dotnet ef database update --project src/Ritmo.Infrastructure --startup-project src/Ritmo.Api
```

Se usar PostgreSQL nativo na porta `5432`, defina a connection string por variável de ambiente (não é preciso versionar arquivo de configuração local):

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=ritmo;Username=postgres;Password=postgres"
dotnet ef database update --project src/Ritmo.Infrastructure --startup-project src/Ritmo.Api
```

> `src/Ritmo.Api/appsettings.Development.json` é ignorado pelo Git (`.gitignore`). Você também pode criá-lo localmente com a connection string do seu ambiente; `RitmoDbContextFactory` e a API leem `appsettings.json`, `appsettings.Development.json` e variáveis de ambiente.

No startup, a API aplica as migrações e semeia o catálogo base (16 exercícios globais). Os usuários demo são criados apenas em `Development`/`Testing` com `Seed:DemoUsers=true` (padrão local).

**Credenciais de demo (uso local):**

| E-mail | Senha |
|---|---|
| `admin@ritmo.app` | `admin123` |
| `dev@ritmo.app` | `dev123` |

### 2. Backend

```bash
dotnet run --project src/Ritmo.Api
```

API em http://localhost:5180 — Swagger em http://localhost:5180/swagger.

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
```

App em http://localhost:5173. O dev server repassa `/api` para a API local.

## Funcionalidades do MVP

- **Conta e perfil:** registro, login, `/auth/me`, alteração de senha, exclusão definitiva da conta, nome, unidade `kg`/`lb` e preferências de som/vibração do descanso.
- **Exercícios:** catálogo base + exercícios personalizados (criar, editar, arquivar/reativar), busca e filtros por grupo muscular e equipamento.
- **Fichas:** criar, editar, duplicar, reordenar, arquivar/reativar, séries/reps/descanso/observação por exercício; arquivar remove a ficha da agenda.
- **Agenda:** associar fichas aos dias da semana, visão semanal e mensal com sessões realizadas.
- **Modo treino:** sessão a partir de ficha (snapshot imutável), tempo decorrido, pausar/retomar, registro por série (reps/carga/status/obs com salvamento automático), último registro do exercício, cronômetro de descanso usando o intervalo da ficha (visual + som Web Audio + vibração), finalizar/cancelar e retomada após reload.
- **Histórico e evolução:** paginação, filtros por período/ficha, detalhe da sessão, frequência semanal/mensal, comparação de períodos, gráficos de carga e repetições, volume (`repetições × carga`), CSV e imprimir/PDF.

## Configuração (sem segredo versionado)

Todas as configurações podem ser sobrescritas por variáveis de ambiente:

| Chave | Padrão local | Finalidade |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | `localhost:5433`, DB `ritmo` | Conexão com PostgreSQL |
| `Jwt__Key` | chave `dev-only-key-...` em `appsettings.json` | Assinatura do JWT |
| `Cors__AllowedOrigins__0`, … | vazio (`AllowAnyOrigin`) | Origens permitidas no CORS |
| `Seed__DemoUsers` | `true` | Cria usuários demo quando não há usuários no banco |

Fora de `Development`/`Testing`, o startup falha imediatamente se `Jwt:Key` ainda usar o valor padrão, se `Seed:DemoUsers` for `true` ou se `Cors:AllowedOrigins` estiver vazio. Em `Development`/`Testing`, o padrão local permanece intacto e apenas registra um aviso sobre a chave de desenvolvimento.

O login é limitado a 15 tentativas por minuto por IP (`429` com mensagem em PT-BR).

## Decisões de consistência

- **Carga:** o banco armazena sempre em **kg** (canônico, `numeric(10,4)`). A conversão de/para `lb` arredonda a 4 casas na ida e a 2 casas só na saída, preservando o valor digitado no ida-e-volta (inclusive volume e melhor carga).
- **Fuso:** agregações semanais/mensais, filtros de histórico e datas usam `America/Sao_Paulo`; os instants continuam salvos em UTC.
- **Cronômetros:** tempo decorrido e descanso são calculados por timestamp (âncora/instante final), sem acumular atraso quando a aba fica inativa.
- **Volume:** soma apenas séries com status `Concluída`, tanto na API quanto no frontend.

## Testes e validação

```bash
dotnet build Ritmo.sln
dotnet test tests/Ritmo.Api.Tests/Ritmo.Api.Tests.csproj

cd frontend
npm run lint
npm run test:run
npm run build
```

- API: **30 testes** (fluxo principal, isolamento entre usuários, snapshot da ficha, duplicação/arquivamento, filtros, pausa/retomada, último registro, paginação, validações, senha e exclusão de conta, fuso, conversão de carga, seed e guardas de ambiente, rate limit, precisão de carga e índice de sessão ativa).
- Frontend: **11 testes** (helpers de sessão, cronômetros, perfil e filtros de exercícios).
- CI: `.github/workflows/ci.yml` executa build/testes do backend e lint/testes/build/audit do frontend em cada push/PR para `main`.

## Documentação

- `docs/PROJECT_DEFINITION.md` — premissas e decisões do produto.
- `docs/Ritmo_Fitness_Especificacao_Produto.md` — especificação funcional completa.
- `docs/` — relatórios de fase, guia de publicação (orientação futura, nada publicado) e screenshots de portfólio.
