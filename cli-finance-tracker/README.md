# CLI Finance Tracker

Command-line tool to log income and expenses, categorize them, and generate monthly summaries.

## Features
- Add income/expense entries
- Category management
- Monthly summary reports
- Export to CSV
- Budget vs. actual tracking per category

## Tech Stack
.NET 8 · Console App · EF Core (SQLite) · Spectre.Console

## Run
```bash
dotnet run -- add --type expense --amount 45.00 --category Food --note "Grocery run"
dotnet run -- report --month 2024-01
dotnet run -- export --output report.csv
dotnet run -- list
```
