# SignalR Live Dashboard

Real-time server metrics dashboard pushed from server to all connected browsers via SignalR.

## Features
- Live CPU, RAM, disk I/O metrics pushed every second
- Multiple chart views (live, historical, alerts)
- Alert configuration: notify when CPU > threshold
- Connected clients counter
- Historical data stored in memory ring buffer

## Tech Stack
ASP.NET Core 8 · SignalR · IHostedService · System.Diagnostics

## Run
```bash
dotnet run
# Open http://localhost:5000 in browser
# Dashboard auto-connects and shows live metrics
```
