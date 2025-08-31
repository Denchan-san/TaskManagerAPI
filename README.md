# TaskManager API

A simple task management REST API with JWT authentication, user and task management, and task filtering/pagination.

---

## Table of Contents

1. [Features](#features)  
2. [Requirements](#requirements)  
3. [Setup Instructions](#setup-instructions)  
4. [Environment Variables](#environment-variables)  
5. [Running the Application](#running-the-application)  
6. [API Endpoints](#api-endpoints)  
7. [Architecture and Design Choices](#architecture-and-design-choices)  
8. [Pagination Example](#pagination-example)

---

## Features

- User registration and login with JWT authentication.  
- Secure password storage with hashing and complexity validation.  
- CRUD operations for tasks associated with users.  
- Filtering tasks by status, due date, and priority.  
- Sorting and pagination support for task lists.  
- JWT-secured API endpoints.  

---

## Requirements

- [.NET 7 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/7.0)  
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)  
- [Postman](https://www.postman.com/) or `curl` for testing API endpoints  (Swagger will run when you start the project)

---

## Setup Instructions

1. Clone the repository:  
```bash
git clone <repository-url>
cd TaskManager
```

2. Install NuGet packages:  
```bash
dotnet restore
```

3. Apply database migrations:  
```bash
cd TaskManager.Infrastructure
dotnet ef database update --startup-project ../TaskManager.API
```

---

## Environment Variables

Create a `.env` file in the **TaskManager.API** project root (or set system environment variables):

```
ConnectionStrings__DefaultConnection=Server=YOUR_SERVER;Database=TaskManagerDb;Trusted_Connection=True;TrustServerCertificate=True;
JwtSettings__SecretKey=super_secret_key_123456
JwtSettings__Issuer=TaskManagerAPI
JwtSettings__Audience=TaskManagerClient
JwtSettings__ExpiryMinutes=60
```

**Notes:**  
- Replace `YOUR_SERVER` with your SQL Server instance.  
- Do **not** commit `.env` to version control.  

---

## Running the Application

1. Ensure environment variables are loaded.  
2. Navigate to the API project folder and run:  
```bash
dotnet run
```
3. The API will run at `https://localhost:7037` (HTTPS) or `http://localhost:5037` (HTTP).  
4. Swagger UI is available at `https://localhost:7037/swagger/index.html`.

---

## API Endpoints

### Authentication

- **POST** `/api/Auth/register` – Register a new user.  
```json
{
  "username": "example",
  "email": "example@example.com",
  "password": "Password123!"
}
```

- **POST** `/api/Auth/login` – Login and get a JWT.  
```json
{
  "login": "example",
  "password": "Password123!"
}
```

### Tasks

All task endpoints require JWT Bearer token in the `Authorization` header:  
`Authorization: Bearer <token>`

- **POST** `/api/Tasks` – Create a new task  
```json
{
  "title": "Finish project",
  "description": "Complete backend and frontend",
  "dueDate": "2025-08-31T18:00:00Z",
  "status": 0,
  "priority": 1
}
```

- **GET** `/api/Tasks` – Get all tasks with optional filtering, sorting, and pagination  
Query parameters: `status`, `dueDate`, `priority`, `page`, `pageSize`

- **GET** `/api/Tasks/{id}` – Get task details by ID  

- **PUT** `/api/Tasks/{id}` – Update a task  
```json
{
  "title": "Updated task",
  "description": "Updated description",
  "dueDate": "2025-09-01T12:00:00Z",
  "status": 1,
  "priority": 2
}
```

- **DELETE** `/api/Tasks/{id}` – Delete a task  

---

## Architecture and Design Choices

- **Project Structure**:
  - `TaskManager.API` – ASP.NET Core Web API  
  - `TaskManager.Application` – Services, DTOs  
  - `TaskManager.Domain` – Domain models and interfaces  
  - `TaskManager.Infrastructure` – EF Core data context and repositories  

- **Authentication**:
  - JWT tokens issued on login.  
  - Passwords hashed with `PasswordHasher<User>`.

- **Task Management**:
  - Tasks associated with a specific user (`UserId`).  
  - Authorization ensures users can only access their own tasks.  
  - Filtering, sorting, and pagination implemented at repository layer.

- **Configuration & Secrets**:
  - Secrets stored in environment variables to avoid committing sensitive data.

- **Database**:
  - SQL Server via EF Core.  
  - Referential integrity: `User` → `Tasks` (cascade delete).  

---

## Pagination Example

- Request:  
```
GET /api/Tasks?page=1&pageSize=10
```

- Response:  
```json
{
  "items": [...],
  "page": 1,
  "pageSize": 10,
  "totalItems": 42,
  "totalPages": 5
}
```

---

## .env.example

```
# Database
ConnectionStrings__DefaultConnection=Server=YOUR_SERVER;Database=TaskManagerDb;Trusted_Connection=True;TrustServerCertificate=True;

# JWT
JwtSettings__SecretKey=your_super_secret_key
JwtSettings__Issuer=TaskManagerAPI
JwtSettings__Audience=TaskManagerClient
JwtSettings__ExpiryMinutes=60
```

**Instructions:** Copy `.env.example` to `.env` and fill in your secrets.

