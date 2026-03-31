# MCP Gateway Design

## Purpose

This solution should use a single MCP gateway server as the backend's only MCP endpoint. That gateway owns the real outbound integrations and exposes a clean, namespaced tool catalog to the application.

## Recommended Topology

1. Angular frontend calls the .NET API
2. .NET API calls one MCP gateway
3. The MCP gateway calls:
   - Microsoft Graph for one approved SharePoint site
   - One approved third-party REST API

The .NET API should not need direct knowledge of SharePoint credentials or third-party API credentials for agent workflows. Those secrets should stay inside the MCP gateway.

## Connector Layout

### SharePoint Connector

Use for document and metadata access from exactly one approved SharePoint site.

Recommended identity model:

- Microsoft Entra application identity
- Microsoft Graph app-only access
- `Sites.Selected` permission rather than tenant-wide SharePoint read access

Recommended responsibilities:

- Resolve site, drive, folder, and item identifiers
- List folders and documents
- Read document metadata
- Download or stream document content
- Optionally expose document content as MCP resources when the client needs context loading

### External API Connector

Use for structured data retrieval from the third-party API.

Recommended responsibilities:

- Encapsulate vendor authentication
- Normalize vendor-specific pagination and filters
- Translate vendor payloads into stable MCP tool outputs
- Handle retries, rate limits, and transient error mapping

## Tool Naming Pattern

Use namespaced tools so one gateway can host both connectors safely.

### SharePoint Tools

- `sharepoint.list_documents`
- `sharepoint.get_document_metadata`
- `sharepoint.download_document`
- `sharepoint.search_documents`

### External API Tools

- `externalApi.get_reference_data`
- `externalApi.search_records`
- `externalApi.get_record_details`

## Resource Pattern

When documents should be provided as model context, expose them as MCP resources in addition to tools.

Suggested examples:

- `sharepoint://documents/{folderPath}`
- `sharepoint://document/{driveId}/{itemId}`

Tools are better for actions and queries. Resources are better for contextual content that the host may want to browse, attach, or cache.

## Configuration in This Repo

The backend now treats MCP as a single gateway with a declared catalog:

- [appsettings.json](/home/suman/project-architechture-setup/backend/src/Api/ProjectArchitectureSetup.Api/appsettings.json)
- [docker-compose.yml](/home/suman/project-architechture-setup/docker-compose.yml)

The API exposes:

- `GET /api/agent/overview`
- `GET /api/agent/catalog`
- `POST /api/agent/tools/invoke`

The current backend validates tool calls against the configured tool catalog before forwarding them to the MCP gateway.

## Suggested Real MCP Server Internals

Inside the MCP gateway itself, use this internal structure:

- `connectors/sharepoint`
- `connectors/external-api`
- `tools/sharepoint/*`
- `tools/external-api/*`
- `resources/sharepoint/*`

## Recommendation

Start with one MCP gateway server and two internal connectors.

Split into separate MCP servers only if one of these becomes true:

- different teams own each connector
- scaling patterns differ substantially
- security boundaries require full process or network isolation
- one connector needs a separate deployment lifecycle
