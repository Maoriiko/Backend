# JWT Auth Microservice

A standalone authentication service built with ASP.NET Core Minimal API.
Handles user registration, login, JWT issuance, refresh tokens, and role-based access.

## Features
- User register / login
- JWT access token (15 min) + refresh token (7 days)
- Role management (Admin, User)
- Token revocation endpoint
- Password hashing with BCrypt

## Tech Stack
.NET 8 · Minimal API · EF Core (SQLite) · BCrypt · System.IdentityModel.Tokens.Jwt

## Run
```bash
dotnet restore
dotnet run
# Swagger at https://localhost:5001/swagger
```

## Endpoints
| Method | Path | Description |
|--------|------|-------------|
| POST | /auth/register | Register new user |
| POST | /auth/login | Login, get tokens |
| POST | /auth/refresh | Refresh access token |
| POST | /auth/revoke | Revoke refresh token |
| GET  | /auth/me | Get current user (auth required) |
