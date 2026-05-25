# Background Job Queue

A job scheduling system that accepts async tasks, queues them, processes them with a background worker, and retries on failure.

## Features
- Submit jobs via REST API
- Background worker processes jobs from queue
- Retry with exponential backoff (max 3 attempts)
- Job status tracking (Pending, Running, Completed, Failed)
- Built-in job types: SendEmail, ResizeImage, GenerateReport

## Tech Stack
.NET 8 · IHostedService · Channel<T> · EF Core (SQLite)

## Run
```bash
dotnet run
# POST /jobs  {"type":"SendEmail","payload":{"to":"user@example.com","subject":"Hello"}}
# GET  /jobs/{id}  -> check status
```
