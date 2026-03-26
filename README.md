# OGLH — Online Gamified Learning Hub

OGLH is a **role-based learning platform** with a .NET 8 Web API backend and an Angular frontend.  
It targets **gamified learning**, class management, lessons/quizzes/assignments, and school-level reporting.

## Core idea (what the app does)

- **Students**: join a class, access lessons, attempt quizzes, track progress and badges/leaderboards.
- **Teachers**: create/manage classes, publish lessons, assign work, review progress.
- **Schools**: view dashboard analytics, manage classes, and manage users in their school scope (admin-like view).

The backend uses JWT auth + role checks; the frontend routes users to `/student/*`, `/teacher/*`, `/school/*` based on role.

## Tech stack

- **Backend**: ASP.NET Core Web API (.NET 8), Entity Framework Core (InMemory for local dev; PostgreSQL supported), JWT auth, FluentValidation, Serilog, Swagger (dev only)
- **Frontend**: Angular 19, RxJS, ngx-translate, Chart.js, Phaser

## Run locally (Windows)

### 1) Backend (WebAPI)

Requirements:
- .NET SDK **8.x**

Run:

```powershell
cd c:\OGLH\OGLH\src\WebAPI
dotnet run
```

Backend URL (dev): `http://localhost:5052`

Swagger (dev): `http://localhost:5052/swagger`

### 2) Frontend (Angular)

Requirements:
- Node.js **18+** (recommended: latest LTS)
- npm (bundled with Node)

Install + run:

```powershell
cd c:\OGLH\frontend
npm install
npm start
```

Frontend URL: `http://localhost:4200`

Frontend talks to the backend via `frontend/src/environments/environment.ts` (`apiUrl: http://localhost:5052`).

## Configuration

### Development database

If no connection string is provided, the backend will use an **in-memory** database for development.

### Production database (PostgreSQL)

Set environment variable:
- `ConnectionStrings__DefaultConnection`

See `OGLH/DEPLOYMENT.md` for full production notes.

## Repo layout

- `OGLH/` — .NET solution (`OGLH.sln`)
  - `OGLH/src/WebAPI` — API host
  - `OGLH/src/Application` — application layer (DTOs, validators, services)
  - `OGLH/src/Domain` — domain entities
  - `OGLH/src/Infrastructure` — EF Core, repositories, JWT services
  - `OGLH/src/Shared` — shared helpers/models
- `frontend/` — Angular app









This visualization breaks down the application into 5 logical "lanes": Student, Teacher, School Admin, Automated Hub, and Data Storage.

Preview unavailable

🗺️ Interactive Diagram Documentation
I've also created a detailed technical artifact: 
oglh_swimlane_diagram.md

This document includes:

Mermaid Live Diagram: A digital version of the flowchart that updates based on the current system roles.
Decision Logic: Details on how the "Automated Hub" (your backend) handles things like Join Code Validation and Automatic Badge Awards.
Data Flow: Shows exactly when and where data is stored in your SQL/In-Memory database during a user's journey.
Key Flows Simplified:
The Join Loop: Teacher creates a class → System generates code → Student enters code → System validates → Database stores enrollment.
The Gamification Feedback: Student finishes quiz → API Hub syncs progress → Gamification logic checks criteria → Badge awarded to Student UI.
