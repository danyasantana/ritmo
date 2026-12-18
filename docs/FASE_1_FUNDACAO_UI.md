# Fase 1 — Fundação visual e navegação (Ritmo Fitness)

> Data: 2026-12-17  
> Status: concluída.  
> Restrições atendidas: recursos gratuitos/open-source; acento roxo preservado; Docker não utilizado.

## Alterações entregues

### Identidade e shell
- `frontend/index.html`: título atualizado para **Ritmo Fitness — Treine no seu ritmo** (encoding PT-BR corrigido).
- `frontend/src/components/AppLayout.tsx`: navegação fitness (Dashboard, Meus treinos, Exercícios, Calendário, Histórico, Evolução, Perfil), logo/copy atualizados, mobile nav com botão central de Exercícios, mini-navegação e logout mantidos.
- `frontend/src/pages/Login.tsx` e `Register.tsx`: copy fitness e acesso rápido local (admin/dev) mantido apenas em `import.meta.env.DEV`.

### Rotas e páginas
- `frontend/src/main.tsx`: rotas substituídas por `/`, `/treinos`, `/treinos/:planId`, `/exercicios`, `/calendario`, `/treino/:sessionId`, `/historico`, `/evolucao`, `/perfil` e `*` (404). Rotas antigas (`/projetos`, `/tempo`, `/relatorios`) não são mais usadas pelo app.
- Páginas novas/reescritas: `Exercises`, `History`, `Progress`, `Profile`, `Schedule`, `WorkoutPlanDetail`, `WorkoutPlans`, `WorkoutSession`, `Dashboard` e `NotFound`.

### Configuração e documentação
- `src/Ritmo.Api/appsettings.Development.json`: connection string local ajustada para PostgreSQL na porta `5432` (decisão 1=A). `docker-compose.yml` não foi alterado.
- `README.md` e `PROJECT_DEFINITION.md`: atualizados para o produto Ritmo Fitness e as decisões do MVP (decisão 4=sim).

### Limpeza de lint sem remover arquivos
- `frontend/src/auth/authHooks.ts`: contexto/hook de autenticação extraídos de `AuthContext.tsx` (evita aviso de Fast Refresh).
- `frontend/src/timer/timerHooks.ts`: contexto/hook de timer extraídos de `TimerContext.tsx`.
- `TimerContext.tsx`, `Projects.tsx`: ajustes para eliminar avisos de `set-state-in-effect`/`purity` sem alterar comportamento.

## Validação

- `dotnet build Ritmo.sln`: OK (0 erros, 0 avisos).
- `cd frontend; npm run build`: OK.
- `cd frontend; npm run lint`: OK (0 avisos).

## Próximo passo

Fase 2 — substituir o domínio e o schema (novas entidades fitness, migração inicial, seed e `Program.cs`). A aplicação/migração no banco local depende da execução do Postgres na porta 5432; nenhuma ação Docker foi realizada.
