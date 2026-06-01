# Nexa Hospital Management System

Enterprise-grade ASP.NET Core Web API for hospital operations using Clean Architecture, SQL Server, Entity Framework Core, JWT authentication, role-based authorization, Swagger/OpenAPI, FluentValidation, AutoMapper, Serilog, repository pattern, service layer, soft delete, audit columns, pagination, sorting, and seed data.

## Solution Structure

```text
HospitalManagementSystem.slnx
src/
  HMS.Api/              Web API, controllers, Swagger, middleware, CORS, JWT pipeline
  HMS.Application/      DTOs, contracts, validators, mapping profile, API response models
  HMS.Domain/           Entities, enums, auditable base model
  HMS.Infrastructure/   EF Core DbContext, repositories, services, auth, seed data, migrations
```

## Prerequisites

1. Visual Studio 2022 with ASP.NET and web development workload.
2. SQL Server Express installed.
3. SQL Server Management Studio.
4. .NET SDK 10 installed. This project targets `net10.0` because the installed SDK in this workspace is .NET 10.

## SQL Server Setup

1. Open SSMS.
2. Connect to:

```text
Server name: Sharun369\SQLEXPRESS
Authentication: Windows Authentication
```

3. The application will create this database through EF Core migrations:

```text
NexaHospitalManagementDb
```

The connection string is configured in:

```text
src/HMS.Api/appsettings.json
```

```json
"DefaultConnection": "Server=Sharun369\\SQLEXPRESS;Database=NexaHospitalManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
```

## Migration Commands

Run these from the solution root:

```powershell
dotnet restore HospitalManagementSystem.slnx --configfile NuGet.config
dotnet tool restore
dotnet tool run dotnet-ef database update --project src\HMS.Infrastructure --startup-project src\HMS.Api
```

The initial migration is already generated under:

```text
src/HMS.Infrastructure/Persistence/Migrations
```

To add future migrations:

```powershell
dotnet tool run dotnet-ef migrations add MigrationName --project src\HMS.Infrastructure --startup-project src\HMS.Api --output-dir Persistence\Migrations
```

## Seed Data

Seed data is implemented in `DataSeeder`.

To seed automatically on startup, set this to `true` in `src/HMS.Api/appsettings.Development.json` after the database is reachable:

```json
"Database": {
  "ApplyMigrationsOnStartup": true
}
```

Default test users:

| Role | Username | Password |
| --- | --- | --- |
| Admin | `admin` | `Admin@12345` |
| Doctor | `doctor` | `Doctor@12345` |
| Receptionist | `reception` | `Reception@12345` |
| Patient | `patient` | `Patient@12345` |

After first startup, set `ApplyMigrationsOnStartup` back to `false` if you prefer running migrations manually.

## Run the API

From terminal:

```powershell
dotnet run --project src\HMS.Api
```

Or in Visual Studio 2022:

1. Open `HospitalManagementSystem.slnx`.
2. Right-click `HMS.Api`.
3. Select **Set as Startup Project**.
4. Press **F5**.

Swagger opens at:

```text
https://localhost:<port>/swagger
```

## Optional Application Insights

Application Insights is configured as optional for local development. If `ApplicationInsights:ConnectionString` is blank, telemetry is skipped and the API starts normally.

For local development, store the real connection string with user secrets:

```powershell
dotnet user-secrets init --project src\HMS.Api
dotnet user-secrets set "ApplicationInsights:ConnectionString" "<your-connection-string>" --project src\HMS.Api
```

Or set it in `src/HMS.Api/appsettings.json` only for a private local copy.

## Swagger Testing Flow

1. Open Swagger.
2. Call `POST /api/auth/login`.
3. Use the seeded admin credentials:

```json
{
  "userNameOrEmail": "admin",
  "password": "Admin@12345"
}
```

4. Copy `data.accessToken` from the response.
5. Click **Authorize** in Swagger.
6. Paste:

```text
Bearer <your-token>
```

7. Test secured endpoints such as:

```text
GET /api/patients
POST /api/patients
GET /api/doctors
POST /api/appointments
GET /api/dashboard/summary
```

## Main API Modules

- `api/auth`: JWT login and admin user registration.
- `api/patients`: registration, profile, medical history, emergency contact, insurance.
- `api/doctors`: doctor profile, specialization, fees.
- `api/doctors/availability`: doctor working schedule.
- `api/appointments`: booking, cancellation, rescheduling, status tracking, availability validation.
- `api/opd-visits`: outpatient clinical visits.
- `api/ipd-admissions`: inpatient admission, room/bed allocation, discharge summary.
- `api/rooms` and `api/beds`: room and bed management.
- `api/billing`: invoices, bill items, payments, payment status.
- `api/pharmacy`: medicine inventory, stock management, expiry tracking, medicine issue.
- `api/laboratory`: lab tests, bookings, reports.
- `api/prescriptions` and `api/prescription-items`: prescriptions, medicines, dosage, follow-up.
- `api/staff`: staff profile, department, shift, salary.
- `api/dashboard/summary`: patients, daily appointments, revenue, beds, doctor/department reports.

## Architecture Notes

- `HMS.Domain` has no dependency on other layers.
- `HMS.Application` defines DTOs, validation, mapping, and service/repository contracts.
- `HMS.Infrastructure` implements EF Core, repositories, service logic, JWT, password hashing, seed data.
- `HMS.Api` exposes REST endpoints and handles authentication, Swagger, CORS, errors, and validation.
- All entities inherit audit fields: `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`, `IsDeleted`.
- Soft delete is handled by EF Core query filters and `SaveChangesAsync`.
- SQL injection protection is provided by EF Core parameterized queries.
- Sensitive errors are hidden by global exception middleware.

## Build Verification

```powershell
dotnet build HospitalManagementSystem.slnx --no-restore
```

Expected result:

```text
Build succeeded.
0 Warning(s)
0 Error(s)
```
