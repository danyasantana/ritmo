# Fase 3 — API fitness + base de cliente frontend

> Data: 2026-12-17  
> Status: concluída no código (sem aplicar migração no banco; Postgres 5432 indisponível / sem Docker).  
> Decisões: 1=A, 2=sim, 3=sim, 4=sim.

## Backend (API)

- `WorkoutPlansController` (`/api/workout-plans`): listar, criar, detalhar, atualizar, duplicar, arquivar. Valida nome, exercícios pertencentes ao usuário ou globais, e limites de séries/descanso.
- `ScheduleController` (`/api/schedule`): GET/PUT planejamento semanal (dia 0-6, ficha opcional por dia) com validação de ownership.
- `WorkoutSessionsController` (`/api/workout-sessions`): listar, ativa, detalhe, iniciar (somente a partir de ficha; bloqueia sessão ativa duplicada; cria snapshot de exercícios/séries), atualizar observação da sessão, atualizar séries (reps/carga/status/observação) e observação do exercício, finalizar, cancelar.
- DTOs: `WorkoutPlanDtos.cs`, `ScheduleDtos.cs`, `WorkoutSessionDtos.cs` (+ Auth/Profile/Exercise já da Fase 2).

## Frontend (tipos/cliente + telas conectadas iniciais)

- `frontend/src/types.ts` e `frontend/src/api/client.ts`: reescritos para o modelo fitness.
- Removidos arquivos antigos não roteados do domínio de projetos (confirmado): `pages/Projects.tsx`, `Kanban.tsx`, `TimeTracker.tsx`, `Reports.tsx`, `timer/*`.
- Telas conectadas à API: `Exercises` (listar/buscar/filtrar/criar/editar/arquivar próprios), `WorkoutPlans` (listar/criar/duplicar/arquivar), `WorkoutPlanDetail` (montar ficha com exercícios/séries/reps/descanso/ordem), `Schedule` (planejamento semanal).

## Validação

- `dotnet build Ritmo.sln`: OK.
- `cd frontend; npm run build`: OK.

## Pendente

- Aplicar migração/seed em Postgres local 5432 quando estiver disponível.
- Próximas fases: Dashboard com treino do dia/sessão ativa, Modo treino (cronômetro descanso 6.3 + registro 6.2/6.4), Histórico/Evolução/CSV/print-PDF (6.5/6.6), perfil/config.
