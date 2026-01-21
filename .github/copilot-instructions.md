# Copilot Instructions for StudentsManagement Project

## Project Overview
This is an ASP.NET Core MVC application (`net10.0`) for managing student data. It uses Entity Framework Core with SQLite/SQLServer, ASP.NET Core Identity for authentication, and integrates with Google Gemini AI.

## Architecture
- **Pattern**: Standard MVC (Models, Views, Controllers).
- **Data Access**: Controllers inject `ApplicationDbContext` directly. No repository pattern is currently used.
- **Authentication**: uses `Microsoft.AspNetCore.Identity`. Custom login path at `/Account/Login`.
- **AI Integration**: implemented in `Services/GeminiService.cs` implementing `IAIService`.
- **Audit**: `AuditService` tracks system changes.

## Key Directories & Files
- `StudentsManagement/Program.cs`: Application entry point, DI configuration, and pipeline setup.
- `StudentsManagement/Data/ApplicationDbContext.cs`: Database context, entity configuration (Fluent API), and data seeding.
- `StudentsManagement/Controllers/`: Contains all MVC controllers. Note `[Authorize]` attributes.
- `StudentsManagement/Views/`: Razor views. Shared layouts in `Views/Shared`.
- `StudentsManagement/Services/`: Business logic services (AI, Audit).

## Coding Conventions & Patterns
- **Language**: C# for backend, Razor (cshtml) for frontend.
- **Comments**: Code comments provided in the codebase are in Vietnamese. Continue this pattern for business logic options.
- **Async/Await**: Use asynchronous patterns for all I/O operations (Database, API calls).
- **Dependency Injection**: Registered in `Program.cs`. Inject via constructor.
- **UI/UX**: `ViewData` and `ViewBag` are heavily used for search filters and dropdowns in Views.
- **Excel Handling**: Uses `ClosedXML` for import/export features.

## Workflows
- **Database Changes**:
  - Modify Entity in `Models/`.
  - Run `dotnet ef migrations add <MigrationName>`.
  - Run `dotnet ef database update`.
  - **Note**: Seed data is located in `ApplicationDbContext.OnModelCreating`.

- **Adding New Features**:
  1. Define Model in `Models/`.
  2. Add DbSet to `ApplicationDbContext.cs`.
  3. Create Controller with scaffolded Views or custom logic.
  4. Register any new Services in `Program.cs`.

## Configuration
- Connection strings and API keys (e.g., `Gemini:ApiKey`) are stored in `appsettings.json`.
- Development settings in `appsettings.Development.json`.

## Common Tasks Examples
- **Filtering in Controller**:
  See `StudentsController.Index`:
  ```csharp
  if (!string.IsNullOrEmpty(searchString)) {
      students = students.Where(s => s.FullName.Contains(searchString));
  }
  ```
- **AI Service Call**:
  ```csharp
  var response = await _aiService.GenerateResponseAsync(prompt);
  ```
