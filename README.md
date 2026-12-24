# Library System

A layered .NET 10.0 library management system built with Clean Architecture, Domain-Driven Design (DDD) principles, and Entity Framework Core with SQL Server.

## Purpose
The Library System models core library domain operations—managing categories, authors, books, loans, and stock movements—while protecting business invariants inside the domain layer using `private set` properties, domain methods, and `DomainException` with `DomainErrorCodes`.

## Project Layers
- **`src/LibrarySystem.Domain`**: Pure domain entities (`Category`, `Author`, `Book`, `Loan`, `StockMovement`), domain exceptions (`DomainException`, `DomainErrorCodes`), and business rules with no external framework dependencies.
- **`src/LibrarySystem.Application`**: Application layer for use cases, service contracts, and orchestration.
- **`src/LibrarySystem.Infrastructure`**: Persistence layer using EF Core (`LibraryDbContext`), per-entity `IEntityTypeConfiguration<T>` classes (max lengths, unique ISBN index, foreign keys, and copy check constraints), and EF Core migrations.
- **`src/LibrarySystem.Web`**: ASP.NET Core web entry point (`Program.cs`, `appsettings.json`) registering `LibraryDbContext` and web endpoints/views.
- **`tests/LibrarySystem.Tests`**: Automated unit and integration tests for the solution.
- **`docs/`**: Architecture and database documentation, including the schema diagram (`docs/diagram-database.png`).

## How to Run

### Prerequisites
- .NET 10 SDK
- SQL Server (`localhost\SQLEXPRESS`) and SQL Server Management Studio (SSMS)
- Visual Studio 2026 (optional, for IDE development)

### Setup and Execution
1. **Configure the connection string**: Verify `ConnectionStrings:DefaultConnection` in `src/LibrarySystem.Web/appsettings.json` points to `localhost\SQLEXPRESS` (`LibrarySystemDb`).
2. **Restore and build**:
   ```powershell
   dotnet restore
   dotnet build
   ```
3. **Apply database migrations**:
   ```powershell
   dotnet ef database update --project src/LibrarySystem.Infrastructure --startup-project src/LibrarySystem.Web
   ```
   Creates the `LibrarySystemDb` database and applies pending EF Core migrations (such as `InitialCreate`) to create the tables, keys, indexes, and constraints.
4. **Run tests and start the web app**:
   ```powershell
   dotnet test
   dotnet run --project src/LibrarySystem.Web
   ```

### Seeded Admin Credentials (User Secrets)
Do **not** commit credentials to source control. Configure the initial admin account locally using .NET User Secrets:

```powershell
dotnet user-secrets init --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Email" "admin@librarysystem.local" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Password" "<YourStrongPassword>" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:FullName" "System Admin" --project src/LibrarySystem.Web
```