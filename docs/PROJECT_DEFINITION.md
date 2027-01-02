# Definição do Produto — Ritmo Fitness

> Documento de premissas do pivot (atualizado em 17/12/2026).
> Substitui a definição anterior de "gerenciador de tarefas/projetos".

## 1. Nome do produto

- **Nome:** Ritmo
- **Produto:** Ritmo Fitness
- **Slogan:** Treine no seu ritmo. Acompanhe sua evolução.

## 2. Visão geral

Aplicação **web responsiva** (desktop e celular) para praticantes individuais de musculação planejarem treinos, executarem sessões e acompanharem evolução.

O produto conecta três momentos:
1. **Planejar:** montar fichas e organizar os dias de treino.
2. **Executar:** registrar exercícios, séries, repetições, cargas e descanso.
3. **Acompanhar:** consultar histórico e indicadores de frequência/desempenho.

## 3. Público-alvo e modelo de uso

- Uso **individual** (dados privados por usuário).
- Interface 100% em **Português (BR)**.
- Autenticação por **e-mail e senha** (JWT).
- Sem gestão de academia/personal/alunos no MVP.

## 4. Escopo MVP

### Incluído
- Cadastro, login e perfil.
- Unidade de carga (kg/lb).
- Biblioteca de exercícios (seed + personalizados do usuário).
- Fichas de treino (criar, editar, duplicar, arquivar, ordenar exercícios).
- Planejamento semanal (associar ficha a dia; iniciar em outro dia permitido).
- Sessão de treino iniciada a partir de ficha.
- Registro de séries/repetições/carga/status e observações.
- Cronômetro de descanso (visual + som opcional + vibração quando suportado).
- Histórico de sessões.
- Evolução com gráficos simples.
- Exportação CSV e imprimir/salvar em PDF.

### Fora do MVP
- Rede social, chat, comunidade.
- Gestão de academias/personais/alunos.
- Nutrição/calorias.
- Diagnóstico/prescrição automática.
- Integrações com vestíveis.
- Pagamentos/assinaturas/marketplace.
- IA para prescrição.

## 5. Decisões confirmadas

- 6.1 = B: catálogo seed + exercícios personalizados do usuário.
- 6.2 = B: sessão inicia apenas a partir de ficha.
- 6.3 = A: aviso visual + som opcional local + vibração (quando suportada).
- 6.4 = A: observação por sessão e por série.
- 6.5 = A: frequência, carga/volume e evolução por exercício.
- 6.6 = A: CSV + imprimir/salvar em PDF.
- 6.7 = A: sem imagens de exercícios no MVP.
- 6.8 = A: novo schema/migrações fitness (reset em dev).

## 6. Stack técnica

- Frontend: React + Vite + TypeScript + Tailwind CSS
- Backend: ASP.NET Core 8 Web API
- Camadas: `Ritmo.Domain`, `Ritmo.Infrastructure`, `Ritmo.Api`
- Banco: PostgreSQL + EF Core
- Auth: JWT + BCrypt
- Sem dependências/serviços pagos

## 7. Diretrizes de UX

- Tema escuro com acento roxo (manter identidade visual atual).
- Mobile-first no modo treino.
- Simplicidade para registrar treino com poucos toques.
- Linguagem clara e não punitiva.

## 8. Status de implementação

MVP concluído e validado localmente (repositório de portfólio no GitHub; sem publicação na web):

- **Fase 0:** auditoria e preparação do pivot (`docs/FASE_0_AUDITORIA_PIVOT_FITNESS.md`).
- **Fases 1–5:** fundação visual, domínio/schema/API, catálogo/fichas/agenda, execução de sessão, histórico/evolução e exportação (`docs/FASE_*.md`).
- **Fase 6:** qualidade local, 12 testes de API + 8 testes de frontend, 4 screenshots de portfólio e documentação atualizada (`docs/FASE_6_QUALIDADE_PUBLICACAO.md`).
- **Fora de escopo (por decisão):** publicação/hosting, recursos pagos e integrações externas.
