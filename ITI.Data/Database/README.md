# Database First notes

The entities in `Models` map the existing ITI tables (`Student`, `Department`, `Course`, `Instructor`, `Topic`, `Stud_Course`, `Ins_Course`).

The migration in `Migrations` intentionally creates **Identity tables only**. It never creates, drops, or alters the existing ITI tables.

Configure secrets before running the API:

```powershell
dotnet user-secrets init --project ITI.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=ITI;Trusted_Connection=True;TrustServerCertificate=True" --project ITI.Api
dotnet user-secrets set "JWT:Key" "a-long-random-secret-key-at-least-32-characters" --project ITI.Api
dotnet ef database update --project ITI.Data --startup-project ITI.Api
```
