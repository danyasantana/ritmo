# Fase 6 — Qualidade e publicação (concluída em âmbito local)

> Data: 2026-12-27
> Status: concluída para portfólio local. **Nenhuma publicação na web foi realizada** e nenhum serviço pago foi usado.

## Entregue nesta etapa

- **Testes automatizados de API (gratuitos, locais)** em `tests/Ritmo.Api.Tests/` (xUnit + `Microsoft.AspNetCore.Mvc.Testing` + EF Core InMemory):
  - login do admin seedado, registro + login + `/me` + perfil;
  - fluxo principal fim a fim (exercício, ficha, agenda, sessão, séries, conclusão, histórico e evolução);
  - isolamento entre usuários e snapshot imutável da ficha ao editar/arquivar;
  - duplicar/arquivar/reativar ficha (arquivar limpa a agenda) e arquivar/reativar exercício;
  - filtros de busca, grupo muscular e equipamento;
  - pausa/retomada de sessão, último registro do exercício e paginação de sessões;
  - validações de entrada (`400`), conflito de sessão ativa (`409`) e proteção sem token (`401`);
  - alteração de senha e exclusão definitiva da conta (cascade).
- **Testes de frontend (gratuitos, locais)** em `frontend/src/` (Vitest + Testing Library + jsdom): helpers de sessão, alteração/exclusão de conta e filtros de exercícios.
- **Polimentos e correções:**
  - lint em `Dashboard.tsx`, botão “Iniciar sessão”, atualização do nome no auth ao salvar perfil, skip link no layout;
  - `public partial class Program` e seed desabilitado em `Testing`;
  - versões exatas de pacotes NuGet (sem `8.0.*`), eliminando o warning MSB3277;
  - `RitmoDbContextFactory` lê configuração do ambiente em vez de fixar a porta `5433`;
  - CORS (`Cors:AllowedOrigins`), seed (`Seed:DemoUsers`) e `Jwt:Key` configuráveis por variável de ambiente, mantendo o comportamento local padrão;
  - migração `SessionPauseAndRest` (status `Paused`, `PausedAt`, `PausedDurationSeconds`, `RestSeconds` no exercício da sessão e índice único parcial de sessão ativa por usuário);
  - tempo decorrido, pausa/retomada, intervalo da ficha no cronômetro, último registro por exercício e salvamento automático das séries;
  - alteração de senha e exclusão de conta na tela de Perfil;
  - desarquivamento de fichas/exercícios e gráfico de repetições ao lado da carga.
- **Documentação:** `README.md`, `PROJECT_DEFINITION.md`, `docs/GUIA_PUBLICACAO.md` e `frontend/README.md` atualizados; paleta da especificação alinhada ao tema roxo.
- **Screenshots de portfólio:** `docs/screenshots/` com 4 PNGs 1600x900 (dashboard, ficha, sessão em andamento, evolução) + cópia usada no `README.md`.
- **Repositório:** commit do MVP enviado a `github.com/danyasantana/ritmo`, sem caches ou arquivos sensíveis versionados (`.gitignore` ignora `**/appsettings.Development.json`).

## Validação

- `dotnet build Ritmo.sln`: **0 warnings, 0 errors**.
- `dotnet test tests/Ritmo.Api.Tests/Ritmo.Api.Tests.csproj`: **12 passou, 0 falhou**.
- `cd frontend; npm run lint`: OK; `npm run test:run`: **8 passou, 0 falhou**; `npm run build`: OK; `npm audit`: **0 vulnerabilidades**.
- Smoke test HTTP local + migração aplicada no PostgreSQL local: OK.

## Não feito (por decisão)

- **Publicação na web / hospedagem:** não realizada e não desejada neste momento; `docs/GUIA_PUBLICACAO.md` permanece apenas como orientação futura.
- **CORS restrito, chave JWT obrigatória fora do dev e seed desabilitado por padrão:** deixados configuráveis com o padrão local atual preservado (decisão do usuário).
- **Serviços pagos:** nenhum.

## Limitações do ambiente

- O .NET SDK 10 aparece primeiro no PATH padrão, mas o projeto é `net8.0`; build/testes foram validados com o SDK 8 em `/opt/homebrew/opt/dotnet@8`.
