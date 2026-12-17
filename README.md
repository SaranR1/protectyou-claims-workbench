# ProtectYou Insurance – Claims Workbench

A full-stack Claims Workbench application built as part of the **Chubb Engineering Center of Innovation (CECI) Fullstack Developer Take-Home Assessment**.

The application provides insurance claims adjusters with a unified interface to review claims, inspect claimant and policy information, track claim activity, update claim statuses, and manage supporting documents.

---

## 1. Overview

ProtectYou Insurance handles motor and property insurance claims. The Claims Workbench is designed to simplify the adjuster's workflow by bringing key claim information and operations into one application.

The solution consists of:

- **Backend:** ASP.NET Core Web API using C# and .NET 11.
- **Frontend:** Angular 22 with TypeScript.
- **Database:** Microsoft SQL Server.
- **ORM:** Entity Framework Core.
- **Architecture:** Layered application structure separating domain logic, application services, infrastructure, and API concerns.

## 2. Features

### Claims Management
- View the claims caseload.
- Review claim information and associated claimant and policy details.
- View assigned adjusters and repairers.
- Track claim type, incident details, estimated reserve, and amount paid.
- View outstanding liability exposure.

### Claim Status Management
- Update the status of a claim.
- Validate status transitions against the defined claim lifecycle.
- Record status changes in the claim activity history.
- Capture comments associated with status updates.

### Claim Documents
- Upload supporting documents against a claim.
- Store document metadata in SQL Server.
- Store physical files in local application storage.
- Download previously uploaded documents.
- Validate supported file extensions and file size.

### Claim Activity
- Maintain a chronological history of claim events.
- Record events such as claim status changes and document uploads.

## 3. Technology Stack

| Layer | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API |
| Framework | .NET 11 |
| Frontend | Angular 22 |
| Language | TypeScript |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core 11 |
| API Documentation | Swagger / OpenAPI |
| Frontend HTTP | Angular HttpClient |
| Reactive Programming | RxJS |

## 4. Solution Structure

The solution is organized into the following projects:

```text
ClaimsWorkBench.API/
│
├── ClaimsWorkBench.API/
│   ├── Controllers/
│   ├── Program.cs
│   └── appsettings.json
│
├── ClaimsWorkBench.App/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   ├── Validators/
│   └── Repositories/
│
├── ClaimsWorkBench.Domain/
│   ├── Common/
│   ├── Entities/
│   └── Enums/
│
├── ClaimsWorkBench.Infrastructure/
│   ├── Configs/
│   ├── Data/
│   ├── Migrations/
│   ├── Repositories/
│   └── Services/
│
├── claims-workbench-ui/
│   ├── src/
│   │   ├── app/
│   │   ├── environments/
│   │   └── styles.scss
│   ├── package.json
│   └── angular.json
│
└── ClaimsWorkBench.API.slnx
```

The Domain project contains the core business entities and enumerations.

The Application project contains use cases, service abstractions, DTOs, and business workflow coordination.

The Infrastructure project handles persistence, Entity Framework Core configurations, repository implementations, database migrations, and local file storage.

The API project exposes HTTP endpoints and configures dependency injection, middleware, and application startup.

The Angular application provides the adjuster-facing user interface and communicates with the backend through HTTP APIs.

## 5. Domain Model

The primary domain entities are:

- **Claim:** Represents an insurance claim, including its type, status, incident information, financial information, and assignments.
- **Claimant:** Represents the individual associated with the claim.
- **Policy:** Represents the insurance policy associated with the claimant and claim.
- **Adjuster:** Represents the claims adjuster responsible for handling a claim.
- **Repairer:** Represents a repair partner associated with a claim.
- **ClaimEvent:** Maintains the activity history of a claim.
- **ClaimDocument:** Stores metadata for documents attached to a claim.

### Outstanding Liability

Outstanding liability is calculated using:

```csharp
OutstandingLiability = Math.Max(0, EstimatedReserve - AmountPaid);
```

This provides an at-a-glance view of the remaining estimated exposure for a claim.

## 6. Getting Started

### Prerequisites

Install the following:

- .NET 11 SDK
- Node.js and npm
- Microsoft SQL Server
- Visual Studio 2022 or a compatible IDE
- Angular CLI (optional, since the project includes it as a development dependency)

### 6.1 Clone the Repository

```bash
git clone https://github.com/SaranR1/protectyou-claims-workbench.git
cd protectyou-claims-workbench
```

### 6.2 Configure the Database

The backend uses SQL Server.

Update the connection string in:

`ClaimsWorkBench.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ClaimsWorkbenchDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Adjust the server name and authentication settings according to your local SQL Server installation.

### 6.3 Apply Database Migrations

From the repository root, run:

```bash
dotnet tool install --global dotnet-ef
```

If the Entity Framework CLI is already installed, this step can be skipped.

Apply the existing migrations:

```bash
dotnet ef database update --project ClaimsWorkBench.Infrastructure --startup-project ClaimsWorkBench.API
```

The application also seeds sample claims when running in the Development environment and the claims table is empty.

### 6.4 Run the Backend

Open `ClaimsWorkBench.API.slnx` in Visual Studio.

Set `ClaimsWorkBench.API` as the startup project and run using the **IIS Express** profile.

The current Angular environment configuration expects the API at:

```text
https://localhost:44382/api
```

Swagger UI is available at:

```text
https://localhost:44382/swagger
```

If you run the API using a different launch profile or port, update the Angular API URL in:

`claims-workbench-ui/src/environments/environment.ts`

### 6.5 Run the Frontend

Open a terminal and navigate to the Angular application:

```bash
cd claims-workbench-ui
```

Install dependencies:

```bash
npm install
```

Start the development server:

```bash
npm start
```

The Angular application is available at:

```text
http://localhost:4200
```

Ensure the backend is running before using the application.

## 7. API Endpoints

The backend exposes the following claims APIs.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Claims` | Retrieve claims |
| GET | `/api/Claims/{id}` | Retrieve claim details |
| PATCH | `/api/Claims/{id}/status` | Update claim status |
| POST | `/api/Claims/{id}/documents` | Upload a claim document |
| GET | `/api/Claims/{id}/documents/{documentId}` | Download a claim document |

All endpoints are exposed through the Claims controller.

## 8. Key Design Decisions

### Layered Architecture

The solution separates domain entities, application workflows, infrastructure implementations, and API responsibilities.

This separation improves maintainability and makes individual components easier to test and evolve.

### Entity Framework Core

Entity Framework Core with SQL Server was selected for relational persistence.

The domain relationships and database constraints are configured through entity configurations, while migrations provide a repeatable approach to database schema management.

### DTO-Based API Contracts

The API uses request and response DTOs rather than exposing persistence entities directly.

This keeps the frontend contract independent of the internal database model and allows the API response structure to evolve separately.

### Claim Status Validation

Claim status transitions are validated through a dedicated validator.

This prevents arbitrary status changes and keeps the claim lifecycle rules in one place.

### Claim Activity History

Status changes and document uploads create claim events. This provides a basic audit trail of important claim operations.

### Local Document Storage

Document binaries are stored in the local application storage, while document metadata is maintained in SQL Server.

This keeps file content separate from relational data and allows the storage implementation to be replaced with cloud or object storage in the future.

### Angular Frontend

Angular was selected to build a structured, component-based interface.

Its routing, dependency injection, HTTP client, and RxJS capabilities support a maintainable frontend for claims workflows.

## 9. Error Handling and Operational Considerations

The current implementation includes:

- Validation of claim status transitions.
- Not-found responses for missing claims and documents.
- Bad-request responses for invalid status updates and document uploads.
- File extension and size validation.
- Database persistence through Entity Framework Core.
- Cleanup of locally stored files when document persistence fails.

The current implementation is a local assessment solution. Additional work is required before production deployment, particularly around security, resilience, and operational monitoring.

## 10. Known Gaps and Future Improvements

The following are areas that could be addressed in a subsequent iteration:

1. **Authentication and Authorization:** Introduce authentication and role-based access control for adjusters, administrators, and other users.
2. **Repairer Communication:** Integrate a communication workflow for sending updates and requests to partner repairers.
3. **Document Security:** Add file-content validation, malware scanning, and configurable storage policies.
4. **Cloud Storage:** Replace local file storage with Azure Blob Storage or an equivalent object storage solution.
5. **Concurrency Handling:** Introduce optimistic concurrency controls to protect against simultaneous claim updates.
6. **Scalability:** Add pagination, filtering, sorting, and search for larger claims caseloads.
7. **Testing:** Expand automated unit, integration, and frontend tests for critical workflows.
8. **Observability:** Introduce structured logging, correlation IDs, and application health monitoring.
9. **Resilience:** Improve handling of transient database failures, storage failures, and partial operations.
10. **Deployment:** Add containerization and deployment configuration when moving beyond local execution.

## 11. Sample Data

The application seeds sample data in the Development environment when the claims table is empty.

The initial data includes:

| Claim Number | Claim Type | Status | Estimated Reserve | Amount Paid | Outstanding Liability |
|---|---|---|---:|---:|---:|
| CLM-2026-0001 | Motor | Under Review | ₹2,50,000 | ₹50,000 | ₹2,00,000 |
| CLM-2026-0002 | Property | Pending Documents | ₹4,00,000 | ₹0 | ₹4,00,000 |

The sample records are intended for local demonstration and testing.
