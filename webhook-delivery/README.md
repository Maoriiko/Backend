# Webhook Delivery System

Register HTTP endpoints, receive events, and deliver webhooks with HMAC signature validation, retries, and delivery logs.

## Features
- Register/manage webhook endpoints per event type
- HMAC-SHA256 request signing
- Retry queue with exponential backoff
- Delivery log with response codes
- Event simulation endpoint for testing

## Tech Stack
.NET 8 · Minimal API · HttpClient · EF Core (SQLite)

## Run
```bash
dotnet run
# POST /endpoints   register a webhook endpoint
# POST /events      trigger an event (delivers to all registered endpoints)
# GET  /deliveries  view delivery log
```
