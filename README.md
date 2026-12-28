# NextStep

**A scholarship and internship management application.**

NextStep helps students organize academic and career opportunities, evaluate
recorded eligibility requirements, manage application deadlines, and track
application document preparation.

## Overview

NextStep is a .NET 10 Blazor Interactive Server application designed for
students who want one local workspace for scholarships and internships.

The application supports:

- Saving and managing opportunities
- Maintaining one local student profile
- Comparing profile information with recorded opportunity requirements
- Tracking application deadlines
- Managing a document checklist for each opportunity
- Reviewing application and eligibility statistics

Eligibility results are based only on the requirements entered in the
application. They do not guarantee final eligibility for any organization.

## Features

### Dashboard and application statistics

- Personalized welcome using the saved student profile name
- Total opportunity, scholarship, and internship counts
- Submitted, interview, and accepted application counts
- Application status breakdown with progress bars
- Eligibility overview
- Upcoming deadlines
- Recently added opportunities
- Quick links to Opportunities and Student Profile

### Opportunity management

- Create, edit, and delete scholarships or internships
- Manage application status, deadline, location, URL, description, and notes
- Enter eligibility requirements such as GPA, majors, graduation date,
  residency, work authorization, and actuarial exams
- Search title, organization, location, and description
- Filter by opportunity type, application status, and eligibility result
- Sort by date added, deadline, or title
- View individual eligibility explanations
- Open the document checklist for each opportunity

### Student profile management

- Save one local student profile
- Manage personal, academic, residency, work authorization, and actuarial
  exam information
- Use the profile in personalized eligibility evaluations

### Personalized eligibility evaluation

The application evaluates six independent requirements:

- GPA
- Major
- Graduation date
- Residency
- Work authorization
- Actuarial exams

Each rule returns a human-readable result with one of four statuses:

- Passed
- Failed
- Needs Review
- Not Applicable

The overall result follows the priorities implemented by
`EligibilityService`: Failed takes priority over Needs Review, and a result
can be Passed only when at least one rule passes and every remaining rule
passes or is Not Applicable.

### Deadline Center

- Classify active applications as Overdue, Due Today, Due Soon, Upcoming,
  Later, or Unspecified
- Display deadline dates and days remaining
- Show overdue and due-today reminders on the dashboard
- Exclude submitted and closed application statuses

### Document checklist management

- Add multiple document checklist entries to each opportunity
- Track custom titles, document types, statuses, required/optional designation,
  due dates, and notes
- Support multiple recommendation letters independently
- Calculate required-document readiness
- Count Ready and Submitted documents as completed
- Exclude optional documents from the required-document percentage

### Persistent storage

- SQLite database storage through Entity Framework Core
- EF Core migrations for opportunities, profiles, eligibility fields, and
  documents
- Cascading deletion from an opportunity to its documents

## Technology Stack

- C#
- .NET 10
- Blazor Interactive Server
- SQLite
- Entity Framework Core
- Bootstrap
- xUnit
- Git and GitHub

## Software Architecture

The application uses a layered architecture with dependency injection.

```text
Blazor Pages
    -> Services
        -> Repositories
            -> NextStepDbContext
                -> SQLite

EligibilityService
    -> IEnumerable<IEligibilityRule>
        -> Six independent eligibility rule classes
```

### Responsibilities

- **Models**: Store application data and result objects, including
  `Opportunity`, `StudentProfile`, `OpportunityDocument`, dashboard summaries,
  deadline summaries, and eligibility results.
- **Enums**: Define opportunity type, application status, eligibility status,
  residency, work authorization, deadline urgency, document type, and document
  status values.
- **Interfaces**: Define repository contracts and the common
  `IEligibilityRule` contract.
- **Repositories**: Perform database operations through
  `IDbContextFactory<NextStepDbContext>`.
- **Services**: Coordinate repositories and implement application workflows,
  validation, eligibility evaluation, dashboard calculations, deadline
  classification, and document readiness.
- **Eligibility rules**: Evaluate one requirement independently.
- **Blazor components**: Retrieve data, manage UI state, call services, and
  display results.
- **Database context**: Defines EF Core sets and the opportunity-to-document
  relationship.
- **Test project**: Contains xUnit unit tests and isolated SQLite repository
  integration tests.

## SOLID Principles

### Single Responsibility Principle

Each class has a focused responsibility:

- `GpaEligibilityRule` evaluates only GPA.
- `OpportunityDocumentService` validates and manages document checklist data.
- `DeadlineService` classifies deadlines.
- `DashboardService` calculates dashboard statistics.
- `OpportunityRepository` performs opportunity database operations.

### Open/Closed Principle

The eligibility engine depends on `IEligibilityRule`:

```csharp
public interface IEligibilityRule
{
    EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity);
}
```

`EligibilityService` processes any registered `IEligibilityRule`. A new
requirement can implement the interface and be registered without changing
the existing evaluation algorithm.

### Interface Segregation Principle

The application uses focused repository interfaces:

- `IOpportunityRepository`
- `IStudentProfileRepository`
- `IOpportunityDocumentRepository`

Consumers depend only on the operations needed for their entity.

### Dependency Inversion Principle

High-level services depend on abstractions:

```csharp
public EligibilityService(
    IEnumerable<IEligibilityRule> rules)
```

`Program.cs` registers the concrete implementations. The service does not
instantiate individual eligibility rule classes.

The repository services similarly depend on repository interfaces rather than
directly on concrete repository implementations.

## Design Patterns

### Repository Pattern

Repository interfaces separate database operations from application services.
The real implementations use `IDbContextFactory<NextStepDbContext>` and
asynchronous EF Core operations.

Examples:

- `IOpportunityRepository` / `OpportunityRepository`
- `IStudentProfileRepository` / `StudentProfileRepository`
- `IOpportunityDocumentRepository` / `OpportunityDocumentRepository`

### Strategy Pattern

Each eligibility requirement is a strategy implementing `IEligibilityRule`:

- `GpaEligibilityRule`
- `MajorEligibilityRule`
- `GraduationEligibilityRule`
- `ResidencyEligibilityRule`
- `WorkAuthorizationEligibilityRule`
- `ActuarialExamEligibilityRule`

`EligibilityService` invokes the registered strategies uniformly.

### Dependency Injection

`Program.cs` registers repositories, services, and all six eligibility rules.
The DI container supplies the registered rules to `EligibilityService` through
`IEnumerable<IEligibilityRule>`.

## Project Structure

```text
NextStep/
|-- NextStep.slnx
|-- dotnet-tools.json
|-- README.md
|-- NextStep.Web/
|   |-- Components/
|   |   |-- Layout/
|   |   `-- Pages/
|   |-- Data/
|   |-- Enums/
|   |-- EligibilityRules/
|   |-- Interfaces/
|   |-- Migrations/
|   |-- Models/
|   |-- Repositories/
|   |-- Services/
|   |-- wwwroot/
|   |-- appsettings.json
|   `-- NextStep.Web.csproj
`-- NextStep.Tests/
    |-- EligibilityRules/
    |-- IntegrationTests/
    |-- Services/
    `-- NextStep.Tests.csproj
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- A terminal

### 1. Clone the repository

```bash
git clone <your-GitHub-repository-url>
cd NextStep
```

Replace `<your-GitHub-repository-url>` with the repository URL.

### 2. Restore dependencies

From the repository root:

```bash
dotnet restore
```

### 3. Restore the local EF Core tool

The repository includes `dotnet-tools.json` with `dotnet-ef` 10.0.16.

```bash
dotnet tool restore
```

### 4. Create the local SQLite database

The application uses `Data Source=nextstep.db` from
`NextStep.Web/appsettings.json`. The database file is not assumed to be part of
the repository.

Apply all migrations from the repository root:

```bash
dotnet tool run dotnet-ef database update \
  --project NextStep.Web/NextStep.Web.csproj \
  --startup-project NextStep.Web/NextStep.Web.csproj \
  --context NextStepDbContext
```

On Windows PowerShell, the same command can be written on one line:

```powershell
dotnet tool run dotnet-ef database update --project NextStep.Web/NextStep.Web.csproj --startup-project NextStep.Web/NextStep.Web.csproj --context NextStepDbContext
```

### 5. Run the application

```bash
dotnet run --project NextStep.Web/NextStep.Web.csproj
```

Open the local URL printed by ASP.NET Core, commonly:

```text
http://localhost:<port>
```

The application creates and uses `nextstep.db` through the configured SQLite
connection.

## Testing

The test project uses xUnit and references `NextStep.Web`.

### Unit tests

Unit tests exercise eligibility rules, overall eligibility status priorities,
deadline classification, and document service behavior without a real
development database.

### SQLite integration tests

Integration tests use the real EF Core context and real repository
implementations with a separate in-memory SQLite connection. Each test creates
an independent database and does not connect to the development `nextstep.db`.

### Commands

```bash
dotnet build
dotnet test
dotnet list package --vulnerable --include-transitive
```

### Verified results

The most recent verified test run reported:

- 81 total automated tests
- 65 unit tests
- 16 SQLite integration tests
- 81 passed
- 0 failed
- 0 skipped
- 0 build warnings
- 0 build errors

The vulnerability command reported no vulnerable packages in
`NextStep.Tests` or `NextStep.Web` at the time of the scan.

The vulnerability result reflects the most recent scan. It does not guarantee
complete or permanent application security.

## Known Limitations

- The application supports one local student profile.
- Opportunities and eligibility criteria are entered manually.
- Eligibility results depend on recorded requirements and do not guarantee
  actual eligibility.
- Deadline reminders are in-app only; email, SMS, and operating-system
  notifications are not implemented.
- Document tracking stores checklist status and notes, not uploaded document
  files.
- Authentication and multi-user accounts are not implemented.
- The application is designed for local development and one local SQLite
  database.

## Author

**Mussie Shume**

CIS 3285 - Software Design  
The College of St. Scholastica
