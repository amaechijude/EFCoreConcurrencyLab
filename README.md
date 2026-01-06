# EF Core Concurrency Lab

This project demonstrates the concurrency limitations of Entity Framework Core's `DbContext` and how to properly handle parallel database operations.

## Overview

EF Core's `DbContext` is **not thread-safe**. A single `DbContext` instance cannot be used to execute multiple query or update operations concurrently. Attempting to do so will result in exceptions or data corruption.

This lab provides concrete examples of:

1.  **The Problem**: Code that attempts to use a scoped `DbContext` inside `Task.WhenAll` or `Parallel.ForEachAsync`.
2.  **The Solution**: How to use `IDbContextFactory<T>` to create short-lived `DbContext` instances for each parallel operation.

## Prerequisites

- .NET 10.0 SDK
- Visual Studio Code or Visual Studio 2022+

## Getting Started

1.  Clone the repository.
2.  Navigate to the project folder.
3.  Run the application:
    ```bash
    dotnet run
    ```
    The application uses an in-memory SQLite database (`app.db`), so no external database setup is required. The database is automatically created on startup.

## Testing the Endpoints

You can use the included `EFCoreConcurrencyLabs.http` file or the Swagger UI (if configured) or simply `curl` to test the endpoints.

### 1. ❌ The Failure Scenarios (Shared DbContext)

These endpoints will fail with a concurrency exception (e.g., `System.InvalidOperationException`) because they try to use the same `DbContext` instance across multiple threads.

- **Task.WhenAll Failure**:
  ```http
  GET http://localhost:5033/demo/fail/whenall
  ```
- **Parallel.ForEachAsync Failure**:
  ```http
  GET http://localhost:5033/demo/fail/parallelforeach
  ```

### 2. ✅ The Fix (IDbContextFactory)

These endpoints succeed because they use `IDbContextFactory` to create a separate `DbContext` for each parallel task.

- **Task.WhenAll Fix**:
  ```http
  GET http://localhost:5033/demo/fix/whenall
  ```
- **Parallel.ForEachAsync Fix**:
  ```http
  GET http://localhost:5033/demo/fix/parallelforeach
  ```

### 3. Other Utilities

- **Seed Data**:

  ```http
  POST http://localhost:5033/demo/seed
  ```

  Adds sample products to the database if fewer than 10 exist.

- **Summary (Direct vs Factory)**:
  Compare `GET /demo/summary/direct` (potential failure) and `GET /demo/summary/factory` (safe parallel execution).

## Key Takeaways

- **Never** share a `DbContext` instance across parallel tasks.
- Use `IDbContextFactory<T>` when you need to perform parallel database work in a web application.
- Register the factory in `Program.cs`:
  ```csharp
  builder.Services.AddDbContextFactory<AppDbContext>(
      options => options.UseSqlite("..."),
      ServiceLifetime.Singleton
  );
  ```
