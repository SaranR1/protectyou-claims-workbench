# AI Working Journal
## ProtectYou Insurance – Claims Workbench

**Assessment:** CECI Fullstack Developer Take-Home Assessment  
**Role:** Fullstack Developer  
**Project:** ProtectYou Insurance – Claims Workbench  
**Developer:** Saran Ramamoorthy  
**Backend:** C# / ASP.NET Core Web API  
**Frontend:** Angular / TypeScript  
**Database:** Microsoft SQL Server  
**AI Assistance:** ChatGPT

---

## 1. Purpose of This Journal

This journal documents how AI assistance was used during the design, implementation, debugging, and review of the Claims Workbench application.

AI was used as a development assistant for exploring architectural approaches, understanding implementation trade-offs, generating and reviewing code, and troubleshooting issues.

The final implementation decisions, code changes, testing, and acceptance of suggested solutions remained the developer's responsibility.

The objective was not simply to generate code, but to use AI to accelerate development while critically evaluating its recommendations against the project requirements.

---

## 2. Development Journal

### Entry 1 – Understanding the Assessment and Breaking Down the Problem

**Activity:** Requirement analysis and initial planning

**Problem / Objective:**

The assessment described a claims management workbench but intentionally left the application architecture, API contract, data model, and frontend structure open for interpretation.

The first challenge was identifying the essential functionality that could realistically be delivered within the assessment time constraint.

**AI Assistance:**

Used ChatGPT to break down the assessment into functional areas:

- Claims management and caseload visibility.
- Claimant and policy information.
- Claim status lifecycle.
- Claim activity and event history.
- Supporting document management.
- Financial exposure and outstanding liability.
- Frontend and backend integration.

AI also helped identify the importance of prioritizing the main adjuster workflow instead of spending time on peripheral functionality.

**Developer Decision:**

Prioritized a functional end-to-end claims workflow covering claim listing, claim details, status updates, activity history, and document upload/download.

The implementation was kept within a single backend application and a separate Angular frontend rather than introducing unnecessary distributed services.

**Outcome:**

Established the initial scope and implementation direction.

---

### Entry 2 – Technology Selection and Solution Architecture

**Activity:** Technology and architecture decisions

**Problem / Objective:**

The assessment allowed different backend, frontend, and database technologies. The challenge was selecting a stack that could support the requirements while remaining practical to implement and demonstrate.

**AI Assistance:**

Discussed technology choices and architectural responsibilities with ChatGPT.

Explored the responsibilities of:

- Domain layer.
- Application layer.
- Infrastructure layer.
- API layer.
- Angular frontend.

AI also helped evaluate the benefits of separating domain entities, application workflows, persistence concerns, and HTTP endpoints.

**Developer Decision:**

Selected:

- ASP.NET Core Web API for backend development.
- Angular for the frontend.
- SQL Server for relational persistence.
- Entity Framework Core for database access.

Adopted a layered architecture to separate business concepts, application workflows, infrastructure implementations, and API responsibilities.

**Trade-off Considered:**

A simpler single-project backend would have required less initial setup. However, a layered structure provides clearer boundaries and makes future changes easier to manage.

A microservices architecture was not selected because the assessment scope did not justify the additional operational complexity.

**Outcome:**

Established the technology stack and project structure.

---

### Entry 3 – Domain Modelling and Database Design

**Activity:** Designing the claims domain

**Problem / Objective:**

The application needed to represent the core insurance claims domain and maintain relationships between claims, claimants, policies, adjusters, repairers, documents, and events.

**AI Assistance:**

Used ChatGPT to discuss entity responsibilities, relationships, and the information required by an adjuster.

Explored the following entities:

- Claim
- Claimant
- Policy
- Adjuster
- Repairer
- ClaimEvent
- ClaimDocument

AI also helped review the use of enumerations for claim status, claim type, event type, and document type.

**Developer Decision:**

Implemented the domain entities and their relationships in the Domain project.

Used Entity Framework Core configurations to define relationships, database constraints, indexes, and property precision.

The Claim entity maintains financial information such as estimated reserve and amount paid.

Outstanding liability is calculated as:

`Outstanding Liability = Max(0, Estimated Reserve - Amount Paid)`

**Trade-off Considered:**

Storing outstanding liability separately would require keeping the stored value synchronized whenever reserve or payment amounts change.

Calculating it from the underlying financial values avoids this particular synchronization issue.

**Outcome:**

Established the domain model and relational persistence structure.

---

### Entry 4 – Implementing the Backend API and Application Services

**Activity:** Backend implementation

**Problem / Objective:**

The frontend required a consistent API contract to retrieve claims, display claim details, update claim status, and manage supporting documents.

**AI Assistance:**

Used ChatGPT to review the responsibilities of controllers, application services, repository abstractions, DTOs, and dependency injection.

Discussed the separation between HTTP request handling and business workflow execution.

**Developer Decision:**

Implemented the claims workflow using:

- Claims controller.
- Claim service.
- Claim repository abstraction.
- Request and response DTOs.
- Entity Framework Core persistence.

The implemented API endpoints include:

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/Claims` | Retrieve claims |
| GET | `/api/Claims/{id}` | Retrieve claim details |
| PATCH | `/api/Claims/{id}/status` | Update claim status |
| POST | `/api/Claims/{id}/documents` | Upload a document |
| GET | `/api/Claims/{id}/documents/{documentId}` | Download a document |

DTOs were used to avoid exposing persistence entities directly through the API.

**Outcome:**

Established the backend operations required by the Angular application.

---

### Entry 5 – Claim Status Lifecycle and Validation

**Activity:** Implementing claim status transitions

**Problem / Objective:**

A claim should not move arbitrarily between statuses. The application needed to enforce valid transitions and maintain an activity history.

**AI Assistance:**

Discussed ways to implement status transition validation and maintain a record of previous and new statuses.

AI helped review the use of a dedicated validator rather than embedding all transition rules directly inside the controller.

**Developer Decision:**

Implemented a dedicated status transition validator.

The claim lifecycle includes:

- Submitted
- Under Review
- Pending Documents
- Assessment In Progress
- Approved
- Rejected
- Settled
- Closed

The validator checks whether a requested transition is allowed before the claim is updated.

Status changes also generate ClaimEvent records containing relevant information about the transition and associated comments.

**Debugging Observation:**

During implementation, an Entity Framework Core concurrency exception occurred when saving a status update.

The generated SQL showed that EF Core attempted to update a newly created claim event instead of inserting it.

**AI Assistance and Investigation:**

Used ChatGPT to investigate entity tracking behaviour, relationship handling, and the difference between adding a new entity to a tracked navigation collection and explicitly adding it to the DbContext.

**Developer Action:**

Reviewed the repository implementation and changed the event persistence operation to explicitly add the new event through the DbContext.

**Outcome:**

The status update workflow was subsequently confirmed to be working.

This was an important example of investigating the underlying persistence behaviour instead of applying a superficial workaround.

---

### Entry 6 – Angular Frontend and API Integration

**Activity:** Implementing the claims user interface

**Problem / Objective:**

The application needed an interface that allowed an adjuster to review the caseload and navigate into individual claims without repeatedly switching between separate screens.

**AI Assistance:**

Used ChatGPT for Angular implementation guidance, component organization, routing, API integration, TypeScript model definitions, and debugging.

Discussed the use of Angular services and HttpClient to centralize backend communication.

**Developer Decision:**

Implemented the Angular application with:

- Main layout.
- Dashboard.
- Claims listing.
- Claim details view.
- Routing between claims and their details.
- Angular service for API communication.

The frontend uses TypeScript interfaces to represent the API response models.

**Debugging Observations:**

During implementation, TypeScript compilation errors occurred because of duplicate document properties and an incomplete document interface.

AI assistance was used to investigate the type mismatch.

**Developer Action:**

Reviewed the claim model and retained a single documents property using the ClaimDocument interface. Updated the interface to include the fields required by the document functionality.

**Outcome:**

Resolved the reported TypeScript model errors and continued with frontend integration.

---

### Entry 7 – Document Upload and Download

**Activity:** Implementing claim document management

**Problem / Objective:**

Adjusters need to attach supporting documents such as identity proofs, damage photographs, repair estimates, and invoices to individual claims.

The application needed to store document metadata and provide access to the associated file.

**AI Assistance:**

Discussed approaches for separating file storage from relational database persistence.

Evaluated the use of an IFileStorageService abstraction and a local file storage implementation.

AI also helped review file size validation, extension validation, storage keys, and cleanup behaviour when persistence fails.

**Developer Decision:**

Implemented document management using:

- ClaimDocument entity.
- Document upload request DTO.
- IFileStorageService abstraction.
- LocalFileStorageService implementation.
- Document metadata stored in SQL Server.
- Physical files stored under local application storage.

The upload workflow saves the file, records its metadata, and creates a claim activity event.

The download endpoint retrieves the associated file using its stored storage key.

**Debugging Observation:**

The initial upload implementation encountered a dependency injection issue where the file storage service was null.

**Developer Action:**

Reviewed constructor injection and the application's service registrations.

Registered the file storage implementation with dependency injection and ensured the service received the required dependencies.

**Outcome:**

Document upload was subsequently confirmed to be working.

The document download workflow was also implemented.

---

### Entry 8 – Reviewing Layer Responsibilities and Dependency Direction

**Activity:** Architectural review

**Problem / Objective:**

During a source-code review, the project structure required further refinement.

Some infrastructure-specific implementations were located in the Application project, creating an undesirable dependency direction.

**AI Assistance:**

Used ChatGPT to review project references and the responsibilities of the Application and Infrastructure layers.

The review identified that:

- Application should define repository and file storage abstractions.
- Infrastructure should implement those abstractions.
- The API should register the implementations through dependency injection.

The review also identified that the concrete EF Core repository implementation depended on ClaimsDbContext and therefore belonged in Infrastructure.

**Developer Decision:**

The proposed correction was to:

- Keep IClaimRepository in Application.
- Keep IFileStorageService in Application.
- Move ClaimRepository implementation to Infrastructure.
- Move LocalFileStorageService implementation to Infrastructure.
- Update project references and API imports accordingly.

**Validation Status:**

This is an identified architectural correction. Its completion and successful solution build must be verified before considering the change closed.

**Outcome:**

Identified and documented a dependency-direction issue and the required correction.

---

### Entry 9 – Documentation and Final Review

**Activity:** Preparing the application for assessment submission

**Problem / Objective:**

The application needed clear documentation explaining its architecture, setup instructions, technology choices, implemented functionality, and limitations.

**AI Assistance:**

Used ChatGPT to prepare the README structure and review the assessment expectations.

The documentation was organized around:

- Project overview.
- Technology stack.
- Solution structure.
- Domain model.
- Local setup instructions.
- API endpoints.
- Key design decisions.
- Known gaps and future improvements.

**Developer Decision:**

Prepared separate documentation for the project README and this AI Working Journal.

The journal is intended to record the actual development decisions and debugging process rather than presenting AI-generated code as independently validated work.

**Outcome:**

Established the documentation structure for the assessment submission.

---

## 3. How AI Suggestions Were Evaluated

AI suggestions were not accepted automatically.

During development, recommendations were evaluated against the following considerations:

1. **Requirement alignment:** Does the suggestion solve a requirement from the assessment?
2. **Architectural consistency:** Does it respect the responsibilities of the existing projects?
3. **Technical correctness:** Does it work with the selected .NET, EF Core, and Angular implementation?
4. **Maintainability:** Does it make the solution easier to understand and extend?
5. **Implementation cost:** Is the additional complexity justified within the assessment time constraint?
6. **Verification:** Can the change be checked through compilation, execution, API behaviour, or source inspection?

Where an issue occurred, the investigation focused on understanding the cause before modifying the implementation.

---

## 4. Decisions Retained by the Developer

The following decisions reflect the implementation direction selected for this assessment:

| Area | Decision |
|---|---|
| Backend | ASP.NET Core Web API |
| Frontend | Angular |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Architecture | Layered architecture |
| API contract | DTO-based request and response models |
| Claim lifecycle | Explicit status transition validation |
| Activity history | ClaimEvent records |
| Document storage | Local file storage with database metadata |
| Financial exposure | Calculated outstanding liability |
| Deployment | Local development setup |

These decisions were selected to deliver the core claims workflow without introducing unnecessary infrastructure.

---

## 5. Known Limitations Identified During Development

The following areas remain candidates for further improvement:

- Authentication and role-based authorization.
- Repairer communication workflow.
- More comprehensive document content validation and malware scanning.
- Cloud-based document storage.
- Optimistic concurrency handling for simultaneous updates.
- Pagination, filtering, and sorting for large claim volumes.
- Expanded unit and integration test coverage.
- Structured logging and application monitoring.
- More comprehensive resilience and recovery mechanisms.
- Production deployment configuration.

These are documented as future improvements rather than being represented as completed functionality.

---

## 6. Final Reflection

AI assistance was most useful during requirement decomposition, architectural discussions, debugging, and implementation review.

The debugging of the claim event persistence issue was particularly useful because it required understanding Entity Framework Core tracking behaviour rather than simply changing the code until the exception disappeared.

The document upload implementation also highlighted the importance of dependency injection, separation of storage concerns, and handling failures across file storage and database persistence.

The architectural review identified an opportunity to improve dependency direction by moving concrete infrastructure implementations out of the Application project.

The overall development approach was iterative: understand the requirement, implement a focused workflow, investigate issues, review the implementation, and document the remaining gaps.

The final responsibility for architectural decisions, code changes, and verification remained with the developer.

---

**End of AI Working Journal**
