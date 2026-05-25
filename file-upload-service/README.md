# File Upload + Processing Service

Accept file uploads, validate, store, trigger background processing, and return results.

## Features
- Multi-file upload with validation (type, size)
- Async background processing pipeline
- Support for images (resize/compress) and CSV (parse + return JSON)
- File metadata stored in SQLite
- Download processed results

## Tech Stack
.NET 8 · Minimal API · IFormFile · SixLabors.ImageSharp · EF Core

## Run
```bash
dotnet run
# POST /upload  (multipart/form-data)
# GET  /files/{id}/status
# GET  /files/{id}/download
```
