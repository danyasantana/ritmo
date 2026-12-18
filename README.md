# Ritmo Fitness

Aplicação web responsiva para organizar treinos de musculação, registrar sessões e acompanhar evolução.
Interface em português (PT-BR).

![Dashboard do Ritmo Fitness](docs/screenshots/portfolio-dashboard.png)

> Captura de portfólio: dashboard com resumo da semana, último treino, ficha ativa e atalho para iniciar sessão.

## Stack

- **Backend:** ASP.NET Core 8 Web API (`src/Ritmo.Api`), em camadas (`Domain`, `Infrastructure`, `Api`)
- **Banco:** PostgreSQL
- **Frontend:** React + Vite + TypeScript + Tailwind CSS (`frontend/`)

## Pré-requisitos

- .NET SDK 8 (runtime/SDK 8; o projeto tem `TargetFramework net8.0`)
- Node.js 20+
- PostgreSQL (local ou Docker)

## Como rodar (desenvolvimento local)

### 1. Banco de dados

**Opção A (recomendada no dev local): PostgreSQL já instalado na máquina (porta `5432`)**  
`appsettings.Development.json` já aponta para `localhost:5432` (banco `ritmo`, usuário `postgres`).

Crie o banco/usuário se necessário (exemplo com `psql` local):

```bash
psql -h localhost -p 5432 -d postgres -c "CREATE ROLE postgres WITH LOGIN SUPERUSER PASSWORD 'postgres';" # se não existir
psql -h localhost -p 5432 -d postgres -c "CREATE DATABASE ritmo OWNER postgres;" # se não existir
```

**Opção B: Docker Compose (porta `5433`)**  

```bash
docker compose up -d
```

Nesse caso, rode a API usando a connection string padrão de `appsettings.json` (porta `5433`) ou ajuste `appsettings.Development.json` para `5433`.

### 2. Backend

```bash
dotnet ef database update --project src/Ritmo.Infrastructure --startup-project src/Ritmo.Api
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

## Estado atual do pivot (Fase 1)

- Navegação e identidade visual migradas para o contexto **Ritmo Fitness** (roxo, dark, responsivo).
- Domínio/API de tarefas/projetos ainda existe no backend (será substituído nas fases seguintes).
- Próximas fases: novo domínio fitness (exercícios, fichas, sessões), banco/migrações, e telas conectadas a dados reais.

## Decisões do produto (MVP)

- 6.1 = B: catálogo seed + exercícios personalizados do usuário
- 6.2 = B: sessão inicia apenas a partir de ficha
- 6.3 = A: cronômetro de descanso com aviso visual + som opcional + vibração (quando suportado)
- 6.4 = A: observação por sessão e por série
- 6.5 = A: frequência/carga/volume/evolução por exercício
- 6.6 = A: CSV + imprimir/salvar em PDF
- 6.7 = A: sem imagens de exercícios no MVP
- 6.8 = A: novo schema/migrações fitness (reset em dev)

## Licenças e custos

Somente dependências e recursos gratuitos/open-source. Nenhum serviço pago.
