# Library Management System - Backend

.NET Core Web API for managing books and categories with Clean Architecture.

## Tech Stack
- .NET Core Web API
- Entity Framework Core + ADO.NET
- SQL Server/LocalDB
- Clean Architecture (DDD, Repository Pattern)
- Swagger Documentation

## Features
- Books CRUD operations
- Categories CRUD operations
- Many-to-many relationship (Books ↔ Categories)
- ADO.NET with Stored Procedures

## Setup

1. **Clone & Navigate**
   ```bash
   git clone https://github.com/ElhamAlabsi/library-backend.git
   cd library-backend
   ```

2. **Update Connection String** in `appsettings.json`
   ```json
   "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Integrated Security=True;Trust Server Certificate=True;Encrypt=False;"
   ```

3. **Create Database**
   ```bash
   dotnet ef database update
-*   ```

4. **Run**
   ```bash
   dotnet run
   ```

5. **Access API**: `https://localhost:5001/swagger`

## API Endpoints
- `GET/POST/PUT/DELETE /api/books` - Books management
- `GET/POST/PUT/DELETE /api/categories` - Categories management
- `GET /api/books/with-categories-sp` - ADO.NET + Stored Procedure

## Time Estimation and Actual Time Spent:

Estimated Time: ~40 hours
Actual Time Spent: 45 hours

## Challenges Faced
- Integrating Angular frontend with .NET backend services.
- Implementing ADO.NET with stored procedures.



## AI Tools Used
- Used AI-powered tools for guidance and debugging (ChatGPT, Claude AI). No chat history included.
