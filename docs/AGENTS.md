# AGENTS.md — Ritmo

Guia para agentes de IA (e humanos) trabalharem neste repositório.

## Stack
- Backend: ASP.NET Core 8 Web API (`src/`) em camadas: `Ritmo.Domain`, `Ritmo.Infrastructure`, `Ritmo.Api`.
- Banco: PostgreSQL 16 via Docker Compose (porta **5433** — há um Postgres nativo na máquina usando 5432).
- Frontend: React 19 + Vite + TypeScript + Tailwind v4 (`frontend/`), consumindo a API via proxy `/api` no dev server.

## Comandos essenciais

Backend (sempre a partir da raiz):
- `dotnet build Ritmo.sln` — compila tudo.
- `docker compose up -d` — sobe o Postgres.
- `dotnet ef migrations add <Nome>` — nova migração.
- `dotnet ef database update` — aplica migrações.
- `dotnet run --project src/Ritmo.Api` — sobe a API em http://localhost:5180 (Swagger em /swagger).

Frontend (sempre em `frontend/`):
- `npm run dev` — dev server em http://localhost:5173.
- `npm run build` — compila (tsc -b + vite build).
- `npm run lint` — oxlint.

## Padrões do projeto
- Interface e mensagens 100% em **pt-BR**.
- Identação com 4 espaços no C#; 2 espaços no TypeScript/React.
- Regras de negócio no backend; o frontend é um cliente "magro".
- Autenticação: JWT bearer + BCrypt. Seed local cria `admin@ritmo.app` / `admin123` e `dev@ritmo.app` / `dev123`.
- Papéis por projeto: Viewer (ver), Editor (editar), Admin (gerenciar).
- Não adicionar comentários ao código, salvo indicação.

## Princípios de produto
Consulte `PROJECT_DEFINITION.md` (neste diretório `docs/`) — é a fonte de verdade das premissas do produto.