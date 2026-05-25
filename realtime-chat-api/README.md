# Real-Time Chat API

WebSocket-based chat backend with rooms, typing indicators, and message persistence.

## Features
- Multiple chat rooms
- Real-time message delivery via SignalR
- Typing indicators
- Message history stored in SQLite
- User presence (online/offline)

## Tech Stack
.NET 8 · ASP.NET Core · SignalR · EF Core (SQLite)

## Run
```bash
dotnet run
# Connect to hub: ws://localhost:5000/hubs/chat
# Swagger: http://localhost:5000/swagger
```
