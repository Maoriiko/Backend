# Rate-Limited REST API

A weather/quotes REST API demonstrating proper rate limiting per API key using sliding window algorithm.

## Features
- API key management (create, revoke)
- Sliding window rate limiting (configurable per key)
- Rate limit headers (X-RateLimit-Limit, X-RateLimit-Remaining, Retry-After)
- Redis-backed counters for distributed environments
- Fallback in-memory store for local dev

## Tech Stack
.NET 8 · Minimal API · StackExchange.Redis · ASP.NET Core Middleware

## Run
```bash
dotnet run
# Create key: POST /keys
# Use key: GET /quotes  with header  X-Api-Key: <your-key>
```
