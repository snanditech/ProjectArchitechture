# Project Architecture Setup

Starter implementation for:

- Angular frontend with Microsoft Entra ID authentication
- .NET 8 Web API using Onion Architecture
- Azure SQL access through Dapper
- Dedicated MCP server connectivity layer
- Containerized deployment targeting Azure App Service first

## Repository Layout

- `frontend/`: Angular standalone application with runtime environment config
- `backend/`: .NET 8 solution using Onion Architecture
- `infra/`: Azure App Service deployment assets
- `docs/`: requirements and architecture documentation

## Backend Projects

- `ProjectArchitectureSetup.Domain`: core entities and rules
- `ProjectArchitectureSetup.Application`: use cases, contracts, service abstractions
- `ProjectArchitectureSetup.Infrastructure.Persistence`: Azure SQL + Dapper implementation
- `ProjectArchitectureSetup.Infrastructure.AgentConnectivity`: MCP server client implementation
- `ProjectArchitectureSetup.Api`: REST API, Azure AD auth, Swagger, CORS

## Frontend Highlights

- Azure AD authentication via `@azure/msal-browser`
- Runtime config loaded from `assets/config/app-config.json`
- Protected `/workspace` route
- API token attachment through an HTTP interceptor
- Workspace UI for work items and MCP tool invocation

## Quick Start

### Backend

```bash
dotnet build backend/ProjectArchitectureSetup.sln
dotnet test backend/ProjectArchitectureSetup.sln
dotnet run --project backend/src/Api/ProjectArchitectureSetup.Api
```

### Frontend

```bash
cd frontend
npm install
npm run build
npm start
```

## Configuration

### Backend `appsettings.json`

- `AzureAd`: tenant, client ID, and API audience
- `ConnectionStrings:SqlDatabase`: Azure SQL connection string
- `SqlDatabase:InitializeSchemaOnStartup`: optional schema bootstrap
- `ApplicationLogging`: structured console logging, correlation ID header, slow request threshold, optional SQL sink
- `McpServer`: single MCP server endpoint and timeout

### Frontend runtime config

Edit:

- `frontend/public/assets/config/app-config.json`

For containerized hosting, the frontend image uses `frontend/public/assets/config/app-config.template.json` plus environment variables at startup.

## Container Usage

### Local compose

```bash
docker compose up --build
```

### App Service deployment assets

See:

- `infra/appservice/main.bicep`
- `infra/appservice/main.parameters.json`

## Notes

- Role-based authorization is scaffolded conceptually but role-specific policies are intentionally deferred until Entra roles are finalized.
- The MCP integration assumes a JSON-RPC style `tools/call` endpoint and is designed to be adapted once the target server contract is finalized.
- The API emits structured JSON logs to stdout for container platforms such as AKS. Optional SQL-backed log persistence can be enabled with `ApplicationLogging:Database:Enabled=true`, which writes higher-severity logs to `dbo.ApplicationLogs`.
