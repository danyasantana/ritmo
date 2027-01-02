# Ritmo — Sugestões de Redesign do Frontend

> Documento de sugestões para dar identidade visual ao Ritmo e deixá-lo mais marcante, sem alterar o escopo definido em `PROJECT_DEFINITION.md` (neste diretório `docs/`).

---

## 1. Diagnóstico do estado atual

O frontend funciona bem e está organizado, mas o visual é o de um template Tailwind genérico:

| Ponto | Situação atual |
|---|---|
| Paleta | `slate-50` de fundo, cards brancos com borda e `indigo` padrão (`brand-*`) |
| Logo | Letra "R" em um quadrado colorido |
| Navegação | Apenas texto, inclusive na barra inferior mobile (sem ícones) |
| Gráficos | Barras e progressos feitos à mão, visualmente básicos |
| Carregamento | Texto simples ("Carregando dashboard…") |
| Confirmações | `window.confirm` nativo do navegador |
| Erros | Faixa vermelha simples, repetida em cada página |
| Tipografia | Inter em tudo, sem hierarquia marcante |

**Bug identificado no Dashboard:** as barras do gráfico "Horas por dia" usam `height: ${pct}px`, então nunca passam de 100px, independentemente do espaço disponível. Vale corrigir junto com o redesign.

---

## 2. Conceito visual: "o pulso do trabalho"

*Ritmo* sugere cadência, batida, onda. A proposta é usar isso como assinatura visual.

### 2.1 Princípios

- **Tema escuro como padrão**, com opção de tema claro.
- **Acento vivo** (lima elétrico ou coral) no lugar do indigo, para ser reconhecível de imediato.
- **Motivo de onda/pulso** presente no logo, no timer ativo e nos gráficos.
- **Movimento com propósito:** números que contam até o valor, cards que entram em cascata, skeletons no lugar de texto de carregamento.
- **Ícones** em toda a navegação e nas ações principais.

### 2.2 Tipografia

| Uso | Sugestão |
|---|---|
| Títulos | Bricolage Grotesque ou Space Grotesk |
| Corpo | Inter (já em uso) ou similar |
| Números, timer e horas | JetBrains Mono com `tabular-nums` |

### 2.3 Tokens de design (exemplo)

```css
@theme {
  --font-display: "Bricolage Grotesque", ui-sans-serif, system-ui, sans-serif;
  --font-mono: "JetBrains Mono", ui-monospace, monospace;

  /* Superfícies (escuro) */
  --color-ink-950: #0b0d12;
  --color-ink-900: #11141b;
  --color-ink-800: #1a1e28;
  --color-ink-700: #252a37;

  /* Acento */
  --color-pulse-400: #c6f432;
  --color-pulse-500: #b0e01a;

  /* Semânticas */
  --color-warn: #f5a524;
  --color-danger: #f43f5e;
  --color-ok: #34d399;
}
```

### 2.4 Dependências sugeridas

| Pacote | Para quê |
|---|---|
| `lucide-react` | Ícones |
| `motion` (ou `framer-motion`) | Animações e transições |
| `sonner` | Toasts (substitui as faixas de erro e dá feedback de sucesso) |
| `@radix-ui/react-dialog` | Gaveta e diálogos acessíveis (substitui `window.confirm`) |
| `cmdk` | Paleta de comandos (Ctrl+K) |

---

## 3. Sugestões por tela

### 3.1 Login e Cadastro — tela dividida

- **Esquerda:** painel de marca com onda animada e a frase *"Mantenha o ritmo."*
- **Direita:** formulário limpo, com foco visível e estados de erro por campo.
- Botões **"Entrar como Admin" / "Entrar como Dev"** que preenchem as credenciais do seed de demonstração (apenas em desenvolvimento).
- No celular, o painel de marca vira um cabeçalho compacto.

### 3.2 Dashboard → "Hoje"

- **Saudação** com o nome do usuário e uma frase de contexto, por exemplo: *"Você tem 3 tarefas vencendo esta semana."*
- **Hero "Ritmo da semana":** curva suave com as horas por dia, acompanhada da **sequência de dias seguidos** com horas registradas (calculável no cliente a partir de `hoursPerDay`).
- **"Continuar de onde parou":** card com o timer ativo ou a última tarefa trabalhada e botão de play.
- **Próximos vencimentos em linha do tempo**, com marcadores *Atrasada / Hoje / Amanhã*.
- **Projetos** com anel de progresso (concluídas / total).
- **Tarefas por status** em gráfico de rosca.
- **Meta semanal de horas** em anel de progresso.
  - *Requer:* campo novo no backend ou persistência local (`localStorage`).

### 3.3 Projetos

- Card com **capa em gradiente** gerada a partir do nome do projeto.
- **Barra de progresso** (concluídas / total), **avatares dos membros** e **horas totais**.
- Alternância entre **grade e lista**.
- Criação de projeto em **modal**, em vez de formulário que empurra a página.
- Estado vazio ilustrado com chamada para ação.

### 3.4 Kanban

A tela que mais se beneficia do redesign.

- **Colunas** com cor de acento própria.
- **Medidor de WIP** (ex.: `3/5`) que muda para âmbar perto do limite e vermelho ao estourar.
- **Cards de tarefa** com:
  - chip de vencimento colorido (atrasada, hoje, futura);
  - avatar do responsável;
  - mini-barra de **estimado vs. real**;
  - **botão de play** para iniciar o timer sem sair do quadro.
- **Detalhe da tarefa em gaveta lateral**, no lugar da edição inline.
- **Arrastar e soltar** com placeholder animado e microanimação de conclusão ao soltar na última coluna.
- **Filtro por membro.**
- **Criação rápida:** `Enter` cria a tarefa e mantém o campo aberto para a próxima.
- **Mobile:** colunas com *scroll-snap* horizontal, uma por vez.
- `window.confirm` substituído por diálogo estilizado ou por **toast com "Desfazer"**.

### 3.5 Cronômetro

- **Dígitos grandes** em fonte mono e **anel pulsante** enquanto o timer roda.
- **Modo foco** em tela cheia: só tarefa, tempo e botões de pausar/parar.
- **Faixa do dia:** linha horizontal com os blocos de tempo já registrados.
- **Ajuste manual** em gaveta, com seletores de data/hora mais amigáveis.
- **Mini-timer flutuante** no layout, visível em **todas as telas** enquanto houver timer ativo.
  - No celular, vira um **botão central destacado** na barra inferior.

### 3.6 Relatórios

- **Chips de período** (7 dias / 30 dias / mês / personalizado).
- **Exportar CSV e PDF** em destaque no topo.
- **Heatmap de calendário** (estilo GitHub) com as horas por dia.
- **Estimado vs. real** por tarefa, em barras lado a lado.
- **Comparativo com o período anterior** (ex.: "+18% de horas").
- **2 a 3 cards de insight**, como o dia mais produtivo e o projeto que mais consumiu horas.

---

## 4. Telas novas sugeridas

| Tela | Descrição | Observação |
|---|---|---|
| **Equipe do projeto** | Listar, convidar e alterar papéis (Visualizar / Editar / Admin) | Já consta como pendente em `PROJECT_DEFINITION.md` (neste diretório `docs/`) |
| **Minha semana** | Calendário com os vencimentos das tarefas | Usa o campo `dueDate` |
| **Paleta de comandos** | `Ctrl+K` para buscar tarefa, trocar de projeto, iniciar timer | Ótimo ganho de produtividade |
| **Configurações** | Tema claro/escuro, meta semanal, perfil | Meta semanal pode exigir backend |
| **Estados vazios** | Ilustrações leves com chamada para ação | Substitui o `EmptyState` de texto |
| **404** | Página de erro com a marca | Baixo esforço |

---

## 5. Camada global (vale para todas as telas)

### 5.1 Layout e navegação

- Sidebar com **ícones**, indicador lateral do item ativo e seção do usuário no rodapé.
- **Barra inferior mobile** com ícones, rótulo curto e botão central do timer.
- Cabeçalho de página padronizado: título, subtítulo e ações à direita.

### 5.2 Componentes base (`ui.tsx`)

- `Button` (variantes: primário, secundário, fantasma, perigo) e `Input` / `Select` padronizados.
- `Dialog` e `Drawer`.
- `Avatar` e `AvatarGroup`.
- `Chip` / `Badge` de status e prazo.
- `ProgressRing` e `ProgressBar`.
- `Skeleton` para carregamento.
- `Toast` para feedback.

### 5.3 Qualidade de uso

- **Skeletons** no lugar de "Carregando…".
- **Toasts** no lugar das faixas vermelhas de erro em cada página.
- Foco visível e navegação por teclado.
- Respeitar `prefers-reduced-motion`.
- Contraste adequado no tema escuro.

---

## 6. Responsividade (mobile)

O projeto exige funcionamento igual em web e celular. Pontos de atenção:

- Navegação inferior com ícones e botão central do timer.
- Kanban com *scroll-snap* horizontal.
- **Bottom sheets** no lugar de modais grandes.
- Alvos de toque de pelo menos 44px.
- Cabeçalho enxuto, com avatar abrindo menu de perfil e sair.

---

## 7. Roadmap sugerido

| Prioridade | Entrega | Esforço |
|---|---|---|
| 1 | Tokens de design, fontes, tema escuro, ícones e nova navegação | Baixo |
| 2 | Componentes base (`Button`, `Dialog`, `Drawer`, `Skeleton`, `Toast`) | Baixo a médio |
| 3 | Mini-timer flutuante e tela de Cronômetro | Médio |
| 4 | Kanban (WIP, play no card, gaveta de detalhe) | Médio |
| 5 | Dashboard "Hoje" | Médio |
| 6 | Login dividido e Projetos | Médio |
| 7 | Relatórios (heatmap, estimado vs. real) | Médio |
| 8 | Equipe, Minha semana, Ctrl+K, Configurações | Médio a alto |

---

## 8. Escopo e restrições

As sugestões respeitam o que está definido como **fora de escopo** no projeto:

- Sem notificações, PWA ou modo offline.
- Sem subtarefas, prioridades ou tags.
- Sem i18n (interface 100% em português do Brasil).

Quase tudo usa dados que a API já entrega. Os itens que dependem de backend ou persistência nova estão sinalizados (meta semanal e, eventualmente, gestão de membros).

---

## 9. Próximos passos

1. Escolher o acento de cor e a dupla tipográfica.
2. Definir tokens e componentes base.
3. Prototipar **Dashboard** e **Kanban**, que mostram bem a nova identidade.
4. Implementar o mini-timer flutuante.
5. Evoluir as demais telas seguindo o roadmap.
