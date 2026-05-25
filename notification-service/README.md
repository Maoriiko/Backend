# Notification Service

Multi-channel notification dispatcher with templates, delivery tracking, and retry logic.

## Features
- Email (SMTP), webhook, and in-app notification channels
- Handlebars-style HTML templates
- Delivery status tracking per notification
- Retry with backoff on failure
- Notification history API

## Tech Stack
.NET 8 · Minimal API · MailKit · EF Core (SQLite)

## Run
```bash
dotnet run
# POST /notifications  {"channel":"email","to":"user@example.com","template":"welcome","data":{...}}
# GET  /notifications/{id}
```
