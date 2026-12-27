# Ritmo Fitness — Frontend

Cliente React + TypeScript + Vite + Tailwind CSS v4 da aplicação Ritmo Fitness.
Interface em PT-BR, tema escuro com acento roxo e navegação responsiva (sidebar no desktop, barra inferior no celular).

## Comandos

```bash
npm install
npm run dev       # http://localhost:5173 (proxy /api -> http://localhost:5180)
npm run lint      # oxlint
npm run test:run  # Vitest + Testing Library (jsdom)
npm run build     # tsc -b + vite build (gera dist/)
```

A API precisa estar rodando em `http://localhost:5180` (veja o `README.md` na raiz do repositório).

## Estrutura

- `src/api/client.ts` — cliente HTTP e contratos consumidos da API.
- `src/auth/` — contexto de autenticação e rota protegida.
- `src/components/` — layout, navegação e componentes de UI.
- `src/pages/` — Dashboard, Treinos, Exercícios, Calendário, Histórico, Evolução, Modo Treino, Perfil e Login.
- `src/lib/` — utilitários (formatação, CSV e helpers de sessão).
- `src/types.ts` — tipos compartilhados.
