# ChatCalcMvc (.NET 8 MVC)

A minimal, clean, testable .NET 8 MVC app that authenticates users with PBKDF2-hashed passwords,
tracks sessions using a JWT stored in a secure HttpOnly cookie, and provides a **chat-like calculator** UI.
Each calculation is stored as a **personal activity history**. Users can also **change their password**.

- **No Entity Framework** – uses Dapper + SQLite.
- **Dependency Injection** for repositories and services.
- **Unit Tests** (xUnit) for arithmetic, number-to-words, password hashing, and token handling.
- **Modern UX**: simple chat layout with fixed composer and message bubbles.

## Quick Start

1. Install .NET 8 SDK.
2. Restore & run the web app:

```bash
cd ChatCalcMvc
dotnet run
```

Open https://localhost:5001 (or shown URL).

**Demo login**: `demo / Pass@123` (seeded automatically).

## Project Structure

```
ChatCalcMvc/
  Controllers/ (Account, Chat, Api/Calc, Api/History)
  Data/ (SqliteConnectionFactory, DbInitializer)
  Middleware/ (JwtCookieAuthMiddleware)  // reads JWT from cookie and sets HttpContext.User
  Models/ (User, Activity, DTOs)
  Repositories/ (Dapper-based repositories; PasswordHasher PBKDF2)
  Services/ (Auth, Token (JWT), Arithmetic, NumberToWords, Activity)
  Views/ (Razor pages: Login, ChangePassword, Chat/Index, _Layout)
  wwwroot/ (css/js with chat UI)
ChatCalcMvc.Tests/ (xUnit tests)
```

## Notes

- **Token-based session**: JWT stored in `app_auth` (**HttpOnly**, **Secure**, **SameSite=Strict**). Middleware validates it on each request and sets `HttpContext.User` with `Name` claim used in header.
- **Security**: PBKDF2 (HMACSHA256, 100k iterations) with per-user random salt; never stores plain text passwords.
- **Calculator**: simple shunting-yard parser for `+ - * /` and parentheses; returns numeric result and words (e.g., `6` → `Six`).
- **History**: stored per user in `activities` table; loaded at page open and appended live.

## Common Commands

```bash
# Run tests
dotnet test

# Create a solution and add projects (optional)
dotnet new sln -n ChatCalcMvc
dotnet sln add ChatCalcMvc/ChatCalcMvc.csproj ChatCalcMvc.Tests/ChatCalcMvc.Tests.csproj
```

## Upgrade to .NET 9
Change `<TargetFramework>net8.0</TargetFramework>` to `net9.0` in both csproj files and re-run `dotnet restore`.
