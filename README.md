# EduWallet API

EduWallet is a financial wellness app for South African students. This repo is the backend: an ASP.NET Core Web API that tracks income, expenses and budgets, works out a student's spending archetype, and serves tips and alerts based on their habits.

The API is deployed on Azure App Service with an Azure SQL database. The React frontend lives in a separate project and is not deployed yet.

## Features

- Registration, login and password reset with ASP.NET Core Identity and JWT bearer tokens
- Onboarding quiz that places students into one of four spending archetypes (Analyst, Socialite, Impulse Buyer, Avoider)
- Income sources, expenses, budgets and budget allocations, with categories and sub-categories
- Transactions, plus bank statement upload with PDF parsing (PdfPig) and automatic categorisation
- Dashboard summary, spending insights and financial alerts
- Financial tips matched to the student's archetype and spending
- Notifications, with password-reset email sent through Resend
- Admin endpoints for categories and tips, and a feedback endpoint
- Activity tracking, global exception handling and rate limiting (120 requests per minute per IP, 5 per minute on the auth policy)

## Tech stack

- C# and ASP.NET Core Web API on .NET 10
- Entity Framework Core 10 (Code First) with SQL Server
- ASP.NET Core Identity with JWT authentication
- Swagger (Swashbuckle) for API docs
- Azure App Service (Linux) and Azure SQL Database

## Project structure

```
EduWalletApp/
  Controllers/   API endpoints
  DTOs/          Request and response models
  Data/          ApplicationDbContext
  Middleware/    Exception handling and activity tracking
  Migrations/    EF Core migrations
  Models/        Entities
  Services/      Business logic (finance calculator, archetypes, tips, alerts, email)
  Program.cs     Startup, DI, auth, CORS and rate limiting
```

## Running locally

You need the .NET 10 SDK and a SQL Server instance (SQL Server Express or LocalDB is fine).

1. Clone the repo and move into the project folder:

   ```
   git clone https://github.com/karsh-pheinix/EduWallet-API.git
   cd EduWallet-API/EduWalletApp
   ```

2. Set your secrets with user secrets. Don't put real values in `appsettings.json`.

   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your SQL Server connection string>"
   dotnet user-secrets set "Jwt:Key" "<a random string of at least 32 characters>"
   ```

3. Run the API. Pending migrations are applied automatically on startup.

   ```
   dotnet run
   ```

4. Open `http://localhost:5199/swagger` to try the endpoints. The launch profile also serves HTTPS on port 7077.

## Configuration

| Setting | Required | Notes |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | Yes | SQL Server connection string |
| `Jwt:Key` | Yes | At least 32 characters, the app won't start without it |
| `Jwt:Issuer`, `Jwt:Audience` | Yes | Already set in `appsettings.json` |
| `Resend:ApiKey` | No | Needed for password-reset emails to send |
| `Resend:FromEmail` | No | Sender address (defaults to Resend's test sender) |
| `Frontend:ResetPasswordUrl` | No | Link used in password-reset emails |
| `Admin:Email`, `Admin:Password` | No | If both are set, an admin user is created on startup |
| `EnableSwagger` | No | Set to `true` to serve Swagger outside Development |

On Azure App Service (Linux), replace the colon in a setting name with a double underscore, for example `ConnectionStrings__DefaultConnection`.

## Deployment

The API runs on Azure App Service (Linux, .NET 10) and connects to Azure SQL Database. Settings are stored as App Service environment variables, and the app is published from Visual Studio with a zip deploy.

## Known limitations

- The React frontend is in a separate project and is not deployed yet, so the CORS origins and the password-reset link still point at local addresses.
- Password-reset emails won't send until a Resend API key is configured.
- There are no automated tests yet.
- Swagger is open on the deployed API while `EnableSwagger` is true.

## Next steps

- Deploy the frontend and update the CORS origins
- Add unit and integration tests
- Add a CI pipeline with GitHub Actions
