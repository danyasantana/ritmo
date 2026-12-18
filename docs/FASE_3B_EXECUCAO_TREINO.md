# Fase 3 (continuação) — Perfil, Dashboard e Modo Treino

> Data: 2026-12-17

## Entregue

- **Perfil real** (`frontend/src/pages/Profile.tsx`): GET/PUT `/api/profile` (nome, unidade kg/lb, preferências de som/vibração do descanso).
- **Dashboard real** (`frontend/src/pages/Dashboard.tsx`): treino do dia pela agenda, sessão ativa (continuar), início de treino por ficha (6.2), resumo semanal e últimas sessões.
- **Modo treino** (`frontend/src/pages/WorkoutSession.tsx`): carrega sessão, registra reps/carga/status/observação por série e observação por exercício/sessão (6.4), salva no backend, conclui/cancela sessão.
- **Cronômetro de descanso (6.3=A)**: iniciar/pausar/reiniciar/zerar, aviso visual, som opcional via Web Audio e vibração quando suportada (`navigator.vibrate`), com preferências vindas do perfil.
- **Fichas**: ação "Iniciar treino" adicionada em `WorkoutPlans.tsx` (respeita sessão ativa existente).

## Validação

- `cd frontend; npm run lint`: OK.
- `cd frontend; npm run build`: OK.
- `dotnet build Ritmo.sln`: OK (não reexecutado nesta etapa; backend sem mudanças).

## Limitações

- Sem Postgres local ativo/sem Docker: fluxo não testado end-to-end contra banco.
- Histórico/Evolução/CSV/print ainda pendentes (fases seguintes).
