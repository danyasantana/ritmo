# Fase 6 — Qualidade e publicação (parcial)

> Data: 2026-12-18
> Status: em andamento (qualidade local concluída em parte; publicação não realizada)

## Entregue nesta etapa

- **Testes automatizados de API (gratuitos, locais)** em `tests/Ritmo.Api.Tests/` (xUnit + `Microsoft.AspNetCore.Mvc.Testing` + EF Core InMemory):
  - login do admin seedado;
  - registro + login + `/me` + atualização de perfil;
  - fluxo principal fim a fim (criar exercício, criar ficha, salvar agenda, iniciar sessão, registrar séries, concluir, consultar histórico e resumo de evolução);
  - bloqueio de segunda sessão ativa (retorna conflito);
  - endpoint protegido sem token retorna `401`.
- `Program` passou a expor `public partial class Program` para testes e a não executar seed automático no ambiente `Testing`.
- Ajuste de polimento: botão **Iniciar treino** no detalhe da ficha (`frontend/src/pages/WorkoutPlanDetail.tsx`), com salvamento prévio da ficha.
- Ajuste de consistência: contexto de auth atualizado após salvar perfil (`frontend/src/auth/AuthContext.tsx`, `frontend/src/auth/authHooks.ts`, `frontend/src/pages/Profile.tsx`).
- Acessibilidade pontual: link “Pular para o conteúdo” no layout (`frontend/src/components/AppLayout.tsx`).

## Validação

- `dotnet test tests/Ritmo.Api.Tests/Ritmo.Api.Tests.csproj`: **5 passou, 0 falhou**.
- `cd frontend; npm run lint`: OK.
- `cd frontend; npm run build`: OK.
- Smoke test HTTP manual anterior (API real + Postgres local + migration/seed): OK.

## Não feito (por decisão)

- CORS segue permissivo para desenvolvimento (`AllowAnyOrigin`) — **não restringido** (decisão de ambiente/publicação).
- Nenhuma publicação na web foi realizada.
- Sem screenshots (adiados a pedido).

## Limitações

- Ambiente local usa .NET SDK 10 no PATH padrão, mas o projeto é `net8.0`; build/testes foram validados com o runtime/SDK 8 instalado (`/opt/homebrew/opt/dotnet@8`).
- Há warning MSB3277 de versão de `Microsoft.EntityFrameworkCore.Relational` no teste (por causa do range `8.0.*` no projeto de infraestrutura vs. pacote de teste); os testes passam. Se quiser, pode-se alinhar versões explicitamente.
