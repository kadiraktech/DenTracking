# API Endpoints

Base URL (dev): `https://localhost:7091`

## Auth

### POST `/api/auth/register`
Request:
```json
{
  "email": "john@example.com",
  "password": "StrongPassword123!",
  "fullName": "John Doe",
  "birthDate": "1998-05-20"
}
```
Response (200):
```json
{
  "success": true,
  "message": "Kayit basarili.",
  "accessToken": null,
  "expiresAtUtc": null,
  "userId": null,
  "email": null,
  "fullName": null
}
```

### POST `/api/auth/login`
Request:
```json
{
  "email": "john@example.com",
  "password": "StrongPassword123!"
}
```
Response (200):
```json
{
  "success": true,
  "message": "Giris basarili.",
  "accessToken": "eyJ...",
  "expiresAtUtc": "2026-02-18T12:00:00Z",
  "userId": 1,
  "email": "john@example.com",
  "fullName": "John Doe"
}
```

## Profile (Authorize: Bearer)

### GET `/api/profile`
Response (200):
```json
{
  "userId": 1,
  "email": "john@example.com",
  "fullName": "John Doe",
  "birthDate": "1998-05-20"
}
```

### PUT `/api/profile`
Request:
```json
{
  "email": "john.new@example.com",
  "fullName": "John Doe",
  "birthDate": "1998-05-20",
  "newPassword": "AnotherStrong123!"
}
```
Response (200):
```json
{
  "success": true,
  "message": "Profil guncellendi."
}
```

## Dental Health (Authorize: Bearer)

### GET `/api/dental/summary`
Response (200):
```json
{
  "fullName": "John Doe",
  "last7DaysEntries": [],
  "dailyRecommendation": {
    "id": 2,
    "title": "Floss Reminder",
    "text": "Use floss once daily.",
    "isActive": true,
    "createdAt": "2026-02-17T10:00:00Z",
    "updatedAt": null
  }
}
```

### GET `/api/dental/goals`
Response (200): array of goals.

### POST `/api/dental/goals`
Request:
```json
{
  "title": "Brush after breakfast",
  "description": "2 minutes",
  "period": "Daily",
  "importance": 2
}
```
Response (200):
```json
{
  "success": true,
  "message": "Hedef eklendi."
}
```

### DELETE `/api/dental/goals/{id}?confirmed=true`
Response (200):
```json
{
  "success": true,
  "message": "Hedef silindi."
}
```

### POST `/api/dental/status`
Request:
```json
{
  "goalId": 3,
  "entryDate": "2026-02-18",
  "entryTime": "08:00:00",
  "durationMinutes": 2,
  "applied": true
}
```
Response (200):
```json
{
  "success": true,
  "message": "Durum kaydi eklendi."
}
```

### GET `/api/dental/status/7days`
Response (200): array of entry summary rows.

## Notes (Authorize: Bearer)

### GET `/api/notes`
Response (200): array of recent notes.

### POST `/api/notes` (multipart/form-data)
Form fields:
- `text`: string (required)
- `image`: file (`.jpg`, `.jpeg`, `.png`, optional)

Response (200):
```json
{
  "success": true,
  "message": "Not eklendi."
}
```

Uploaded files are stored at:
- `wwwroot/uploads`

Returned image paths are relative (example: `/uploads/abc123.png`).
