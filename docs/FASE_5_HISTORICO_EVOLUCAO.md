# Fase 5 — Histórico e evolução (Ritmo Fitness)

> Data: 2026-12-17  
> Decisões aplicadas: 6.5=A (frequência, carga/volume, melhores marcações, cards) e 6.6=A (CSV + Imprimir/Salvar como PDF via impressão).

## Backend

- `GET /api/history` (`src/Ritmo.Api/Controllers/HistoryController.cs`):
  - filtros por período (`from`/`to`) e ficha (`workoutPlanId`);
  - paginação (`page`, `pageSize` limitado a 1–100) via `PagedResult<T>`;
  - somente dados do usuário autenticado; exclui sessões em andamento;
  - resumo por sessão com exercícios, séries concluídas/total e volume (DTO, sem expor entidades).
- `GET /api/progress/summary` (`src/Ritmo.Api/Controllers/ProgressController.cs`):
  - cards: sessões concluídas, volume, séries, tempo médio, sessões na semana/mês;
  - frequência semanal (8 semanas) e mensal (6 meses), com zeros preenchidos;
  - volume/carga/reps e melhor carga/reps por exercício;
  - comparação últimos 28 dias vs. 28 dias anteriores.
- `GET /api/progress/exercises/{exerciseId}`: histórico pontual por exercício, respeitando exercícios globais/próprios e o usuário autenticado.
- `src/Ritmo.Api/Services/WorkoutMetrics.cs`: consolidação das métricas de séries concluídas (reps, volume, melhor carga/reps e início da semana).
- DTOs em `src/Ritmo.Api/Contracts/HistoryDtos.cs` e `ProgressDtos.cs`.

## Frontend

- `frontend/src/pages/History.tsx`: lista cronológica paginada, filtros de período/ficha, detalhe expansível da sessão (exercícios e séries), exportação CSV e relatório para impressão.
- `frontend/src/pages/Progress.tsx`: cards de resumo, gráficos simples de frequência semanal/mensal, comparação entre períodos, ranking por exercício e histórico de carga/repetições do exercício selecionado; CSV e impressão.
- `frontend/src/lib/csv.ts`: gerador de CSV com BOM, delimitador `;` e escaping (sem bibliotecas pagas).
- `frontend/src/index.css`: layout de impressão (`.print-area`) com CSS A4, escondendo o restante da interface; “Salvar como PDF” é feito pelo navegador.
- `frontend/src/types.ts` e `frontend/src/api/client.ts` ampliados para os novos contratos.

## Validação

- `dotnet build Ritmo.sln`: OK (0 erros, 0 avisos).
- `cd frontend; npm run build`: OK.
- `cd frontend; npm run lint`: OK.

## Limitações

- Postgres local `localhost:5432` segue indisponível e `dotnet-ef` não está instalado: nada foi aplicado/resetado no banco, sem Docker.
- Fluxo não testado ponta a ponta contra dados reais; relatórios usam os dados já registrados nas sessões concluídas.
