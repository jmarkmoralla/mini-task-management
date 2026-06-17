# Task Management

A full-stack task management application with employee assignment, built using a three-layer architecture with ASP.NET Core Web API backend and ASP.NET MVC 5 frontend.

## Architecture

```
┌──────────────────────────────────────────────────────────┐
│                 TaskManagement.UI                         │
│         (ASP.NET MVC 5, .NET Framework 4.8)              │
│                                                          │
│   Controllers (thin) → Views (HTML + jQuery AJAX)       │
│                                                          │
│   Consumes REST API at https://localhost:7180/api/       │
└─────────────────────────┬────────────────────────────────┘
                          │ HTTP REST (JSON)
┌─────────────────────────▼────────────────────────────────┐
│                 TaskManagement.Api                        │
│            (ASP.NET Core 6 Web API)                      │
│                                                          │
│   Controllers → Services → AppDbContext (EF Core 6)     │
│                                                          │
│   Swagger UI at /swagger                                 │
└─────────────────────────┬────────────────────────────────┘
                          │ Project Reference
┌─────────────────────────▼────────────────────────────────┐
│                TaskManagement.Data                        │
│              (Class Library, .NET 6)                     │
│                                                          │
│   Entities | DTOs | AppDbContext | EF Migrations         │
│                                                          │
│   Database: MySQL (via Pomelo.EntityFrameworkCore)       │
└──────────────────────────────────────────────────────────┘
```

### Projects

| Project | Stack | Role |
|---|---|---|
| **TaskManagement.Data** | .NET 6 Class Library | Domain entities, DTOs, EF Core DbContext, migrations |
| **TaskManagement.Api** | ASP.NET Core 6 Web API | RESTful API, business logic, data access |
| **TaskManagement.UI** | ASP.NET MVC 5 (.NET 4.8) | Frontend UI, jQuery AJAX client |

## Database

MySQL 8.0 database with three tables:

- **Tasks** — Parent task container (Title, Description)
- **Employees** — Workers that can be assigned to task items (EmployeeNo, FirstName, LastName, Email, IsActive)
- **TaskItems** — Individual work items belonging to a task, optionally assigned to an employee (ItemName, Status: New/InProgress/Done)

**Relationships:**
- Task 1→N TaskItem (cascade delete)
- Employee 1→N TaskItem (optional FK, set null on delete)

## Features

- **Task CRUD** — Create, list, view details, edit, delete tasks
- **Employee CRUD** — Create, list, edit, delete employees
- **Task Item Management** — Add items to tasks, edit name/status/assignment, delete
- **Employee Assignment** — Assign employees to individual task items, reassign or unassign
- **Status Tracking** — Each task item tracks New → InProgress → Done; parent task shows computed aggregate status (Empty/New/InProgress/Done)

## API Endpoints

### Tasks
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | List all tasks (with computed status and items) |
| GET | `/api/tasks/{id}` | Get task by ID |
| POST | `/api/tasks` | Create a task (`{title, description}`) |
| PUT | `/api/tasks/{id}` | Update a task (`{title, description}`) |
| DELETE | `/api/tasks/{id}` | Delete a task (cascade deletes items) |

### Task Items
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/tasks/{taskId}/items` | Add item to task (`{taskId, itemName, employeeId?}`) |
| GET | `/api/taskitems/{id}` | Get task item by ID |
| PUT | `/api/taskitems/{id}` | Update item (`{itemName, status, employeeId?}`) |
| DELETE | `/api/taskitems/{id}` | Delete task item |

### Employees
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/employees` | List all employees |
| GET | `/api/employees/{id}` | Get employee by ID |
| POST | `/api/employees` | Create employee (`{employeeNo, firstName, lastName, email, isActive}`) |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee (sets TaskItems.EmployeeId to null) |

## Setup

### Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)
- [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48) (for the UI project)
- [MySQL 8.0](https://dev.mysql.com/downloads/)

### Configuration

1. Update the connection string in `TaskManagement.Api/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=127.0.0.1;Port=3306;Database=TaskManagementDb;User Id=root;Password=your_password;AllowPublicKeyRetrieval=True;SslMode=None;"
   }
   ```

2. The API base URL is configured in `TaskManagement.UI/Web.config`:
   ```xml
   <add key="ApiBaseUrl" value="https://localhost:7180" />
   ```
   Make sure this matches your API's launch URL.

### Database Migration

```bash
cd TaskManagement.Api
dotnet ef database update
```

This applies the existing migration and creates the `TaskManagementDb` database with all tables.

### Run the Application

**API:**
```bash
cd TaskManagement.Api
dotnet run
```
The API starts on `https://localhost:7180` and `http://localhost:5180`. Swagger UI is available at `/swagger` in development mode.

**UI:** Open `TaskManagement.UI.sln` in Visual Studio and run the project (IIS Express), or deploy to IIS pointing to the TaskManagement.UI folder.

The UI loads at the configured port (default: `https://localhost:44304`) and communicates with the API via AJAX calls.
