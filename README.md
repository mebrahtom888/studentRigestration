# 🎓 Student Registration System

A complete **ASP.NET Core MVC + MongoDB** web application for registering and managing student records — with search, filtering, validation, and a modern Bootstrap UI.

![UML Diagram](backend/Controllers/UML%20Student%20Management%20System%20Diagram.png)

---

## ✨ Features

| # | Feature | Description |
|---|---------|-------------|
| 1 | **Register Students** | Full registration form with client & server-side validation |
| 2 | **View Students** | Sortable directory with avatar, contact info, and status badges |
| 3 | **Search & Filter** | Live search by ID, name, email, department + department/status filters with a Clear/Reset button |
| 4 | **Update Students** | Edit any field with unique-ID and unique-email checks |
| 5 | **Delete Students** | Confirmation page before permanent deletion |
| 6 | **Clear Input Fields** | "Clear Fields" buttons on Create/Edit forms and the search bar |
| — | **Statistics dashboard** | Real-time total, active, and department counts |
| — | **Duplicate protection** | Unique Student ID enforced (MongoDB index + validation) |
| — | **Demo data seeding** | One-click sample students when the database is empty |
| — | **Error handling** | Graceful redirects + flash messages for missing/invalid records |

---

## 🛠️ Tech Stack

- **Backend:** ASP.NET Core MVC on **.NET 10** (C#)
- **Database:** **MongoDB** (via `MongoDB.Driver` 3.14.1)
- **Frontend:** Bootstrap 5.3, Bootstrap Icons, jQuery Validation, custom CSS
- **Architecture:** Controller → Service (`IStudentService`) → MongoDB Collection

---

## 📁 Project Structure

```
studentRigestrationSystem/
├── backend/                        # ASP.NET Core MVC app
│   ├── Controllers/
│   │   ├── StudentsController.cs   # CRUD + search/filter + seeding
│   │   └── HomeController.cs       # Error page
│   ├── Models/
│   │   ├── Student.cs              # Student entity (with validation attributes)
│   │   ├── StudentIndexViewModel.cs
│   │   └── MongoDbSettings.cs
│   ├── Services/
│   │   ├── IStudentService.cs
│   │   └── StudentService.cs       # MongoDB data access
│   ├── Program.cs                  # App bootstrap & routing
│   ├── appsettings.json            # MongoDB connection settings
│   └── StudentRegistrationSystem.csproj
├── frontend/                       # Views & static assets (linked into backend build)
│   ├── Views/
│   │   ├── Students/               # Index, Create, Edit, Details, Delete
│   │   ├── Shared/                 # _Layout, Error, validation partials
│   │   └── Home/
│   └── wwwroot/                    # CSS, JS, Bootstrap/jQuery libs
├── .gitignore
├── run.sh                          # One-command launcher (Linux/macOS)
├── run.bat                         # One-command launcher (Windows)
└── README.md
```

---

## 🚀 Getting Started

### Prerequisites

1. **.NET 10 SDK**
2. **MongoDB** running locally (default port `27017`)

### 🚀 Quick Start (recommended)

```bash
./run.sh        # Linux / macOS
```

```bat
run.bat         # Windows
```

The script starts MongoDB if it isn't already running, builds the app, and serves it at **http://localhost:5280** (Ctrl+C to stop).

**Expected output (Linux / macOS):**

```text
[ok]    MongoDB already running on port 27017
[info] Building and starting the Student Registration System...
       Now listening on: http://localhost:5280
```

If everything is already up, the script simply reports it:

```text
[ok]    MongoDB already running on port 27017
[ok]    Application already running -> http://localhost:5280
```

> Works on **Linux, macOS** (`run.sh`) and **Windows** (`run.bat`).

### Manual start

#### 1. Start MongoDB

```bash
mongod --dbpath ./backend/data/db
```
*(or your own data directory / system service)*

#### 2. Run the application

```bash
cd backend
dotnet run
```

Then open: **http://localhost:5280**

> The app defaults to the **Students Directory** (`/`), so you land directly on the main page.

---

## ⚙️ Configuration

`backend/appsettings.json`:

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "StudentRegistrationDb",
    "CollectionName": "Students"
  }
}
```

Change `ConnectionString` if your MongoDB is remote or requires authentication.

---

## 🗄️ Data Model

| Field | Type | Validation |
|-------|------|------------|
| Student ID | string | Required, 2–20 chars, `[a-zA-Z0-9-_]`, **unique** |
| First / Last Name | string | Required, max 50 chars |
| Email | string | Required, valid format, **unique (case-insensitive)** |
| Phone | string | Required, valid phone format |
| Date of Birth | date | Required |
| Gender | string | Male / Female / Other |
| Department | string | Required (10 predefined + any existing) |
| Enrollment Date | date | Required |
| Address | string? | Optional, max 200 chars |
| Status | string | Active / Inactive / Graduated |

Indexes: **unique index on `studentId`** created automatically at startup.

---

## 📌 Key Routes

| Route | Method | Purpose |
|-------|--------|---------|
| `/` or `/Students` | GET | Directory + search/filter/stats |
| `/Students/Create` | GET/POST | Register a student |
| `/Students/Details/{id}` | GET | Student profile |
| `/Students/Edit/{id}` | GET/POST | Update a student |
| `/Students/Delete/{id}` | GET/POST | Confirm & delete |
| `/Students/SeedSampleData` | POST | Load demo data (only when empty) |

---

## ✅ Recent Fixes (gap review)

- Fixed **500 errors** when searching or submitting input containing regex special characters (`(`, `[`, `+`, …)
- Statistics cards now show **true database totals**, not filtered counts
- "Load Demo Data" button only appears when the database is **actually empty**
- Added **email uniqueness** enforcement on create/edit
- Added `app.UseHttpsRedirection()` and a root `.gitignore` (build artifacts & Mongo data no longer tracked)

---

## 🔮 Possible Enhancements

- Pagination for large directories
- Export to CSV / print student profile
- Authentication & roles (admin vs. instructor)
- Email validation against a university domain
- Unit & integration tests

---

*Built with ASP.NET Core MVC & MongoDB.* 🚀
