# Multi-Tenant SaaS Boilerplate

ASP.NET Core API with complete tenant isolation, per-tenant configuration, and shared infrastructure.

## Features
- Tenant resolution by subdomain or header
- Per-tenant database schema isolation (schema-per-tenant)
- ASP.NET Core Identity with tenant-scoped users
- Tenant onboarding endpoint (creates DB schema + seed data)
- Global query filters for automatic tenant isolation

## Tech Stack
ASP.NET Core 8 · EF Core · SQL Server / SQLite · ASP.NET Identity

## Run
```bash
dotnet run
# Add header X-Tenant-Id: tenant1 to all requests
# POST /tenants/register
# POST /account/login
```
