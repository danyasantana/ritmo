# Fase 0 — Auditoria e preparação do pivot (Ritmo Fitness)

> Data: 2026-12-17  
> Status: Fase 0 (auditoria) concluída em modo de análise/documentação.  
> Restrição: usar somente coisas gratuitas/open-source. Sem Docker/Docker Compose nesta máquina.

## 1. Contexto e decisões travadas

- Pivot confirmado: substituir o domínio atual (tarefas/projetos/horas em equipe) pelo produto **Ritmo Fitness** (praticante individual).
- Spec de referência: `Ritmo_Fitness_Especificacao_Produto.md`.
- Decisões: `6.1=B, 6.2=B, 6.3=A, 6.4=A, 6.5=A, 6.6=A, 6.7=A, 6.8=A`.
- Diretriz visual: manter acento roxo (tokens `pulse-*`).
- Sem dependências/serviços pagos.

## 2. Estado atual (inventário)

### Backend (ASP.NET Core 8 / EF Core / PostgreSQL)
- Solution: `Ritmo.sln`.
- Projetos: `src/Ritmo.Domain`, `src/Ritmo.Infrastructure`, `src/Ritmo.Api`.
- Domínio atual (`src/Ritmo.Domain/Models`): `User.cs`, `Project.cs`, `ProjectMember.cs`, `BoardColumn.cs`, `TaskItem.cs`, `TimeEntry.cs`.
- Enum: `src/Ritmo.Domain/Enums/ProjectRole.cs`.
- DbContext: `src/Ritmo.Infrastructure/Data/RitmoDbContext.cs` (tabelas users/projects/project_members/board_columns/tasks/time_entries).
- Seed: `src/Ritmo.Infrastructure/Data/DbSeeder.cs` (admin/dev + projeto demo + tarefas + time entry).
- Migrações existentes: `20260924040956_InitialCreate` (+ snapshot).
- Auth: JWT + BCrypt (`AuthController`, `JwtService`, `PasswordHasher`).
- Controllers de domínio: `ProjectsController.cs`, `TimeEntriesController.cs`, `ReportsController.cs`.
- DTOs: `Contracts/AuthDtos.cs`, `ProjectDtos.cs`, `TaskDtos.cs`, `TimeEntryDtos.cs`, `ReportDtos.cs`.
- Config DB: `src/Ritmo.Api/appsettings.json` aponta para `Host=localhost;Port=5433;Database=ritmo;Username=postgres;Password=postgres`.

### Frontend (React + Vite + TS + Tailwind v4)
- Rotas (`frontend/src/main.tsx`): `/login`, `/registro`, `/`, `/projetos`, `/projetos/:projectId/kanban`, `/tempo`, `/relatorios`, `*`.
- Páginas: `Dashboard.tsx`, `Projects.tsx`, `Kanban.tsx`, `TimeTracker.tsx`, `Reports.tsx`, `Login.tsx`, `Register.tsx`, `NotFound.tsx`.
- Shell: `components/AppLayout.tsx` (nav + mini-timer flutuante).
- Estado timer: `timer/TimerContext.tsx` (stopwatch por tarefa, start/stop via API).
- API client/tipos: `api/client.ts`, `types.ts` (modelo projeto/tarefa/time entry/relatório).
- UI base reutilizável: `components/ui.tsx`, tokens dark/roxo em `index.css`.

### Validação do estado atual (Fase 0)
- `dotnet build Ritmo.sln`: OK (0 erros, 0 avisos).
- `cd frontend; npm run build`: OK.

## 3. Mapa de reaproveitamento

### Reaproveitar direto (baixo risco)
- Infra/stack: .NET 8, EF Core, PostgreSQL, JWT, BCrypt, Swagger, Vite/React/TS/Tailwind.
- UI base: `components/ui.tsx`, `index.css` (tokens roxo), `components/ProtectedRoute.tsx`, padrão de layout responsivo.
- Auth base: `AuthController` (adaptar), `JwtService`, `PasswordHasher`, `ClaimsPrincipalExtensions`, `AuthContext`.
- Padrões: cliente API com `ApiError`, gráficos SVG/CSS, skeleton/empty/toast.

### Adaptar
- `AppLayout.tsx`: nova navegação fitness + manter mini-timer flutuante.
- `TimerContext.tsx`: de stopwatch de tarefa para cronômetro de descanso (countdown/pausa/reiniciar/aviso visual+som opcional+vibração) + suporte a sessão em andamento.
- `Dashboard.tsx`: treino do dia, iniciar treino (por ficha), resumo semanal, últimas sessões.
- `Reports.tsx`: dividir/adaptar para Histórico + Evolução; CSV + layout imprimir/PDF.
- `Projects.tsx`: vira base de “Meus treinos” (fichas).
- `Kanban.tsx`: reaproveitar padrões de drawer/reordenação/estados; remover semântica de colunas Kanban.
- `TimeTracker.tsx`: vira base do “Modo treino” (mobile-first).

### Substituir (pivot de domínio)
- Modelos: `Project`, `ProjectMember`, `BoardColumn`, `TaskItem`, `TimeEntry`, `ProjectRole`.
- Controllers: `ProjectsController`, `TimeEntriesController`, `ReportsController`.
- DTOs/tipos frontend de projeto/tarefa/tempo.
- DbContext, migrações, seed e dados de demo.
- Rotas/páginas de projetos/kanban/cronômetro de trabalho/relatórios.

## 4. Mapa alvo (IA / rotas frontend)

| Rota | Tela | Observação |
|---|---|---|
| `/login` | Login | manter, copy fitness |
| `/registro` | Cadastro | manter, copy fitness |
| `/` | Dashboard | treino do dia, resumo semanal, últimas sessões |
| `/treinos` | Meus treinos (fichas) | CRUD/duplicar/arquivar |
| `/treinos/:planId` | Detalhe/edição da ficha | montar exercícios/séries/reps/descanso |
| `/exercicios` | Biblioteca de exercícios | seed + personalizados do usuário (6.1=B) |
| `/calendario` | Planejamento semanal | associar ficha a dia |
| `/treino/:sessionId` | Modo treino | iniciar só por ficha (6.2=B), retomar sessão |
| `/historico` | Histórico | lista + detalhe de sessão |
| `/evolucao` | Evolução | gráficos 6.5=A |
| `/perfil` | Perfil/Configurações | unidade kg/lb, preferências |
| `*` | 404 | manter |

Notas:
- “Iniciar treino” sempre parte de uma ficha (dashboard, treinos, calendário).
- Mini-timer flutuante visível quando houver descanso/sessão ativa (conforme UX), mas sem depender de rota antiga `/tempo`.

## 5. Mapa alvo (API proposta)

### Auth/Perfil
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me` (ou `/api/profile`)
- `GET /api/profile`
- `PUT /api/profile` (nome, unidade de carga kg/lb, preferências básicas)

### Exercícios (6.1=B)
- `GET /api/exercises?search=&muscleGroup=&equipment=`
- `GET /api/exercises/{id}`
- `POST /api/exercises` (personalizado do usuário)
- `PUT /api/exercises/{id}` (somente dono; seed não editável)
- `POST /api/exercises/{id}/archive` (ou DELETE lógico)

### Fichas
- `GET /api/workout-plans`
- `POST /api/workout-plans`
- `GET /api/workout-plans/{id}`
- `PUT /api/workout-plans/{id}`
- `POST /api/workout-plans/{id}/duplicate`
- `POST /api/workout-plans/{id}/archive`
- `PUT /api/workout-plans/{id}/exercises` (ou endpoints granulares de reorder/add/remove)

### Planejamento semanal
- `GET /api/schedule`
- `PUT /api/schedule`

### Sessões (6.2=B, 6.4=A)
- `GET /api/workout-sessions` (histórico; filtros/paginação)
- `GET /api/workout-sessions/active`
- `POST /api/workout-sessions` (body: `workoutPlanId`)
- `GET /api/workout-sessions/{id}`
- `PUT /api/workout-sessions/{id}` (observações/ajustes permitidos)
- `PUT /api/workout-sessions/{id}/sets` (ou PATCH por série; persistência incremental)
- `POST /api/workout-sessions/{id}/finish`

### Progresso/Exportação (6.5=A, 6.6=A)
- `GET /api/progress/summary?from=&to=`
- `GET /api/progress/exercises/{exerciseId}?from=&to=`
- `GET /api/reports/export?from=&to=&format=csv` (CSV)
- PDF: frontend “Imprimir/Salvar como PDF” com layout de impressão (sem lib paga).

## 6. Modelo de domínio alvo (proposta)

- `User` (existente)
- `UserProfile` (UserId, WeightUnit=kg|lb, preferências)
- `Exercise` (Id, OwnerUserId nullable, Source=Global|User, Name, PrimaryMuscleGroup, SecondaryMuscleGroups, Equipment, Description, Instructions, IsArchived)
- `WorkoutPlan` (Id, UserId, Name, Description, IsArchived, CreatedAt)
- `WorkoutPlanExercise` (Id, WorkoutPlanId, ExerciseId, Order, PlannedSets, PlannedRepsMin/Max ou texto, RestSeconds, Notes)
- `WeeklyScheduleEntry` (Id, UserId, DayOfWeek, WorkoutPlanId)
- `WorkoutSession` (Id, UserId, WorkoutPlanId, Status=InProgress|Completed|Canceled, StartedAt, FinishedAt, DurationSeconds, SessionNotes)
- `WorkoutSessionExercise` (Id, WorkoutSessionId, ExerciseId nullable, ExerciseNameSnapshot, Order, Notes)
- `WorkoutSet` (Id, WorkoutSessionExerciseId, Order, PlannedReps/PlannedLoad opcional snapshot, Reps, Load, Status=Planned|Completed|Skipped, Notes)

Regras:
- Snapshot de sessão/exercícios/séries na criação da sessão (imutabilidade histórica).
- Isolamento por usuário em todas as entidades de dono.
- Sessão ativa única por usuário (regra recomendada; validar no backend).

## 7. Estratégia de banco (6.8=A) — impacto Docker/ambiente

Decisão travada: 6.8=A (novo schema/migrações fitness; reset do DB dev).

**Restrição informada:** não há Docker/Docker Compose nesta máquina.

Implicações:
- Não executar `docker compose down -v` / `docker compose up -d` nesta máquina.
- `docker-compose.yml` atual existe no repo; **não vou alterar** sem consulta.
- O projeto hoje está configurado para Postgres em `localhost:5433` (compose). Em máquina sem Docker, pode ser necessário usar Postgres local (AGENTS menciona Postgres nativo na 5432) — isso exigiria ajuste de configuração de conexão/ambiente, o que devo alinhar antes.

## 8. Checklist de substituição (por fase)

### Fase 1 (fundação UI)
- [ ] `frontend/index.html` (título/branding fitness)
- [ ] `frontend/src/index.css` (branding/semântica, manter roxo)
- [ ] `frontend/src/main.tsx` (rotas fitness)
- [ ] `frontend/src/components/AppLayout.tsx` (nav/labels/ícones/mini-timer)
- [ ] Páginas novas/renomeadas: `Exercises`, `WorkoutPlans`, `WorkoutPlanDetail`, `Schedule`, `WorkoutSession`, `History`, `Progress`, `Profile`
- [ ] Remover uso de páginas antigas no app

### Fase 2 (domínio/DB)
- [ ] Remover modelos antigos do domínio e criar modelos fitness
- [ ] Reescrever `RitmoDbContext`
- [ ] Recriar migrações (estratégia a confirmar por causa de Docker/DB local)
- [ ] Reescrever `DbSeeder` (usuário demo + catálogo exercícios)
- [ ] Atualizar `Program.cs` (seed/migrate)

### Fase 3-7 (API/frontend)
- [ ] Substituir controllers/DTOs antigos por fitness
- [ ] Reescrever `frontend/src/types.ts` e `frontend/src/api/client.ts`
- [ ] Implementar telas e fluxos MVP
- [ ] Exportação CSV + print/PDF

### Fase 8 (qualidade)
- [ ] Testes backend mínimos críticos
- [ ] Limpeza de código morto/arquivos antigos
- [ ] README/Swagger/validação final

## 9. Decisões críticas que precisam de confirmação antes de prosseguir

1. **Banco local sem Docker (bloqueador de execução prática):** como você quer rodar o Postgres?
   - A) Usar Postgres já instalado na máquina (porta 5432) e ajustar connection string local.
   - B) Você vai subir o banco por outro meio e me informa host/porta/db/user/senha.
   - C) Pausar partes que exigem DB rodando e seguir só com refatoração/build.
2. **Migrações (6.8=A):** posso remover as migrações antigas e criar a estrutura de migração inicial fitness no código? (mudança estrutural de pasta `Migrations`; não envolve comando Docker). Sem Docker/DB ativo eu não conseguirei aplicar/validar a migração aqui.
3. **Premissa 6.1 (ownership de exercício):** confirmar regra recomendada:
   - Exercícios do seed = globais, somente leitura.
   - Exercícios criados pelo usuário = privados do usuário (editar/arquivar apenas os próprios).
4. **Docs legados:** posso atualizar `README.md` e `PROJECT_DEFINITION.md` para refletir o pivot fitness (substituindo o conteúdo atual de tarefas/projetos)? Isso evita confusão nas próximas fases.

## 10. Recomendação para próxima execução

- Iniciar **Fase 1** (fundação visual/navegação) sem mexer em Docker/DB.
- Em paralelo, fechar decisão do item (1) acima para habilitar Fase 2 (domínio + banco).
- Não adicionar nenhuma dependência paga; manter SVG/CSS/Web APIs nativas.
