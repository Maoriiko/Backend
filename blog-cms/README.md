# Blog CMS with Admin Panel

Full CRUD blog engine using Razor Pages for admin and a REST API for the public frontend.

## Features
- Create, edit, publish, and delete posts
- Tag and category management
- Slug-based SEO URLs
- Markdown content with HTML rendering
- Paginated public API + Razor Pages admin

## Tech Stack
ASP.NET Core 8 · Razor Pages · EF Core (SQLite) · Markdig (Markdown)

## Run
```bash
dotnet run
# Admin: http://localhost:5000/admin
# API:   GET /api/posts
```
