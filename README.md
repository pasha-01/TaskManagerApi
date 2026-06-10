# TaskManager API

## 📌 Overview

TaskManager API is a RESTful backend application built with **ASP.NET Core 8 Web API** and **MySQL**, using **ADO.NET** for direct database access. The project demonstrates clean backend architecture, CRUD operations, and JWT-based authentication without relying on an ORM such as Entity Framework.

This project was built as part of a hands-on learning journey to strengthen backend development skills and understand how data flows between an API and a relational database.

---

## 🚀 Features

* User Registration
* User Login
* JWT Authentication
* Password Hashing with BCrypt
* Create Tasks
* Retrieve Tasks
* Update Tasks
* Delete Tasks
* MySQL Database Integration
* ADO.NET Data Access
* Layered Project Structure
* Swagger/OpenAPI Documentation

---

## 🛠️ Tech Stack

* ASP.NET Core 8 Web API
* C#
* MySQL
* ADO.NET
* MySqlConnector
* JWT Bearer Authentication
* BCrypt.Net
* Swagger / OpenAPI

---

## 📁 Project Structure

```
TaskManagerApi/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── TasksController.cs
│
├── Data/
│   └── MySqlContext.cs
│
├── Models/
│   ├── Task.cs
│   ├── User.cs
│   └── Auth/
│       ├── LoginRequest.cs
│       └── RegisterRequest.cs
│
├── Services/
│   ├── AuthService.cs
│   └── TaskService.cs
│
├── Program.cs
├── appsettings.json
└── README.md
```

---

## ⚙️ Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/your-username/TaskManagerApi.git
cd TaskManagerApi
```

### 2. Install dependencies

```bash
dotnet restore
```

### 3. Configure the database

Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "MySqlConnection": "Server=localhost;Port=3306;Database=TaskManagerDb;User=root;Password=YOUR_PASSWORD;"
}
```

### 4. Create the database

```sql
CREATE DATABASE TaskManagerDb;
```

Create the required tables before running the application.

### 5. Run the project

```bash
dotnet run
```

Open Swagger:

```
https://localhost:<PORT>/swagger
```

---

## 🔐 Authentication

The API uses JWT Bearer Authentication.

### Register

```
POST /api/auth/register
```

### Login

```
POST /api/auth/login
```

After logging in, copy the generated JWT token and use it as:

```
Authorization: Bearer YOUR_TOKEN
```

for protected endpoints.

---

## 📌 API Endpoints

### Authentication

| Method | Endpoint             |
| ------ | -------------------- |
| POST   | `/api/auth/register` |
| POST   | `/api/auth/login`    |

### Tasks

| Method | Endpoint          |
| ------ | ----------------- |
| GET    | `/api/tasks`      |
| POST   | `/api/tasks`      |
| PUT    | `/api/tasks/{id}` |
| DELETE | `/api/tasks/{id}` |

---

## 📚 Learning Objectives

This project focuses on understanding:

* REST API development
* Clean backend architecture
* ADO.NET database programming
* SQL query execution
* Dependency Injection
* JWT authentication
* Password hashing
* HTTP methods and status codes
* Layered application design

---

## 🔮 Planned Improvements

* User-specific task ownership
* Global exception handling middleware
* Input validation enhancements
* Refresh tokens
* Role-based authorization
* Logging
* Docker support
* Unit testing
* Repository pattern implementation

---

## 👨‍💻 Author
Muhammad Kamal Pasha

Built as part of a backend development learning journey with a focus on understanding core concepts through practical implementation.
