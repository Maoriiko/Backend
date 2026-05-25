# Product Catalog with Full-Text Search

REST API for a product catalog with categories, filtering, and full-text search using EF Core + FTS5.

## Features
- Product CRUD with categories and tags
- Full-text search across name, description, and tags (SQLite FTS5)
- Faceted filtering: category, price range, in-stock
- Pagination with cursor support
- Bulk import via CSV

## Tech Stack
.NET 8 · Minimal API · EF Core · SQLite FTS5

## Run
```bash
dotnet run
# GET /products?search=laptop&category=electronics&minPrice=100&maxPrice=1000
# POST /products
```
