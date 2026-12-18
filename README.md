# Mini Shop (ASP.NET Core MVC)

A mini online shop built with ASP.NET Core MVC using in-memory data for GDG on Campus CIC Backend Track (Session 6).

## Features
- Product list page (`/Products`)
- Product details page (`/Products/Details/{id}`) with 404 handling for missing IDs
- Product description displayed on the details page
- Search by query string (`?search=...`) with a `"No products found"` fallback
- Category filtering without mutating the in-memory list

## How to Run
```bash
dotnet restore
dotnet run