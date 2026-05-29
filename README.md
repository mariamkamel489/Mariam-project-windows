# 🎓 Training Center Management System

A production-ready, full-stack **ASP.NET Core MVC (.NET 10)** web application for managing departments, instructors, trainees, courses, and course results — backed by **PostgreSQL** and **Entity Framework Core**.

---

## ✨ Features

- ✅ Full CRUD for all 5 entities
- ✅ Clean Architecture (Repository + Service pattern)
- ✅ EF Core Code-First with Fluent API
- ✅ PostgreSQL database
- ✅ Image upload for Instructors & Trainees
- ✅ Modern sidebar dashboard UI (Bootstrap 5)
- ✅ DataTables with search, sort, pagination
- ✅ SweetAlert2 delete confirmations
- ✅ Toastr toast notifications
- ✅ Dark/Light theme toggle
- ✅ Async/Await throughout
- ✅ Seed data pre-loaded
- ✅ VS Code fully configured (`launch.json`, `tasks.json`)

---

## 🏗 Project Structure

```
TrainingCenterMVC/
├── Controllers/           # MVC Controllers
├── Data/                  # ApplicationDbContext
├── Helpers/               # ImageUploadHelper
├── Migrations/            # EF Core Migrations (auto-generated)
├── Models/                # Entity models
├── Repositories/          # Generic Repository pattern
├── Services/              # Business logic services
├── ViewModels/            # ViewModels for forms/views
├── Views/                 # Razor views (all CRUD pages)
│   ├── Home/              # Dashboard
│   ├── Department/
│   ├── Instructor/
│   ├── Trainee/
│   ├── Course/
│   ├── CourseResult/
│   └── Shared/            # Layout, Error pages
├── wwwroot/
│   ├── css/site.css       # Custom styles
│   ├── js/site.js         # Custom JS
│   └── uploads/           # Image uploads (auto-created)
├── .vscode/
│   ├── launch.json
│   └── tasks.json
├── appsettings.json
├── Program.cs
└── TrainingCenterMVC.csproj
```

---

## 🚀 Getting Started

### Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 10.0+ |
| PostgreSQL | 14+ |
| VS Code | Latest |
| C# Dev Kit (VS Code extension) | Latest |

---

## 🐘 PostgreSQL Setup

### 1. Install PostgreSQL
Download from: https://www.postgresql.org/download/

### 2. Create the Database

Connect to psql or pgAdmin and run:

```sql
CREATE DATABASE "TrainingCenterDb";
```

### 3. Configure Connection String

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=TrainingCenterDb;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

> ⚠️ Replace `YOUR_PASSWORD` with your actual PostgreSQL password.

---

## 🗄 EF Core Migrations

### Install EF CLI tool (if not already installed)
```bash
dotnet tool install --global dotnet-ef
```

### Add Migration
```bash
cd TrainingCenterMVC
dotnet ef migrations add InitialCreate
```

### Apply Migration & Create Tables
```bash
dotnet ef database update
```

> 💡 The application also auto-applies pending migrations on startup via `db.Database.Migrate()` in `Program.cs`.

---

## ▶️ Running in VS Code

### Option 1: Terminal
```bash
cd TrainingCenterMVC
dotnet run
```
Then open: **http://localhost:5000** or **https://localhost:5001**

### Option 2: VS Code Debugger
1. Open the project folder in VS Code
2. Press **F5** or go to `Run > Start Debugging`
3. The browser will open automatically

### Option 3: Hot Reload (development)
```bash
dotnet watch run
```

---

## 🌐 Default URLs

| Environment | URL |
|-------------|-----|
| HTTP  | http://localhost:5000 |
| HTTPS | https://localhost:5001 |

### Page Routes

| Page | Route |
|------|-------|
| Dashboard | `/` |
| Departments | `/Department` |
| Instructors | `/Instructor` |
| Trainees | `/Trainee` |
| Courses | `/Course` |
| Course Results | `/CourseResult` |

---

## 📦 NuGet Packages

| Package | Purpose |
|---------|---------|
| `Microsoft.EntityFrameworkCore` 10.0.4 | ORM core |
| `Microsoft.EntityFrameworkCore.Tools` 10.0.4 | Migration CLI tools |
| `Microsoft.EntityFrameworkCore.Design` 10.0.4 | Design-time tools |
| `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.2 | PostgreSQL provider |
| `Microsoft.VisualStudio.Web.CodeGeneration.Design` 10.0.0 | Scaffolding |

---

## 🎨 Frontend Libraries (CDN)

| Library | Purpose |
|---------|---------|
| Bootstrap 5.3 | UI framework |
| Bootstrap Icons | Icon set |
| DataTables 1.13 | Table search/sort/pagination |
| SweetAlert2 | Delete confirmations |
| Toastr | Toast notifications |
| Google Fonts (Inter) | Modern typography |

---

## 🗃 Database Schema

### Entities & Relationships

```
Department (1) ──── (N) Instructor
Department (1) ──── (N) Trainee
Department (1) ──── (N) Course
Course     (1) ──── (N) Instructor
Course     (1) ──── (N) CourseResult
Trainee    (1) ──── (N) CourseResult
```

### Table Summary

| Table | Key Fields |
|-------|-----------|
| `Departments` | Id, Name, Manager |
| `Instructors` | Id, Name, ImagePath, Salary, Address, DepartmentId, CourseId |
| `Trainees` | Id, Name, ImagePath, Address, Grade, DepartmentId |
| `Courses` | Id, Name, Degree, MinDegree, Hours, DepartmentId |
| `CourseResults` | Id, Degree, CourseId, TraineeId |

---

## 🖼 Image Upload

- Images are stored in `wwwroot/uploads/instructors/` and `wwwroot/uploads/trainees/`
- Allowed types: `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`
- Maximum file size: **5 MB**
- File path stored as relative URL in database

---

## 🔧 Troubleshooting

### ❌ "connection refused" on startup
- Verify PostgreSQL service is running
- Check username/password in `appsettings.json`
- Ensure database `TrainingCenterDb` exists

### ❌ "dotnet ef not found"
```bash
dotnet tool install --global dotnet-ef
# Add to PATH:
$env:PATH += ";$env:USERPROFILE\.dotnet\tools"
```

### ❌ Build errors about Roslyn assemblies
These are warnings from `Microsoft.VisualStudio.Web.CodeGeneration.Design` and are safe to ignore — they don't affect the app at runtime.

### ❌ Migration fails with TypeLoadException
The migration issue may arise from Roslyn conflicts. Use:
```bash
dotnet ef migrations add InitialCreate --no-build
```
Or simply run the app — it auto-migrates on startup.

### ❌ Images not displaying after upload
- Ensure `wwwroot/uploads` directory is writable
- Check that `UseStaticFiles()` middleware is registered in `Program.cs`

### ❌ Cannot delete department/course
Foreign key constraints prevent deletion when related records exist. Delete child records first (instructors, trainees, courses for departments).

---

## 🏛 Architecture

```
HTTP Request
    │
    ▼
Controller  ──▶  Service  ──▶  ApplicationDbContext  ──▶  PostgreSQL
    │                │
    ▼                └──▶  ImageUploadHelper
Razor View
    │
    ▼
HTML Response
```

---

## 📝 License

This project is for educational purposes.

---

*Built with ❤️ using ASP.NET Core 10, Entity Framework Core, and PostgreSQL*
