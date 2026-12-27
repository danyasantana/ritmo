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

A API aplica as migrações e cria o seed local (16 exercícios do catálogo + usuários demo) no startup, desde que `Seed:DemoUsers` não seja `false`.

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
| `Jwt__Key` | chave `dev-only-key-...` em `appsettings.json` | Assinatura do JWT (troque via ambiente fora do dev) |
| `Cors__AllowedOrigins__0`, … | vazio (`AllowAnyOrigin`) | Origens permitidas no CORS |
| `Seed__DemoUsers` | `true` | Cria usuários demo quando não há usuários no banco |

O startup registra um aviso quando `Jwt:Key` ainda usa o valor padrão de desenvolvimento.

## Testes e validação

```bash
dotnet build Ritmo.sln
dotnet test tests/Ritmo.Api.Tests/Ritmo.Api.Tests.csproj

cd frontend
npm run lint
npm run test:run
npm run build
```

- API: **12 testes** (fluxo principal, isolamento entre usuários, snapshot da ficha, duplicação/arquivamento, filtros, pausa/retomada, último registro, paginação, validações, senha e exclusão de conta).
- Frontend: **8 testes** (helpers de sessão, perfil e filtros de exercícios).

## Documentação

- `PROJECT_DEFINITION.md` — premissas e decisões do produto.
- `Ritmo_Fitness_Especificacao_Produto.md` — especificação funcional completa.
- `docs/` — relatórios de fase, guia de publicação (orientação futura, nada publicado) e screenshots de portfólio.
