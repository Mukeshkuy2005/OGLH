# OGLH – Project Documentation

This document explains every part of the OGLH (Online Gamified Learning Hub) project: what each component does, how data and requests flow, and how to run or change the system step by step.

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Solution Structure](#2-solution-structure)
3. [Request Flow (End-to-End)](#3-request-flow-end-to-end)
4. [Backend: Program.cs (Startup Pipeline)](#4-backend-programcs-startup-pipeline)
5. [Application Layer (Services + Repository Pattern)](#5-application-layer-services--repository-pattern)
6. [Domain Entities](#6-domain-entities)
7. [Infrastructure](#7-infrastructure)
8. [Controllers](#8-controllers)
9. [Frontend (Angular)](#9-frontend-angular)
10. [Configuration](#10-configuration)
11. [Deployment](#11-deployment)
12. [CI/CD](#12-cicd)
13. [Testing](#13-testing)
14. [API Reference](#14-api-reference)

---

## 1. Project Overview

**OGLH (Online Gamified Learning Hub)** is an enterprise-scale, multi-tenant digital school management platform designed for modern classrooms:

- **Backend:** ASP.NET Core Web API (.NET 8)
- **Frontend:** Angular 19 (Standalone Components + Signals)
- **Data:** PostgreSQL (Production) or EF Core In-Memory (Development)
- **Gamification:** Integrated Leaderboards, Badges, and Phaser-based games

**Main features:**

- **Multi-Tenancy:** Each school has its own siloed environment and data scope.
- **RBAC:** Four distinct roles: Admin (Global), School (Admin/Manager), Teacher, and Student.
- **Class Management:** Teachers manage classes; students join via 8-character `ClassJoinCodes`.
- **Gamification:** Assignments turn into games; XP and Badges are awarded automatically.
- **Offline Sync:** Interaction logs are cached if the internet drops and synced when restored.
- **Real-time Reporting:** Automated grading curves and performance metrics for schools.

---

## 2. Solution Structure

The solution (`OGLH.sln`) follows **Clean Architecture** principles:

| Project | Purpose |
|--------|--------|
| **OGLH.Domain** | Core entities (User, School, Class, Lesson, Enrollment, Badge, etc.). Defines the domain model without external dependencies. |
| **OGLH.Application** | Business logic: Services (UserService, ContentService), DTOs, Validators (FluentValidation), and core interfaces. |
| **OGLH.Infrastructure** | Implementations: DBContext (PostgreSQL), Repository Pattern implementations, JWT Token generation, and external service adapters. |
| **OGLH.WebAPI** | The API host: Program.cs, Controllers, Custom Middlewares (Error Handling, Auth). |
| **OGLH.Shared** | Common models, constants, and utilities shared across projects. |

**Frontend** (located in the `frontend/` folder):
- **Angular 19 SPA**: Features modern Standalone components, Signals for state management, RxJS for data flow, and Phaser for game mechanics.

---

## 3. Request Flow (End-to-End)

Example: **A School Admin adds a new student and enrolls them in a class.**

1. **Frontend:** School Admin enters student details in the User Management UI. Angular calls `UserService.addUser()`.
2. **HTTP:** Request goes to `POST /api/school/users` with `Authorization: Bearer <JWT>`.
3. **Backend Pipeline:**
   - **Serilog Logging:** Captures request metadata.
   - **CORS & Rate Limiter:** Checks origin and request frequency.
   - **Authentication:** Validates JWT against the secret and checks if it's expired.
   - **Error Handling Middleware:** Sets up a catch-all for any unhandled exceptions.
   - **Authorization:** Verifies user role (Admin or School).
4. **SchoolController.AddUser:**
   - **Resolve School Context:** Uses the `ResolveSchoolIdAsync` helper to ensure the user is modifying their own school.
   - **Validation:** FluentValidation checks the DTO for missing fields.
   - **Logic Execution:** Calls `IUserService.RegisterAsync` to create the user entity.
   - **Persistence:** If a `ClassId` was provided, the controller calls `IEnrollmentRepository` to link the new student to that class.
5. **Database:** Entity Framework saves the new User and Enrollment records.
6. **Controller:** Returns `200 OK` with the created user's ID, role, and assigned class name.
7. **Frontend:** Receives the response, updates the local Signal state, and the UI reflects the new user immediately without a full page refresh.

---

## 4. Backend: Program.cs (Startup Pipeline)

`OGLH.WebAPI/Program.cs` is the entry point. Key segments include:

### 4.1 Configuration and Port
- **Port:** Specifically bound to `http://localhost:5052` for development.
- **Environment:** Detects `IsProduction()` to enforce stricter rules (HTTPS, real DB).

### 4.2 Logging (Serilog)
- Configured to write to Console by default.
- Enrichers pull context like `RequestId` to help debug distributed requests.

### 4.3 Validation & Serializer
- **Enums as Strings:** Uses `JsonStringEnumConverter` so roles appear as "Teacher" instead of "2".
- **Custom Error Response:** Overrides `InvalidModelStateResponseFactory` to return a standardized `ApiErrorResponse`.

### 4.4 Multi-Database Support
- **PostgreSQL:** Used if a connection string is found in configuration/env vars.
- **In-Memory:** Fallback for rapid local development if no database is configured.

### 4.5 Security (JWT & Rate Limiting)
- **JWT:** Injected via `AddJwtAuth`. Requires `JWT_KEY` in production.
- **Rate Limiting:** Global fixed-window limiter (default 100 per minute) to prevent abuse.

### 4.6 Middleware Pipeline Order
1. **Serilog:** Logs incoming request details.
2. **ErrorHandlingMiddleware:** Catches exceptions and maps them to clean JSON responses.
3. **Redirection & HSTS:** Enforces HTTPS in Production.
4. **RateLimiter & CORS:** Filters traffic.
5. **Authentication & Authorization:** Gates access to routes.
6. **Endpoints:** Maps Controllers and Health Checks (`/health`, `/health/ready`).

---

## 5. Application Layer (Services + Repository Pattern)

### 5.1 Project Structure
- **Services:** High-level logic handlers (e.g., `UserService.RegisterAsync`).
- **DTOs:** Data Transfer Objects to prevent exposing internal entities to the API.
- **Validators:** FluentValidation classes for automated incoming data checks.
- **Interfaces:** Defines contracts for Repositories and Services.

### 5.2 Business Logic Example
When a student completes a lesson quiz:
- `GamificationService` calculates earned XP based on accuracy.
- `ProgressRepository` updates the student's level and checks for new badge criteria.
- `LeaderboardRepository` moves the student up in the class rankings.

---

## 6. Domain Entities

Located in `OGLH.Domain.Entities`.

- **User:** Role, SchoolId, Username, Email, PasswordHash, XP, Streak.
- **School:** Multi-tenant root (Name, Location, Website, Contact).
- **Class:** Name, Grade, Subject, TeacherId, JoinCode.
- **Lesson/Quiz:** Academic content, questions, and AI-generated metadata.
- **Assignment:** Links a Lesson to a Class with a deadline.
- **Enrollment:** Links a Student to a Class.
- **Badge/Leaderboard:** Gamification tracking (EarnedAt, Rank, Points).
- **OfflineEvent:** Logs interactions while offline for later reconciliation.

---

## 7. Infrastructure

### 7.1 Persistence
- **AppDbContext:** Inherits from `DbContext`. Maps entities to relational tables.
- **Repositories:** Decouples the Application layer from EF Core. Includes specialized repositories like `IDashboardRepository` for complex analytical queries.

### 7.2 Auth Implementation
- **JWT Service:** Generates tokens with claims: `sub` (UserId), `email`, `role`, and `schoolId`.
- **Identity:** Custom identity logic (not standard ASP.NET Identity) to handle multi-tenant constraints.

---

## 8. Controllers

| Controller | Purpose |
|------------|---------|
| **AuthController** | Login, Registration, Password resets. |
| **SchoolController** | Admin stats, User management, School profile, CSV Exports. |
| **TeacherController** | Class creation, lesson management, assignment grading. |
| **AssignmentsController** | Handling student submissions and status tracking. |
| **GamificationController** | Leaderboards, badges, and spawning game sessions. |

---

## 9. Frontend (Angular)

### 9.1 Core Architecture
- **Standalone:** No more `NgModule`. Components stand alone.
- **Signals:** Reactive state management for high performance.
- **Interceptors:** `HttpErrorInterceptor` handles token expiration and global error toasts.

### 9.2 Key Modules
- **Game Engine (Phaser):** Powers the interactive learning games inside the lesson view.
- **Charts (Chart.js):** Displays grading curves and progress analytics in the dashboards.
- **Shared:** Reusable UI components (buttons, cards, glassmorphic layouts).

---

## 10. Configuration

### 10.1 Global Settings
- **ConnectionStrings:DefaultConnection**: PostgreSQL database URI.
- **JWT_KEY**: 32+ character signing key.
- **Cors:AllowedOrigins**: Domain whitelist.

### 10.2 Feature Flags
- **Offline Mode:** Can be toggled to disable sync polling.
- **AI Game Generation:** Settings for the AI-driven game context generation.

---

## 11. Deployment

### 11.1 Production Requirements
- **PostgreSQL 14+**
- **Node.js 18+** (for frontend build)
- **.NET 8 SDK** (for backend build)

### 11.2 Environment Variables (Production)
- `ConnectionStrings__DefaultConnection`
- `JWT_KEY`
- `ASPNETCORE_ENVIRONMENT=Production`

---

## 12. CI/CD

Implemented via `.github/workflows`:
- **Build & Test:** Automatically builds the solution and runs `dotnet test`.
- **Production Build:** Compiles tree-shaken Angular bundles and publishes the API to a runtime-optimized folder.

---

## 13. Testing

- **Backend:** XUnit/NUnit tests for Services and Repositories.
- **Frontend:** Jasmine/Karma for component unit tests.
- **Command:** `dotnet test` (Backend) / `npm test` (Frontend).

---

## 14. API Reference

Base URL: `/api/v1`

| Action | Path | Description |
|--------|------|-------------|
| Login | `/api/auth/login` | Returns JWT and User Info. |
| Dashboard Stats | `/api/school/dashboard/stats` | School-wide student/teacher counts. |
| Create Class | `/api/teacher/classes` | Creates a new class with a join code. |
| Join Class | `/api/student/classes/join` | Enrolls a student via an 8-char code. |
| Leaderboard | `/api/gamification/leaderboard/{classId}` | Retrieves ranked student list. |
| Export Report | `/api/school/reports/export` | Downloads school performance CSV. |

---

## Quick Reference: Key Files

| Item | Path |
|------|------|
| Backend Entry | `OGLH.WebAPI/Program.cs` |
| DB Configuration | `OGLH.Infrastructure/Persistence/AppDbContext.cs` |
| Frontend Environment | `frontend/src/environments/environment.ts` |
| Domain Models | `OGLH.Domain/Entities/` |
| API Controllers | `OGLH.WebAPI/Controllers/` |

This document provides a birds-eye view of OGLH to ensure consistency across the engineering team.
