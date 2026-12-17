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

Update the
