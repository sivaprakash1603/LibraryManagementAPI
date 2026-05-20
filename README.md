# LibraryManagementAPI

Lightweight ASP.NET Core Web API for managing books and members in a library.

## Features

- CRUD for Books and Members
- Search books by title
- PostgreSQL (Npgsql) data store
- Swagger UI for interactive API exploration

## Requirements

- .NET 8 SDK
- PostgreSQL (running and reachable from the app)

## Setup

1. Update connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=yourdb;Username=postgres;Password=postgres"
}
```

2. Run migrations (if using EF Core migrations):

```bash
dotnet ef database update
```

3. Build and run the API:

```bash
dotnet build
dotnet run
```

By default Swagger will be available at `/swagger` when running in Development.

## Common requests

- Get all books:

```bash
curl http://localhost:5000/api/books
```

- Search books by title:

```bash
curl "http://localhost:5000/api/books/search?title=clean"
```

- Add a member (example):

```bash
curl -X POST 'http://localhost:5217/api/Member' \
  -H 'Content-Type: application/json' \
  -d '{
    "fullName": "Rahul Sharma",
    "email": "rahul@gmail.com",
    "phoneNumber": "9876543210",
    "membershipDate": "2026-05-20"
  }'
```

## Screenshots

Below are project screenshots included in the repository.

- Get all books
![GetAllBooks](Screenshots/GetAllBooks.png)

- Add book
![AddBook](Screenshots/AddBook.png)

- Get book by id
![GetBookById](Screenshots/GetBookById.png)

- Search book by title
![SearchBookByTitle](Screenshots/SearchBookByTitle.png)

- API Endpoints
![ApiEndpoints](Screenshots/SwaggerUI.png)

- Get all members
![GetAllMembers](Screenshots/GetAllMembers.png)

- Get member by id
![GetMemberById](Screenshots/GetMemberById.png)

- Add member
![AddMember](Screenshots/AddMember.png)

- PostgreSQL (local)
![pgsqldb](Screenshots/pgsqldb.png)

---
Created for the LibraryManagementAPI project.
