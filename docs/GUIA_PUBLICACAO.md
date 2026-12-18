# Guia de publicação (orientação) — Ritmo Fitness

> Objetivo: orientar uma publicação futura. **Nada aqui foi publicado.** Nenhum serviço pago é necessário.

## Visão importante (arquitetura)

- **Frontend**: SPA React/Vite (`frontend/`) — gera arquivos estáticos no build.
- **Backend**: ASP.NET Core 8 Web API (`src/Ritmo.Api`).
- **Banco**: PostgreSQL.
- O frontend chama a API por `/api` (proxy no dev). Em produção, você precisa:
  1. servir o frontend, e
  2. encaminhar `/api` para a API (reverse proxy) **ou** configurar a URL da API no frontend.

## Pré-requisitos (gratuitos)

- .NET SDK/Runtime 8 (`net8.0`)
- Node.js 20+
- PostgreSQL 16+

## Variáveis/configuração que devem ser ajustadas no ambiente

- `ConnectionStrings:DefaultConnection` — connection string do Postgres do ambiente.
- `Jwt:Key` — **trocar** o valor de desenvolvimento por uma chave forte (segredo do ambiente). Não commitar segredo real.
- `Jwt:Issuer` / `Jwt:Audience` — manter coerentes com o ambiente.
- CORS (`src/Ritmo.Api/Program.cs`): hoje está `AllowAnyOrigin` (ok para dev). Para publicação, restringir às origens reais do frontend.

## Build local (validação antes de publicar)

```bash
# backend
DOTNET_ROOT=/opt/homebrew/opt/dotnet@8/libexec /opt/homebrew/opt/dotnet@8/bin/dotnet build Ritmo.sln
DOTNET_ROOT=/opt/homebrew/opt/dotnet@8/libexec /opt/homebrew/opt/dotnet@8/bin/dotnet test tests/Ritmo.Api.Tests/Ritmo.Api.Tests.csproj

# frontend
cd frontend
npm ci
npm run build
```

O build do frontend gera `frontend/dist/`.

## Opções de publicação (gratuitas, sem lock-in pago)

### Opção A — Docker/Compose (a mais simples para demo própria)

- O repositório já tem `docker-compose.yml` para Postgres (porta 5433).
- Para publicação completa, criar (quando decidir) um Dockerfile para a API e servir o `frontend/dist` via proxy (Nginx/Caddy) apontando `/api` para a API.
- Vantagem: reproduzível; roda em qualquer VPS/PC com Docker.

### Opção B — API + estático separados

- Hospedar `frontend/dist` como site estático (qualquer servidor estático gratuito/self-host).
- Hospedar a API .NET em um host com suporte a .NET 8.
- Configurar proxy/rewrites para `/api` -> API (ou ajustar o cliente para URL absoluta).

### Opção C — Self-host (máquina própria/VPS)

- Postgres como serviço.
- API como serviço `systemd` rodando `dotnet Ritmo.Api.dll`.
- Nginx servindo `frontend/dist` e fazendo proxy de `/api` para `http://localhost:5180`.

Exemplo de ideia de Nginx (ajustar caminhos/domínio):

```nginx
server {
  listen 80;
  server_name seu-dominio;

  root /var/www/ritmo/dist;
  index index.html;

  location /api/ {
    proxy_pass http://127.0.0.1:5180/api/;
    proxy_http_version 1.1;
    proxy_set_header Host $host;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
  }

  location / {
    try_files $uri $uri/ /index.html;
  }
}
```

## Banco/migrações em produção

- A API aplica `MigrateAsync()` + seed no startup (inclui usuários de demo). Para ambiente real:
  - manter a migration;
  - revisar o seed (usuários `admin/dev` com senha fixa são apenas para demo local) — **decisão crítica antes de publicar**.
- Faça backup do banco antes de atualizar.

## Checklist antes de publicar (recomendado)

- [ ] Trocar `Jwt:Key` por segredo forte via variável de ambiente/secret.
- [ ] Restringir CORS para a origem real.
- [ ] Desabilitar/ajustar seed de usuários demo em ambiente real.
- [ ] HTTPS no proxy.
- [ ] Validar fluxo: login, criar ficha, agendar, iniciar sessão, registrar, concluir, histórico/evolução/exportar.
- [ ] Confirmar que não há dados sensíveis no repositório.

## Observação

Este guia é apenas orientação. Nenhuma etapa de publicação foi executada neste ambiente.
