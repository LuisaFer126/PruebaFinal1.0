# PruebaFinal
 # TalentoPlus

TalentoPlus is a layered ASP.NET Core solution for managing employees and departments in a company.  
It provides:

- A web UI for administrators
- REST-style API endpoints for authentication and user info
- Bulk employee import from Excel
- CV PDF generation and email notifications

The goal of the project is to centralize employee data and automate common HR workflows such as onboarding, CV generation and reporting.

---

## Solution structure

The solution is split into four main projects following a clean / layered architecture:

### `TalentoPlus.Domain`

Core business model and abstractions:

- **Entities**
  - `Employee`
  - `Department`
- **Repository interfaces**
  - `IEmployeeRepository`
  - `IDepartmentRepository`

The Domain project contains *only* business rules and contracts.  
It does not depend on any infrastructure technology (database, email, etc).

---

### `TalentoPlus.Application`

Application layer with use cases and DTOs:

- **DTOs**
  - `EmployeeDto`
  - `RegisterEmployeeRequest`
  - Other request / response models used by the web and API layers
- **Service interfaces**
  - `IEmployeeAppService` – high-level operations for employee management
  - `IAuthAppService` – login / authentication use cases
  - `IUserAccountService` – user account management contract
  - `IExcelEmployeeImporter` – abstraction to parse Excel files into employee data
  - `ICvPdfGenerator` – abstraction to generate PDF CVs
  - `IEmailSender` – abstraction to send emails (notifications, confirmations, etc.)
- **Service implementations**
  - `EmployeeAppService`
  - `AuthAppService`
  - Other application services orchestrating Domain + Infrastructure

This layer coordinates business rules, validation and data access through the Domain and Infrastructure layers.

---

### `TalentoPlus.Infrastructure`

Infrastructure implementations for external concerns:

- **Persistence**
  - `ApplicationDbContext` – Entity Framework Core DbContext
  - `EmployeeRepository` – `IEmployeeRepository` implementation
  - `DepartmentRepository` – `IDepartmentRepository` implementation
- **Identity / Users**
  - `UserAccountService` – concrete implementation of `IUserAccountService`
- **Email**
  - `SmtpEmailSender` – implementation of `IEmailSender` using SMTP
- **Excel import**
  - `ExcelEmployeeImporter` – implementation of `IExcelEmployeeImporter`
- **PDF generation**
  - `CvPdfGenerator` – implementation of `ICvPdfGenerator`

This project depends on EF Core, SMTP, Excel and PDF libraries.  
It should not be referenced by the Domain project, only by Application and Web.

---

### `TalentoPlus.Web`

ASP.NET Core web application:

- **API controllers**
  - `Api/AuthController` – login / authentication endpoints
  - `Api/MeController` – endpoint to retrieve information about the currently authenticated user
- **MVC controllers**
  - `EmployeesController` – employee management (list, details, create, edit, delete, import)
  - `HomeController` – main landing pages and API test view
  - `HealthController` – simple health check endpoint
- **Views**
  - Razor views under `Views/Employees`, `Views/Home`, `Views/Shared`
- **Static content**
  - CSS in `wwwroot/css/site.css`
- **Configuration**
  - `appsettings.json` – connection strings, SMTP configuration and other settings
  - `Program.cs` – application startup, DI registrations and middleware

This project wires together all layers and exposes the HTTP interface (HTML + JSON).

---

## Technology stack

- **.NET**: ASP.NET Core (Web + API)
- **Language**: C#
- **Architecture**: layered architecture (Domain / Application / Infrastructure / Web)
- **Data access**: Entity Framework Core
- **Database**: SQL Server (or another provider configured in `ApplicationDbContext`)
- **Authentication**: ASP.NET Core Identity / custom user account service
- **Excel processing**: implementation of `IExcelEmployeeImporter`
- **PDF generation**: implementation of `ICvPdfGenerator`
- **Email**: SMTP via `SmtpEmailSender`

---

## Features

### Authentication & user info

- Login endpoint via `AuthController` (API).
- User information endpoint via `MeController`, typically returning the profile of the currently authenticated user.
- User account operations implemented through `IUserAccountService`.

Typical endpoints (routes may vary depending on attributes):

- `POST /api/auth/login` – authenticate a user.
- `GET /api/me` – return information about the authenticated user.

---

### Employee management

- Create, edit, list and delete employees.
- Employees can be associated with a `Department`.
- Uses `EmployeeAppService` and `IEmployeeRepository` internally.

Typical web routes:

- `GET /Employees` – list employees.
- `GET /Employees/Create` – show the form to create a new employee.
- `POST /Employees/Create` – submit a new employee.
- `GET /Employees/Edit/{id}` – edit an existing employee.
- `POST /Employees/Edit/{id}` – update an existing employee.
- `POST /Employees/Delete/{id}` – delete an employee.

---

### Department management

- Departments are represented by the `Department` entity.
- `IDepartmentRepository` and `DepartmentRepository` handle persistence.
- Used by the employee forms to assign employees to departments.

---

### Excel employee import

Bulk import of employees from an Excel file:

1. The web UI exposes an import view (`Views/Employees/Import.cshtml`) where the user uploads an Excel file.
2. `EmployeesController` receives the file and passes it to `IExcelEmployeeImporter`.
3. `ExcelEmployeeImporter` parses the Excel sheet into a collection of employee models.
4. `EmployeeAppService` validates and persists the imported employees via `IEmployeeRepository`.

This feature is useful to migrate data from HR spreadsheets into the system.

---

### CV PDF generation

- `ICvPdfGenerator` defines how to generate a CV PDF for a given employee.
- `CvPdfGenerator` produces a ready-to-download PDF (implementation details depend on the chosen PDF library).
- Typically used from an employee details page or export action.

---

### Email notifications

- `IEmailSender` abstraction allows the Application layer to request emails without depending on SMTP directly.
- `SmtpEmailSender` sends emails using configuration from `appsettings.json` (host, port, credentials, SSL, etc.).
- Can be used for:
  - Confirmation emails after successful registration/import.
  - Notifications to HR or managers.

Example configuration section in `appsettings.json` (names may differ):

```json
"Smtp": {
  "Host": "smtp.example.com",
  "Port": 587,
  "EnableSsl": true,
  "UserName": "user@example.com",
  "Password": "your-password",
  "From": "no-reply@example.com"
}
---
### Health Check

The application includes a simple health endpoint used for monitoring and local diagnostics.

**Endpoint:**


Returns: **`200 OK`** if the application is running.

---

## Getting Started

### Prerequisites

- .NET SDK (e.g., .NET 8.0 or newer)
- SQL Server or the configured database engine
- Valid SMTP credentials (required for email features)

---

## Configuration

Update the following in `appsettings.json` or `appsettings.Development.json`:

- **ConnectionStrings:DefaultConnection**  
  Set your database connection string.

- **Smtp**  
  Provide SMTP host, port, username, password and sender address.

Ensure `ApplicationDbContext` is properly configured in `Program.cs` to use the connection string.

---

## Database Migrations

If Entity Framework Core migrations are enabled, create or update the database with:

```bash
dotnet ef database update \
  --project TalentoPlus.Infrastructure \
  --startup-project TalentoPlus.Web


RUNNING THE APPLICATION
From the solution root:

dotnet build
dotnet run --project TalentoPlus.Web



Default URLs (depending on configuration):

https://localhost:5001
http://localhost:5000

If Swagger is enabled, API documentation will be available at:
https://localhost:5001/swagger

------------------------------------------------------------------------------------------
Testing & Development Tips

--Run in Development mode to enable detailed error pages and verbose logging.

--Use /health to quickly verify the application is running.

--Use the Employees section to test:

    - Database connectivity
    - Excel import workflow
    - PDF generation and email sending (if enabled)



