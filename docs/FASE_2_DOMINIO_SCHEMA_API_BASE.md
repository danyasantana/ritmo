# Fase 2 — Domínio, schema e base de API (Ritmo Fitness)

> Data: 2026-12-17  
> Status: concluída no código (não aplicada no banco local por ausência de Postgres ativo e sem Docker).  
> Decisões aplicadas: `1=A`, `2=sim`, `3=sim`, `4=sim`.

## Entregue

- **Domínio fitness (substituição total):**
  - `User` atualizado + novos modelos: `UserProfile` (`WeightUnit` kg/lb), `Exercise` (global/pessoal, arquivável), `WorkoutPlan`, `WorkoutPlanExercise`, `WeeklyScheduleEntry`, `WorkoutSession`, `WorkoutSessionExercise`, `WorkoutSet`.
  - Removidos modelos antigos: `Project`, `ProjectMember`, `BoardColumn`, `TaskItem`, `TimeEntry`, `ProjectRole`.

- **EF Core / banco (6.8=A):**
  - `RitmoDbContext` reescrito para o schema fitness (tabelas `users`, `user_profiles`, `exercises`, `workout_plans`, `workout_plan_exercises`, `weekly_schedule_entries`, `workout_sessions`, `workout_session_exercises`, `workout_sets`), com índices e FKs.
  - Migrações antigas removidas e substituídas por migração inicial manual: `20261217000000_InitialFitness` (+ snapshot).
  - `DbSeeder` reescrito: aplica migração, cria admin/dev + perfis e catálogo global de 16 exercícios (seed read-only por regra do domínio/ownership).

- **API base (mantida compilável, 2=sim):**
  - Removidos controllers/DTOs antigos de projetos/tarefas/tempo/relatórios.
  - Mantidos Auth (`/api/auth/register`, `/api/auth/login`, `/api/auth/me`).
  - Adicionados: `GET/PUT /api/profile` e `GET/POST/PUT/POST archive /api/exercises` (exercícios globais só leitura; pessoais do usuário).

- **Ajustes de execução local:**
  - `Program.cs` corrigido para `DbSeeder.SeedAsync(...)` e PT-BR da mensagem de chave JWT.
  - `appsettings.Development.json` já apontando para Postgres local `5432` (1=A).

## Validação

- `dotnet build Ritmo.sln`: OK (0 erros, 0 avisos).
- `cd frontend; npm run build`: OK.

## Pendente / dependência externa (sem Docker)

- Postgres local `localhost:5432` não estava acessível e `dotnet-ef` não está instalado no ambiente.
- Por isso a migration foi criada no código, mas **não foi aplicada** e o seed **não foi executado** aqui.
- Para aplicar quando o Postgres estiver ativo: `dotnet ef database update --project src/Ritmo.Infrastructure --startup-project src/Ritmo.Api` (ou iniciar a API, que chama `MigrateAsync()` no startup).
