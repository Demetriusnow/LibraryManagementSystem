# Copilot Agent & Code Review Instructions

This repository implements the **Library Management System** ASP.NET Core 8 Web API using Clean Architecture, Entity Framework Core with PostgreSQL, Docker Compose, and strict Test-Driven Development (TDD).

## Solution Architecture

- `Library.Core/` — domain entities (`Author`, `Book`, `BookCopy`, `Loan`, `Reader`, `Reservation`, `NotificationRecord`), enums, DTOs, and repository/service interfaces. Keep this layer free of external persistence or framework dependencies.
- `Library.BLL/` — business services (`BookService`, `LoanService`, `AuthorService`, `ReservationService`) depending only on `Library.Core` abstractions.
- `Library.DAL/` — data access implementations (`LibraryDbContext`, `DbSeeder`, `Migrations/`, `Ef*` repositories for PostgreSQL, and `InMemory*` repositories for isolated repository unit tests).
- `Controllers/` — ASP.NET Core REST API controllers inheriting `ApiControllerBase` (`BooksController`, `LoansController`, `AuthorsController`, `ReservationsController`).
- `Library.Tests/` — unit and repository tests using **xUnit**, **Moq**, **FluentAssertions**, and **EF Core InMemory**.

## Engineering & TDD Rules

- Follow strict **TDD (Red -> Green -> Refactor)**: add or update failing tests in `Library.Tests` before implementing production logic.
- Always run `dotnet build LibraryManagementSystem.sln` and `dotnet test Library.Tests/Library.Tests.csproj` before committing; all tests must pass with zero build warnings/errors.
- Controllers must inherit `ApiControllerBase` and use `ExecuteActionAsync` for validation/domain errors (`ArgumentException` / `InvalidOperationException` mapped to `400 Bad Request`, missing resources to `404 Not Found`).

## PostgreSQL & EF Core Conventions

- Always store and compute timestamps in **UTC** using injected `TimeProvider` (`_timeProvider.GetUtcNow().UtcDateTime`).
- Use `.AsNoTracking()` on EF Core read queries (`GetAllAsync`, `GetByIdAsync`, lookups) to avoid change-tracker identity conflicts when updating entities.
- Avoid `string.Equals(..., StringComparison.OrdinalIgnoreCase)` inside EF Core LINQ queries; use `.ToLower() == normalized` so queries translate cleanly to both PostgreSQL SQL and EF InMemory.
- If entity schemas change, generate an EF Core migration in `Library.DAL/Migrations/` and ensure `DbSeeder.SeedAsync` remains idempotent without explicit primary key values.

## Git, Jira & Pull Request Workflow

- Never push feature work directly to `main`; create a feature branch named `feature/<JIRA-KEY>-<short-slug>` (e.g., `feature/EP-12-readers-api`).
- Use English Conventional Commits referencing the Jira key (e.g., `feat(EP-12): add readers CRUD endpoints`).
- Pull Requests targeting `main` must include the Jira issue key (`EP-XX`) and full Jira issue URL in the title/description so GitHub Actions (`jira-update.yml`) can comment on and transition the issue upon merge.

## AI Code Review Checklist

When reviewing Pull Requests in this repository, verify:
1. Clean Architecture dependency direction (`Core` <- `BLL`/`DAL` <- Web API) is respected.
2. Input validation, edge-case error handling, and HTTP status codes (`200`/`201`/`204`/`400`/`404`) match REST conventions.
3. Every new Acceptance Criterion from the linked Jira story is covered by automated tests in `Library.Tests`.
4. No secrets, API tokens, or hardcoded credentials are committed.
