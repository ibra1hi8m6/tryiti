# ITI Management System

Full-stack ITI management system built with ASP.NET Core Web API 10, EF Core Database First, ASP.NET Core Identity, JWT, role-based authorization, Angular 20 and Bootstrap.

## Solution structure

```text
ITI.Api       Controllers, JWT, Identity setup, Swagger, CORS and DI
ITI.Business  DTOs, validation attributes, interfaces and business services
ITI.Data      Database First entities, DbContext, ApplicationUser, repository and Identity-only migration
iti-angular   Standalone Angular application organized by core/models/features/shared
```

References are: `ITI.Api → ITI.Business + ITI.Data`, and `ITI.Business → ITI.Data`.

## Database policy

`Student`, `Department`, `Course`, `Instructor`, `Topic`, `Stud_Course` and `Ins_Course` are existing Database First tables. The project does not create or migrate them.

[`202606220001_IdentityOnly.cs`](ITI.Data/Migrations/202606220001_IdentityOnly.cs) creates only the seven ASP.NET Identity tables and links `ApplicationUser.StudentId` / `InstructorId` to the existing records.

## Configure and run the API

No connection string or JWT secret is committed. Configure both locally:

```powershell
dotnet user-secrets init --project ITI.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=ITI;Trusted_Connection=True;TrustServerCertificate=True" --project ITI.Api
dotnet user-secrets set "JWT:Key" "replace-with-a-long-random-secret-at-least-32-characters" --project ITI.Api
dotnet restore ITI.slnx
dotnet ef database update --project ITI.Data --startup-project ITI.Api
dotnet run --project ITI.Api
```

The API seeds the roles `Admin`, `Instructor` and `Student` after the Identity tables exist. Swagger is available at `/swagger` in Development.

## Configure and run Angular

Open [`environment.ts`](iti-angular/src/environments/environment.ts), replace `PORT` with the HTTPS port printed by the API, then run:

```powershell
cd iti-angular
npm install
npm start
```

Open `http://localhost:4200`.

## Authorization

- Admin: full CRUD, grades, instructor-course assignments and department courses.
- Instructor: only their own courses and student grades belonging to courses they teach.
- Student: only their own grades and courses.

The JWT includes role, user id, and the optional linked student/instructor id. Angular uses these claims through the auth response to build the role-aware navbar and route guards; the API independently enforces the same permissions.

## Main endpoints

- `/api/auth/register`, `/api/auth/login`
- `/api/students`, `/api/departments`, `/api/courses`, `/api/instructors`, `/api/topics`
- `/api/students/{studentId}/grades`
- `/api/instructors/{instructorId}/courses`
- `/api/departments/{departmentId}/courses`

## Verification

```powershell
dotnet build ITI.slnx
cd iti-angular
npm run build
```
