# URL Shortener with Analytics

Shorten URLs and track click analytics per link including click count, referrers, and timestamps.

## Features
- Shorten any URL with auto-generated or custom slug
- Redirect with 302 and record analytics
- Per-link stats: total clicks, unique IPs, top referrers
- Redis caching for hot links
- Expiry support

## Tech Stack
.NET 8 · Minimal API · EF Core (SQLite) · StackExchange.Redis

## Run
```bash
dotnet run
# POST /shorten  {"url":"https://example.com","customSlug":"mylink"}
# GET  /{slug}   -> redirect + track
# GET  /stats/{slug} -> analytics
```
