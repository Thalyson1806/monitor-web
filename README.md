# MonitorWeb

> Sistema de monitoramento de servidores self-hosted com métricas em tempo real, alertas, notificações por e-mail e modo kiosk para sala de servidores.

![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React_18-20232A?style=flat&logo=react&logoColor=61DAFB)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=flat&logo=typescript&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat&logo=postgresql&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-512BD4?style=flat&logo=dotnet&logoColor=white)
![TailwindCSS](https://img.shields.io/badge/TailwindCSS-06B6D4?style=flat&logo=tailwindcss&logoColor=white)
![License](https://img.shields.io/badge/Licença-MIT-green?style=flat)

---

## Screenshots

![Dashboard](docs/screenshots/Dashboard.png)

![Métricas](docs/screenshots/metricas.png)

---

## Sobre o projeto

MonitorWeb é uma solução de monitoramento full-stack, self-hosted, criada para acompanhar a saúde de múltiplos servidores em tempo real. Um agente leve e multiplataforma roda em cada máquina, coleta métricas do sistema e as envia para a API a cada poucos segundos. O dashboard atualiza ao vivo via SignalR — sem precisar recarregar a página.

Desenvolvido como um sistema completo seguindo os princípios de Clean Architecture no backend e uma SPA moderna com React no frontend.

---

## Funcionalidades

- **Dashboard em tempo real** — gráficos de CPU, RAM, disco e rede atualizados via WebSockets (SignalR)
- **Monitoramento multi-servidor** — servidores Linux e Windows ilimitados, cada um com sua página de detalhes
- **Alertas automáticos** — dispara quando CPU/RAM/Disco ultrapassam 90% ou um servidor fica offline por mais de 2 minutos
- **Notificações por e-mail** — e-mails HTML via SMTP (MailKit) quando os limites são atingidos
- **Modo claro / escuro** — alternância salva no localStorage
- **Modo Wall** — tela cheia no `/wall`, sem login, ideal para uma TV na sala de servidores
- **Integração NetDesk** — botão opcional em cada servidor para acesso rápido a um painel de acesso remoto self-hosted
- **Agente multiplataforma** — roda como serviço no Windows (NSSM) e Linux (systemd)
- **Auto-registro do agente** — o agente se registra sozinho na primeira execução, sem configuração manual

---

## Stack

| Camada | Tecnologia |
|---|---|
| Backend API | C# .NET 8, ASP.NET Core — Clean Architecture (Domain / Application / Infrastructure / Api) |
| Banco de dados | PostgreSQL 16 via Entity Framework Core 8 (migrations code-first) |
| Tempo real | ASP.NET Core SignalR |
| Autenticação | JWT (usuários do dashboard) + API Key (agentes) |
| Frontend | React 18, TypeScript, Vite, TailwindCSS, Recharts |
| Agente | .NET 8 Worker Service (multiplataforma) |
| E-mail | MailKit via SMTP com StartTls |
| Proxy reverso | nginx |

---

## Arquitetura

```
monitor-web/
├── backend/
│   ├── MonitorWeb.Domain/          # Entidades e enums — sem dependências externas
│   ├── MonitorWeb.Application/     # DTOs, interfaces, regras de negócio
│   ├── MonitorWeb.Infrastructure/  # EF Core, repositórios, serviço de e-mail
│   └── MonitorWeb.Api/             # Controllers, hub SignalR, configuração de DI
├── frontend/                       # SPA React + Vite
├── agent/
│   └── MonitorAgent/               # .NET 8 Worker Service
├── docker-compose.yml
└── docker-compose.dev.yml          # Dev: somente PostgreSQL via Docker
```

O backend segue Clean Architecture — as camadas Domain e Application não possuem dependências de infraestrutura. Os repositórios são injetados via interfaces, tornando a lógica de negócio totalmente testável.

---

## Como rodar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [Docker](https://www.docker.com/)

### 1. Sobe o PostgreSQL

```bash
docker compose -f docker-compose.dev.yml up -d
```

### 2. Sobe a API

```bash
cd backend/MonitorWeb.Api
dotnet run
# http://localhost:5000
```

As migrations do EF Core são aplicadas automaticamente na primeira execução.

Crie o primeiro usuário admin:

```bash
curl -X POST http://localhost:5000/api/auth/init-admin \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

### 3. Sobe o frontend

```bash
cd frontend
npm install
npm run dev
# http://localhost:3000
```

### 4. Sobe o agente

Edite `agent/MonitorAgent/appsettings.json` e defina o `ApiBaseUrl`:

```json
{
  "Agent": {
    "ApiBaseUrl": "http://localhost:5000",
    "CollectIntervalSeconds": 10
  }
}
```

Depois execute:

```bash
cd agent/MonitorAgent
dotnet run
```

O agente se registra automaticamente na primeira execução e salva o `ServerId` e `ApiKey` em `agent-state.json`. O servidor monitorado aparece no dashboard em segundos.

---

## Configuração

### Backend — `appsettings.json`

| Chave | Descrição |
|-------|-----------|
| `ConnectionStrings:DefaultConnection` | String de conexão do PostgreSQL |
| `Jwt:Secret` | Chave de assinatura JWT (mínimo 32 caracteres) |
| `Email:Enabled` | `true` para habilitar alertas por e-mail |
| `Email:SmtpHost` / `SmtpPort` | Dados do servidor SMTP |
| `Email:Username` / `Password` | Credenciais SMTP |
| `Email:To` | Endereço de destino dos alertas |

Em produção, sobrescreva os segredos via `appsettings.Production.json` (não commitado) ou variáveis de ambiente.

### Frontend — `.env`

Copie `.env.example` para `.env`:

```env
# Opcional: URL do seu painel NetDesk (MeshCentral)
VITE_NETDESK_URL=https://seu-servidor:4430
```

---

## Endpoints da API

| Método | Rota | Auth | Descrição |
|--------|------|------|-----------|
| POST | `/api/auth/login` | — | Login, retorna JWT |
| POST | `/api/auth/init-admin` | — | Criação do primeiro admin |
| GET | `/api/dashboard` | JWT | Estatísticas gerais |
| GET | `/api/servers` | JWT | Lista todos os servidores |
| GET | `/api/servers/:id` | JWT | Detalhe do servidor |
| PUT | `/api/servers/:id/nickname` | JWT | Renomear servidor |
| POST | `/api/metrics` | API Key | Agente envia métricas |
| GET | `/api/metrics/:serverId` | JWT | Histórico de métricas |
| GET | `/api/alerts` | JWT | Todos os alertas |
| GET | `/api/alerts/server/:id` | JWT | Alertas por servidor |
| POST | `/api/agent/register` | — | Auto-registro do agente |

### Hub SignalR — `/hubs/monitor`

Autenticação: JWT via query param `?access_token=`.

| Evento | Payload |
|--------|---------|
| `MetricUpdate` | `MetricDto` |
| `NewAlert` | `AlertDto` |
| `ServerStatusChange` | `{ serverId, status }` |

---

## Limites de alerta

| Métrica | Limite |
|---------|--------|
| CPU | > 90% |
| RAM | > 90% |
| Disco | > 90% |
| Servidor offline | > 2 minutos |

---

## Deploy em produção (Windows Server)

O stack pode ser implantado em um Windows Server sem Docker:

1. Instale o **PostgreSQL para Windows**
2. Publique a API: `dotnet publish -c Release`
3. Rode a API como serviço Windows com [NSSM](https://nssm.cc/)
4. Faça o build do frontend: `npm run build`
5. Sirva a SPA e faça proxy de `/api/` e `/hubs/` com **nginx para Windows**
6. Instale o agente em cada máquina e rode-o como serviço com NSSM

---

## Licença

[MIT](LICENSE)