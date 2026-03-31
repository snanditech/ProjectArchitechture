# Solution Requirements Document

## 1. Purpose

This document defines the initial requirements for a project architecture consisting of:

- An Angular frontend authenticated with Microsoft Entra ID (formerly Azure Active Directory / Azure AD)
- A .NET backend following Clean Architecture principles
- A dedicated database access layer
- A dedicated agent connectivity layer using the MCP server concept
- Deployment readiness for Azure App Service with containers or Azure Kubernetes Service (AKS)

This is a draft for review before finalizing the solution design and implementation plan.

## 2. Business Goal

Build a secure, modular, cloud-ready application platform that:

- Supports enterprise authentication using Microsoft identity
- Separates business logic, infrastructure, and external integrations cleanly
- Can persist and retrieve data from a database
- Can integrate with agent-based services through an MCP-compatible connectivity layer
- Can be hosted in Azure using either a simpler managed platform or a Kubernetes-based platform

## 3. Scope

### In Scope

- Angular frontend application
- Authentication integration with Microsoft Entra ID
- .NET backend API
- Clean Architecture-based backend structure
- Separate persistence/infrastructure layer for database interaction
- Separate integration layer for agent/MCP server connectivity
- Environment-aware deployment design for Azure
- Basic non-functional requirements for security, maintainability, scalability, and observability

### Out of Scope for Initial Phase

- Detailed UI/UX design
- Detailed database schema design
- Final MCP server vendor/product selection
- Full DevOps pipeline implementation
- Detailed cost estimation for Azure hosting
- Multi-region disaster recovery design

## 4. High-Level Architecture

The solution should follow a modular architecture with clear separation of concerns.

### Proposed Solution Components

1. Angular frontend application
2. .NET Web API backend
3. Domain and application core following Clean Architecture
4. Persistence layer for database access
5. Agent connectivity layer for MCP-based integrations
6. Azure hosting and deployment infrastructure

### Recommended Repository and Folder Strategy

For the current phase, the workspace should keep frontend and backend in separate folders with clear ownership boundaries:

- `frontend/` for Angular application
- `backend/` for .NET solution
- `infra/` for deployment/container/IaC assets
- `docs/` for architecture and requirement documents

Future direction:

- The Angular application and .NET backend are expected to move into separate repositories later
- The structure should therefore avoid unnecessary cross-project coupling and keep shared concerns documented rather than tightly embedded

## 5. Frontend Requirements

### Technology

- Framework: Angular
- Authentication library: Microsoft Authentication Library (MSAL) for Angular
- Communication: REST API integration with backend

### Functional Requirements

- Users must sign in using Microsoft Entra ID
- Frontend must support authenticated and unauthenticated routes
- Frontend must acquire and send bearer tokens to the backend API
- Frontend must support role-based or policy-based UI access if required later
- Frontend should be configurable per environment for identity and API endpoints

### Non-Functional Requirements

- Clean modular Angular project structure
- Environment-specific configuration for dev/test/prod
- Secure token handling using recommended MSAL browser practices
- Responsive UI readiness for desktop-first enterprise use

## 6. Backend Requirements

### Technology

- Platform: .NET
- API Style: RESTful Web API
- Architecture Pattern: Onion Architecture aligned with Clean Architecture principles

### Backend Architectural Layers

The backend should use Onion Architecture as the implementation pattern for the previously stated Clean Architecture goals. In practice, this means the core business logic stays at the center, while infrastructure concerns such as database access, MCP connectivity, and hosting remain in outer layers and depend inward on abstractions.

The backend should be split into distinct projects/layers:

1. `API/Presentation Layer`
   - Exposes HTTP endpoints
   - Handles request/response contracts
   - Performs authentication/authorization enforcement

2. `Application Layer`
   - Contains use cases, service orchestration, DTOs, and interfaces
   - Coordinates business workflows
   - Must not depend directly on infrastructure implementations

3. `Domain Layer`
   - Contains core business entities, value objects, domain rules, and domain services
   - Must remain independent of frameworks and infrastructure

4. `Infrastructure.Persistence Layer`
   - Handles database connectivity and data access
   - Implements repository interfaces or data services defined by the application layer
   - Manages ORM configuration, migrations, and persistence concerns

5. `Infrastructure.AgentConnectivity Layer`
   - Handles communication with MCP-compatible servers/services
   - Encapsulates protocols, client adapters, serialization, retries, and external connectivity rules
   - Shields the application layer from MCP-specific implementation details

### Functional Requirements

- Backend must expose secure APIs for frontend consumption
- Backend must validate Microsoft Entra ID access tokens
- Backend must implement business logic through application use cases
- Backend must connect to a database through a dedicated persistence layer
- Backend must integrate with agent services through a dedicated MCP connectivity layer
- Backend must support environment-based configuration

### Non-Functional Requirements

- Maintainable and testable codebase
- Strict separation between business logic and infrastructure
- Dependency injection across layers
- Structured logging
- Readiness for horizontal scaling
- Support for containerized deployment

### Architectural Intent

- The domain layer must remain the innermost and most stable part of the system
- The application layer should define interfaces for persistence and external integrations
- Infrastructure projects such as Azure SQL access and MCP connectivity must implement those interfaces from the outside
- API/presentation should remain an outer layer and should not contain business rules

## 7. Authentication and Authorization Requirements

- Identity provider: Microsoft Entra ID
- Frontend must authenticate users interactively
- Backend must validate JWT bearer tokens issued by Microsoft Entra ID
- Authorization should be designed for role-based access control
- Sensitive configuration such as client IDs, tenant IDs, secrets, and endpoints must be externalized via environment or secret store

### Initial Implementation Note

- Role-based authorization is preferred in the target design
- If role definitions or mappings are not finalized during the first implementation pass, authorization attributes and policies may be scaffolded and temporarily commented out until finalized
- Authentication wiring should still be implemented in a production-ready way from the beginning

## 8. Database and Persistence Requirements

### Core Requirements

- A dedicated persistence layer must be used for database access
- Database technology should be replaceable with minimal impact on core business logic
- Data access concerns must remain outside the domain and application core
- Database migrations should be manageable through the persistence project

### Selected Initial Direction

- Database: Azure SQL
- Data access approach: Dapper

Rationale:

- Azure SQL aligns well with the intended Azure hosting model
- Dapper is preferred for performance and lightweight data access control

Design note:

- All SQL access should remain isolated inside the persistence layer so the application and domain layers remain clean

## 9. Agent Connectivity Requirements

### Purpose

The solution requires a separate layer to communicate with agent systems using the MCP server concept.

### Requirements

- MCP integration logic must be isolated from business logic
- The application layer should depend only on interfaces/abstractions
- The agent connectivity layer should support:
  - Request/response handling
  - Connection configuration per environment
  - Error handling and retry policies
  - Logging and tracing for external calls
  - An initial single MCP server integration, with future extensibility for multiple MCP server implementations if needed

### Design Expectation

The MCP layer should be treated as an external integration boundary, similar to any third-party platform connector.

## 10. Deployment and Hosting Requirements

The architecture should remain portable, but the initial hosting target is Azure App Service using containers.

### Primary Initial Target: Azure App Service with Containers

Use because:

- Simpler operational model is preferred
- Team wants faster initial deployment
- Kubernetes-level orchestration is not required immediately

Requirements:

- Frontend and backend should be containerizable
- Environment configuration must be externalized
- Logs and application settings should integrate with Azure services
- The deployment model should stay compatible with future migration to AKS if needed

### Option 2: Azure Kubernetes Service (AKS)

Use when:

- Advanced scaling or orchestration is required
- Multiple services are expected to evolve over time
- Stronger platform control and extensibility are needed

Requirements:

- All deployable components should be container-ready
- Health checks/readiness checks should be supported
- Configuration and secrets should be injectable at runtime
- Architecture should avoid tight coupling to App Service-specific behaviors

### Deployment Design Principle

The initial solution should be designed so hosting can start on Azure App Service and later move to AKS with minimal application-layer refactoring.

## 11. Security Requirements

- All APIs must require authenticated access unless explicitly marked public
- HTTPS must be enforced in all non-local environments
- Secrets must not be stored in source code
- Token validation must be handled using Microsoft identity best practices
- Backend-to-external-service communication must support secure configuration
- Audit-friendly logging should be considered for authentication and critical actions

## 12. Observability and Operations Requirements

- Centralized application logging
- Correlation between frontend request flow and backend processing where practical
- Health endpoint support for backend services
- Error diagnostics for database and MCP integration failures
- Azure monitoring readiness, such as Application Insights integration later

## 13. Quality Requirements

- Unit testing for domain and application layers
- Integration testing for persistence and API layers
- Clear interface boundaries for external dependencies
- Coding standards and project templates that support long-term maintainability

## 14. Assumptions

- The frontend and backend will be developed as separate deployable applications
- The backend will expose APIs consumed by the Angular frontend
- Microsoft Entra ID will be the single sign-on provider
- The initial database will be Azure SQL
- MCP connectivity will be treated as a pluggable infrastructure concern
- Container-based deployment is required even if the first target is App Service
- Dapper will be used in the persistence layer for initial data access
- The first MCP integration will target a single MCP server
- Role-based authorization is a preferred requirement, though some authorization rules may be staged during initial implementation

## 15. Confirmed Direction

The following decisions are now taken as the current baseline:

1. Frontend and backend should live in separate folders now and be easy to separate into different repositories later
2. Azure SQL is the preferred initial database
3. Dapper is the preferred initial data access technology
4. Azure App Service with containers is the initial hosting target
5. The MCP layer will integrate with a single MCP server initially
6. Role-based authorization is preferred, but authorization code may be scaffolded and temporarily commented out until roles are finalized

## 16. Recommended Next Step

After your review, the next document should be a detailed solution architecture covering:

- Project structure
- Backend project breakdown
- Authentication flow
- Deployment flow
- Technology choices
- Environment strategy
- Initial implementation roadmap
