# Development Setup

## Prerequisites
- .NET SDK 8.x
- Node.js 20+
- SQL Server (local `SQLEXPRESS` assumed)

## 1) Configure API secrets (do not commit)
From repository root:

```bash
dotnet user-secrets init --project DenTracking.Api
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_A_STRONG_32_PLUS_CHAR_SECRET" --project DenTracking.Api
dotnet user-secrets set "Security:EncryptionKey" "REPLACE_WITH_A_STRONG_ENCRYPTION_KEY" --project DenTracking.Api
```

If needed, also set SMTP credentials with user-secrets:

```bash
dotnet user-secrets set "Smtp:Username" "your_email@example.com" --project DenTracking.Api
dotnet user-secrets set "Smtp:Password" "your_app_password" --project DenTracking.Api
```

## 2) Run backend API

```bash
dotnet run --project DenTracking.Api
```

Default dev URLs:
- `https://localhost:7091`
- `http://localhost:5091`

Swagger page (development):
- `https://localhost:7091/swagger`

CORS is configured for:
- `http://localhost:5173`

## 3) Run frontend UI

```bash
cd den-tracking-ui
cp .env.example .env
npm install
npm run dev
```

Frontend URL:
- `http://localhost:5173`

## 4) Full local flow
1. Register a user in UI (`/register`).
2. Login (`/login`).
3. Go to Dental Health page.
4. Add a Goal.
5. Add a Status entry.
6. Add a Note with optional image upload.
7. Go to Dashboard and verify 7-day summary + daily recommendation.

## 5) Build solution
From repository root:

```bash
dotnet build DenTracking.sln
```
