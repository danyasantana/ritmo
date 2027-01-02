# Ritmo Fitness — Especificação do Produto

> **Slogan:** Treine no seu ritmo. Acompanhe sua evolução.  
> **Versão:** 1.0 — Especificação inicial  
> **Produto:** Aplicação web responsiva para organização e acompanhamento individual de treinos de musculação.

## 1. Visão do produto

O Ritmo será uma plataforma pessoal para praticantes de musculação planejarem suas rotinas, executarem sessões de treino e consultarem seu histórico em um único lugar.

O produto conecta três momentos:

1. **Planejar:** montar fichas e organizar os dias de treino.
2. **Executar:** registrar exercícios, séries, repetições, cargas e descanso.
3. **Acompanhar:** consultar sessões anteriores e visualizar indicadores de frequência e desempenho registrado.

### Proposta de valor
Ajudar praticantes de musculação a manter seus treinos organizados e acompanhar sua própria consistência, sem depender de planilhas ou anotações dispersas.

### Público-alvo
Pessoas que frequentam academias, organizam seus próprios treinos e desejam registrar o que fizeram em cada sessão.

### Posicionamento
O Ritmo é um organizador e diário de treinos. Não é uma ferramenta de diagnóstico, não substitui orientação profissional e apresenta apenas informações registradas pelo usuário.

### Princípios
- Simplicidade: registrar um treino deve exigir poucos passos.
- Clareza: informações importantes devem estar visíveis durante a execução.
- Consistência: facilitar a organização sem culpabilizar o usuário por pausas.
- Histórico confiável: preservar registros de sessões concluídas.
- Privacidade: os dados pertencem ao usuário.
- Responsividade: funcionar bem em computadores e celulares.

## 2. Escopo

### Incluído no MVP
- Cadastro, login e perfil individual.
- Biblioteca de exercícios.
- Criação, edição, duplicação e arquivamento de fichas.
- Organização semanal dos treinos.
- Execução de sessão a partir de uma ficha.
- Registro de séries, repetições e carga.
- Cronômetro de descanso.
- Finalização da sessão.
- Histórico de sessões.
- Dashboard com resumo de atividade.
- Gráficos simples de frequência e registros por exercício.

### Fora do MVP
- Rede social, seguidores, curtidas e feed.
- Chat ou comunidade.
- Gestão de academias, personal trainers ou alunos.
- Planos alimentares e contagem de calorias.
- Diagnósticos ou prescrição automática.
- Integrações obrigatórias com relógios ou dispositivos vestíveis.
- Pagamentos, assinaturas ou marketplace.
- Competições e rankings públicos.
- Inteligência artificial para prescrever treinos.

## 3. Funcionalidades

### 3.1 Conta e perfil
- Criar conta, entrar e encerrar sessão.
- Consultar e editar informações básicas.
- Definir unidade de carga (kg ou lb).
- Solicitar exclusão da conta conforme política de retenção definida.

O MVP não precisa coletar dados corporais ou informações sensíveis.

### 3.2 Biblioteca de exercícios
Cada exercício poderá conter:
- Nome.
- Grupo muscular principal e secundários.
- Equipamento utilizado.
- Descrição breve.
- Instruções gerais.
- Estado ativo ou arquivado.

Filtros: nome, grupo muscular e equipamento. O catálogo inicial pode ser fornecido por dados seed no banco.

### 3.3 Fichas de treino
Cada ficha terá:
- Nome e descrição opcional.
- Lista ordenada de exercícios.
- Séries planejadas por exercício.
- Faixa ou quantidade planejada de repetições.
- Intervalo de descanso sugerido.
- Observações opcionais.

Ações: criar, editar, duplicar, reordenar exercícios, remover exercício, arquivar ficha e iniciar sessão.

A ficha representa o planejamento; a sessão representa o que foi realizado. Alterar uma ficha não deve modificar sessões antigas.

### 3.4 Planejamento semanal
O usuário poderá associar fichas aos dias da semana. O planejamento é uma referência editável, não uma obrigação. Será possível iniciar uma ficha em outro dia sem perder o histórico.

### 3.5 Execução da sessão
Fluxo:
1. Escolher uma ficha.
2. Criar sessão em andamento.
3. Visualizar exercícios na ordem planejada.
4. Registrar séries realizadas.
5. Informar repetições e carga.
6. Usar cronômetro de descanso, se desejar.
7. Consultar o último registro daquele exercício.
8. Finalizar e salvar a sessão.

Cada série poderá armazenar ordem, repetições, carga, estado (planejada, concluída ou ignorada) e observação opcional. O usuário poderá ajustar o realizado sem ser obrigado a seguir exatamente o planejamento.

### 3.6 Cronômetro
- Iniciar, pausar e reiniciar.
- Utilizar o intervalo da ficha como valor inicial.
- Permitir ajuste manual.
- Exibir tempo restante com destaque.
- Mostrar aviso visual ao terminar.

O cronômetro é uma ferramenta de organização, não uma prescrição de intervalo.

### 3.7 Histórico
Exibir data, ficha utilizada, duração registrada, exercícios e séries concluídas e observações. O usuário poderá abrir uma sessão para consultar seus detalhes.

Sessões antigas devem preservar os dados registrados na época, mesmo se a ficha original for alterada ou arquivada.

### 3.8 Evolução
Apresentar informações descritivas calculadas a partir dos registros:
- Sessões por semana ou mês.
- Frequência ao longo do tempo.
- Exercícios mais registrados.
- Histórico de carga por exercício.
- Histórico de repetições por exercício.
- Volume registrado por exercício, quando houver dados suficientes e a fórmula estiver explicada.

Não incluir no MVP peso corporal, medidas corporais, percentual de gordura ou comparações estéticas.

## 4. Telas e navegação

Navegação principal:
- Dashboard
- Meus treinos
- Exercícios
- Calendário
- Histórico
- Evolução
- Perfil / Configurações

No desktop, usar sidebar. Em telas menores, navegação compacta e acesso rápido ao treino em andamento.

### 4.1 Dashboard
- Saudação e data.
- Treino planejado para o dia.
- Ação “Iniciar treino”.
- Sessões concluídas na semana.
- Tempo total registrado.
- Últimas sessões.
- Resumo semanal.
- Gráfico simples de frequência.

### 4.2 Meus treinos
- Lista de fichas.
- Nome e quantidade de exercícios.
- Dias associados.
- Estado ativo/arquivado.
- Ações para criar, editar, duplicar e arquivar.
- Acesso ao detalhe da ficha.

### 4.3 Criar/editar ficha
- Nome e descrição.
- Busca e filtros de exercícios.
- Lista de exercícios selecionados.
- Configuração de séries, repetições e descanso.
- Reordenação.
- Pré-visualização e salvamento.

### 4.4 Detalhe do exercício
- Nome, grupo muscular e equipamento.
- Descrição.
- Fichas em que aparece.
- Últimos registros.
- Gráfico histórico, quando houver dados suficientes.

### 4.5 Modo treino
- Nome da sessão e tempo decorrido.
- Progresso dos exercícios.
- Exercício atual.
- Séries planejadas.
- Campos de repetições e carga.
- Ação para concluir série.
- Cronômetro.
- Navegação entre exercícios.
- Ações para pausar e finalizar.

Esta tela deve ser especialmente bem adaptada ao celular: controles grandes, pouco texto desnecessário e boa legibilidade.

### 4.6 Calendário
- Visão semanal e mensal.
- Fichas planejadas.
- Sessões concluídas.
- Dias sem programação.
- Acesso aos detalhes.

Dias sem treino não devem ser tratados como falha ou pontuação negativa.

### 4.7 Histórico
- Lista cronológica.
- Filtro por período e ficha.
- Resumo de cada sessão.
- Detalhe com exercícios e séries.

### 4.8 Evolução
- Frequência semanal/mensal.
- Sessões por período.
- Histórico de exercício selecionado.
- Gráfico de carga e repetições.
- Comparação entre períodos, quando houver dados.

### 4.9 Perfil
- Dados básicos.
- Unidade de carga.
- Preferências de interface.
- Segurança e alteração de senha.
- Encerrar sessão e solicitar exclusão da conta.

## 5. Identidade visual

Direção: esportiva, tecnológica, minimalista, com tema escuro e contraste elevado.

Paleta implementada (alinhada a `PROJECT_DEFINITION.md` (neste diretório `docs/`) e `frontend/src/index.css`):
| Uso | Cor |
|---|---|
| Fundo principal | `#0b0d12` |
| Superfícies | `#11141b` / `#1a1e28` |
| Superfícies elevadas | `#252a37` |
| Destaque (roxo) | `#AC5EF5` / `#C27CFF` |
| Texto principal | `#f5f6fa` |
| Texto secundário | `#8f96a8` |
| Bordas | `#323848` |

Usar Inter (display: Bricolage Grotesque), ícones consistentes, gráficos legíveis e animações discretas. Cores e espaçamentos centralizados em tokens CSS.

Prioridades responsivas:
1. Modo treino no celular.
2. Consulta e edição de fichas.
3. Dashboard e gráficos adaptáveis.
4. Navegação acessível por teclado e áreas de toque adequadas.

## 6. Arquitetura técnica aproveitando o projeto

### Stack existente documentada no README
- Frontend: React + Vite + TypeScript + Tailwind CSS.
- Backend: ASP.NET Core 8 Web API.
- Camadas: `Domain`, `Infrastructure` e `Api`.
- Banco: PostgreSQL 16.
- Persistência: Entity Framework Core.
- Autenticação: JWT.
- Ambiente local: Docker Compose.
- Documentação: Swagger.

**Recomendação:** manter a stack no primeiro ciclo. A transformação principal é de domínio e experiência, não de tecnologia.

### 6.1 Responsabilidades
- `Ritmo.Domain`: entidades, regras e contratos do domínio.
- `Ritmo.Infrastructure`: EF Core, persistência, migrações e dados iniciais.
- `Ritmo.Api`: endpoints, autenticação, autorização e DTOs.
- `frontend/`: aplicação React.

Organizar o domínio em módulos lógicos:
- Identity
- Exercises
- WorkoutPlans
- Schedule
- WorkoutSessions
- Progress

Não é necessário criar microsserviços. Um monólito modular é suficiente para o MVP.

### 6.2 Entidades sugeridas
| Entidade | Responsabilidade |
|---|---|
| User | Conta e identidade |
| UserProfile | Preferências e dados básicos |
| Exercise | Catálogo de exercícios |
| WorkoutPlan | Ficha de treino |
| WorkoutPlanExercise | Exercícios ordenados da ficha |
| WeeklyScheduleEntry | Associação da ficha a um dia |
| WorkoutSession | Sessão em andamento ou concluída |
| WorkoutSessionExercise | Exercício realizado na sessão |
| WorkoutSet | Registro de uma série |
| SessionNote | Observação opcional |

Relacionamentos conceituais:
- Um usuário possui várias fichas.
- Uma ficha contém exercícios ordenados.
- Um exercício pode aparecer em várias fichas.
- Um usuário possui várias sessões.
- Uma sessão contém exercícios realizados.
- Cada exercício realizado pode conter várias séries.
- O planejamento semanal associa fichas a dias.

As cardinalidades finais devem ser confirmadas durante a auditoria do modelo atual.

### 6.3 Regras de persistência
- Uma sessão deve preservar uma fotografia dos dados relevantes da ficha no momento em que foi iniciada ou concluída.
- Alterar uma ficha não deve alterar o histórico.
- Sessões em andamento devem poder ser retomadas após atualizar a página, se seus registros estiverem persistidos.
- Criação e finalização devem evitar duplicidade em caso de repetição de requisição.
- Histórico e evolução devem ser limitados ao usuário autenticado.
- O backend deve validar os dados; não confiar apenas no frontend.

### 6.4 Organização sugerida do frontend

```text
frontend/
└── src/
    ├── app/
    │   ├── routes/
    │   └── providers/
    ├── components/
    │   ├── ui/
    │   ├── layout/
    │   └── charts/
    ├── features/
    │   ├── auth/
    │   ├── dashboard/
    │   ├── exercises/
    │   ├── workout-plans/
    │   ├── schedule/
    │   ├── workout-session/
    │   ├── history/
    │   └── progress/
    ├── services/
    ├── hooks/
    ├── types/
    ├── utils/
    └── styles/
```

Esta estrutura é uma referência. Antes de reorganizar, mapear componentes, rotas e serviços existentes.

## 7. API — endpoints sugeridos

Os caminhos abaixo são propostas, não afirmações sobre rotas já implementadas.

### Autenticação e perfil
```text
POST   /api/auth/register
POST   /api/auth/login
GET    /api/profile
PUT    /api/profile
```

### Exercícios
```text
GET    /api/exercises
GET    /api/exercises/{id}
```

### Fichas
```text
GET    /api/workout-plans
POST   /api/workout-plans
GET    /api/workout-plans/{id}
PUT    /api/workout-plans/{id}
DELETE /api/workout-plans/{id}
POST   /api/workout-plans/{id}/duplicate
```

### Planejamento
```text
GET    /api/schedule
PUT    /api/schedule
```

### Sessões
```text
GET    /api/workout-sessions
POST   /api/workout-sessions
GET    /api/workout-sessions/{id}
PUT    /api/workout-sessions/{id}
POST   /api/workout-sessions/{id}/finish
```

### Histórico e evolução
```text
GET    /api/history
GET    /api/progress/summary
GET    /api/progress/exercises/{exerciseId}
```

Usar DTOs, validar propriedade e acesso no backend, padronizar erros, paginar histórico e documentar contratos no Swagger. Não expor entidades do EF Core diretamente.

## 8. Segurança, privacidade e qualidade

- Exigir autenticação nos recursos pessoais.
- Impedir que um usuário consulte ou altere dados de outro.
- Armazenar senhas com hashing seguro.
- Manter segredos fora do repositório.
- Validar dados no backend.
- Configurar CORS de forma restrita.
- Não expor credenciais ou dados privados em logs.
- Criar testes para autorização, regras e persistência.
- Definir política clara de exclusão e retenção dos dados.

## 9. Estratégia de testes

### Backend
- Regras de fichas e sessões.
- Integração dos endpoints.
- Autorização e isolamento entre usuários.
- Finalização de sessão.
- Garantia de que alterações na ficha não modifiquem sessões antigas.

### Frontend
- Formulários de ficha.
- Registro de séries.
- Cronômetro.
- Estados de carregamento, erro e vazio.
- Navegação responsiva.

### Cenários essenciais
1. Criar ficha com exercícios.
2. Editar e duplicar ficha.
3. Associar ficha a um dia.
4. Iniciar sessão.
5. Registrar séries, repetições e carga.
6. Atualizar página e retomar sessão em andamento.
7. Finalizar sessão.
8. Consultar sessão no histórico.
9. Consultar registros anteriores de um exercício.
10. Confirmar que outro usuário não acessa os dados.

## 10. Plano de implementação

### Fase 0 — Auditoria
- [ ] Mapear rotas do frontend.
- [ ] Mapear componentes e serviços.
- [ ] Mapear controllers e endpoints.
- [ ] Mapear entidades, relacionamentos e migrações.
- [ ] Identificar autenticação e autorização.
- [ ] Identificar funcionalidades reaproveitáveis.
- [ ] Registrar funcionalidades a descontinuar.
- [ ] Criar branch de trabalho antes de mudanças estruturais.

**Entrega:** inventário técnico do estado atual.

### Fase 1 — Fundação do produto
- [ ] Atualizar identidade visual e navegação.
- [ ] Definir tokens de cor, tipografia e espaçamento.
- [ ] Ajustar layout responsivo.
- [ ] Adaptar autenticação e perfil.
- [ ] Atualizar README e documentação.

**Entrega:** estrutura visual do Ritmo Fitness.

### Fase 2 — Biblioteca e fichas
- [ ] Criar modelo de exercícios.
- [ ] Popular catálogo inicial.
- [ ] Criar CRUD de fichas.
- [ ] Associar exercícios às fichas.
- [ ] Implementar séries, repetições e descanso planejados.
- [ ] Implementar duplicação e arquivamento.

**Entrega:** usuário consegue montar e manter fichas.

### Fase 3 — Planejamento
- [ ] Associar fichas aos dias.
- [ ] Criar visualização semanal.
- [ ] Exibir treino planejado no dashboard.
- [ ] Permitir iniciar ficha fora do dia planejado.

**Entrega:** usuário consegue organizar sua rotina.

### Fase 4 — Execução
- [ ] Criar sessão a partir de ficha.
- [ ] Registrar exercícios realizados.
- [ ] Registrar séries, repetições e cargas.
- [ ] Implementar cronômetro.
- [ ] Permitir pausar e retomar.
- [ ] Finalizar sessão.
- [ ] Preservar histórico.

**Entrega:** fluxo completo de execução.

### Fase 5 — Histórico e evolução
- [ ] Criar listagem e detalhe de sessões.
- [ ] Criar resumo de frequência.
- [ ] Criar histórico por exercício.
- [ ] Criar gráficos com dados reais.
- [ ] Implementar filtros por período.

**Entrega:** consulta e acompanhamento dos registros.

### Fase 6 — Qualidade e publicação
- [ ] Cobrir fluxos principais com testes.
- [ ] Revisar isolamento dos dados.
- [ ] Revisar acessibilidade e responsividade.
- [ ] Tratar estados vazios, erros e carregamentos.
- [ ] Revisar desempenho das consultas.
- [ ] Atualizar instruções de instalação.
- [ ] Preparar ambiente de demonstração.

**Entrega:** MVP testado e documentado.

## 11. Mapeamento: Ritmo atual → Ritmo Fitness

O README atual descreve um gerenciador de tarefas, projetos e tempo de trabalho.

| Conceito atual | Destino | Estratégia |
|---|---|---|
| Dashboard de horas/tarefas/projetos | Dashboard de treinos | Reaproveitar layout e cartões; substituir dados |
| Projetos | Fichas de treino | Reaproveitar padrões de listagem/formulário após revisar o domínio |
| Tarefas | Exercícios planejados | Reimplementar o modelo; exercício não é uma tarefa genérica |
| Kanban | Planejamento semanal | Reaproveitar componentes visuais apenas se fizer sentido |
| Cronômetro de trabalho | Cronômetro de descanso | Reaproveitar controles após revisar a lógica temporal |
| Relatórios de horas | Histórico e evolução | Reaproveitar gráficos e filtros, substituindo métricas |
| Membros e permissões por projeto | Fora do MVP | Remover da experiência individual e revisar regras antigas |

### Preservar
- React/Vite/TypeScript/Tailwind.
- ASP.NET Core Web API.
- Separação Domain / Infrastructure / Api.
- PostgreSQL e EF Core.
- Docker Compose.
- JWT, após auditoria.
- Swagger.
- Componentes genéricos de interface.
- Configuração e padrões de testes que continuem válidos.

### Revisar ou substituir
- Entidades de projeto, tarefa, quadro e registro de horas.
- Endpoints e DTOs de produtividade.
- Dashboard e relatórios antigos.
- Permissões de membros e projetos.
- Seed de demonstração.
- Textos, navegação, ícones e identidade visual.
- Migrações e relacionamentos sem uso no novo domínio.

Não excluir tabelas ou migrações antes de compreender dependências e decidir a estratégia de transição do banco.

## 12. Critérios de aceite do MVP

- O usuário cria uma conta e acessa apenas seus dados.
- Consulta a biblioteca de exercícios.
- Cria, edita e duplica uma ficha.
- Planeja fichas na semana.
- Inicia uma sessão.
- Registra séries, repetições e cargas.
- Utiliza o cronômetro.
- Finaliza e consulta uma sessão.
- O histórico permanece consistente após alterações nas fichas.
- Dashboard e gráficos exibem dados persistidos.
- Os fluxos funcionam em celular e desktop.

## 13. Decisões em aberto

- O catálogo será fixo ou permitirá cadastro de exercícios pelo usuário?
- A sessão poderá ser iniciada sem ficha?
- O cronômetro terá apenas aviso visual ou também notificação do navegador?
- Haverá observações por exercício e por sessão?
- Quais gráficos são realmente úteis no MVP?
- Será necessário exportar o histórico?
- Imagens de exercícios serão incluídas?

Recomendação: começar sem imagens obrigatórias, integrações externas ou serviços pagos. Priorizar fichas, execução e histórico.

## 14. Resumo executivo

O novo Ritmo será uma aplicação web responsiva para praticantes individuais de musculação. Seu núcleo será formado por fichas de treino, biblioteca de exercícios, planejamento semanal, execução de sessões e histórico.

A stack atual — React, TypeScript, Tailwind CSS, ASP.NET Core 8 e PostgreSQL — será mantida inicialmente. O trabalho principal será transformar o domínio de negócio, adaptar as telas e criar os novos fluxos de dados.

**Planejar → Treinar → Registrar → Acompanhar.**
