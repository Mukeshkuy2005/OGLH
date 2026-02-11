# School Role – Readiness Analysis

**Project:** OGLH (Online Gamified Learning)  
**Scope:** School admin role – backend, frontend, and software engineering perspective.

---

## Executive summary

**Verdict: The school role is not production-ready.**  
Dashboard and manage-classes are partially wired to the backend; user management, analytics, and settings are either in-memory stubs or placeholders. Security and multi-tenancy for School users need backend changes.

---

## 1. Software engineering view

### 1.1 Architecture & consistency

| Area | Status | Notes |
|------|--------|--------|
| **School layout** | ❌ Missing | `SchoolComponent` is only `<router-outlet></router-outlet>`. No shared shell (sidebar/nav, header, footer). |
| **Nav duplication** | ❌ Inconsistent | Each school page (dashboard, user-management, manage-classes) embeds its own nav. Duplicated markup, styling, and behavior; `routerLinkActive` differs by page. |
| **Single layout** | ✅ Recommended | Move one nav/sidebar into `SchoolComponent` and keep one `<router-outlet>` for children, like Teacher/Student layouts. |

### 1.2 Role-based access

- **Auth guard:** Correctly restricts `/school/*` to authenticated users and redirects by role using `auth_service.getUserRole()`.
- **Backend:** `SchoolController` is `[Authorize(Roles = "Admin,Teacher,School")]`. Consider restricting to `"School"` (and optionally `"Admin"`) so teachers cannot call school-only endpoints.

### 1.3 Multi-tenancy & security (backend)

- **Issue:** `SchoolController.GetDashboardStats` and `GetTopStudents` use `schoolId` from query or fallback to **first school in DB**. They do **not** use the current user’s `SchoolId` from JWT/DB.
- **Risk:** A School user could pass `?schoolId=<other_school>` and see another school’s data if the backend does not enforce scope.
- **Fix:** For role `School`, resolve `schoolId` from the current user (e.g. `currentUser.SchoolId`). Allow optional `schoolId` only for `Admin`. Same for `GetPendingSyncs` / `TriggerSync` when implemented.

### 1.4 Registration & School entity

- Backend supports `Role.School` and `UserRegisterDto.SchoolId`.
- If a user registers as School, they must be associated with an existing `School` (e.g. created by Admin). Frontend registration flow does not expose school selection for School role; consider adding it or a separate “create school + admin” flow.

---

## 2. Backend developer view

### 2.1 What works

- **Dashboard:**  
  - `GET api/School/dashboard/stats`  
  - `GET api/School/dashboard/top-students`  
  Implemented and used by the frontend (ensure base URL matches: `api/School` vs `api/school` depending on host config).
- **Classes:**  
  - `GET api/classes` – School role gets classes for `currentUser.SchoolId`.  
  - `DELETE api/classes/{id}` – School can delete classes for their school.
- **Sync:**  
  - `GET api/School/sync/pending` and `POST api/School/sync/trigger` exist but return stub data (empty list / “Sync triggered”). Acceptable for MVP; implement when offline sync is built.

### 2.2 Gaps and required changes

| Item | Priority | Change |
|------|----------|--------|
| **School scoping** | High | In `SchoolController`, for role `School`, ignore query `schoolId` and use `currentUser.SchoolId` from DB (from JWT user id). Return 403 if user has no `SchoolId`. |
| **Users for school** | High | Add endpoint(s) for School to list/manage users for **their school only** (e.g. `GET /api/school/users`, filter by `SchoolId`). Today only `Admin` has `GET /api/admin/users` (all users). |
| **Create class as School** | Medium | Currently `POST api/classes` is `[Authorize(Roles = "Teacher,Admin")]`. If School should create classes, add `School` to the attribute and implement logic (e.g. School provides `teacherId` + `schoolId` = their school). |
| **JWT / SchoolId** | Medium | Ensure login/register response and (if needed) JWT claims expose `SchoolId` for School users so frontend can send it or backend can resolve it consistently. |

### 2.3 API contract details

- **Dashboard stats:** Backend returns `totalStudents`, `totalTeachers`, `totalClasses`, `pendingSyncs` (camelCase). Frontend `DashboardService` expects the same; no change needed if already camelCase.
- **Top students:** Backend returns array of `{ id, name, className, score }`. Matches frontend.
- **Classes list:** Frontend calls `GET api/classes` (no query). Backend uses `currentUser.SchoolId` for School; no change if user’s `SchoolId` is set.

---

## 3. Frontend developer view

### 3.1 What works

- **Dashboard:** Uses `DashboardService` (HTTP) for stats, top students, pending syncs, and sync trigger. Layout and nav are self-contained in the dashboard component.
- **Manage classes:** List and delete use `ClassesService` and backend `api/classes`. List/delete are functional for School users whose backend user has `SchoolId` set.
- **Routing:** `school-routing.module.ts` defines dashboard, user-management, manage-classes, analytics-reports, settings. No 404 observed for these routes.
- **Auth:** Login/register and role-based redirect work; School user lands on `/school/dashboard` when accessing `/school/*`.

### 3.2 Gaps and required changes

| Item | Priority | Change |
|------|----------|--------|
| **School layout** | High | Add a single school layout in `SchoolComponent`: sidebar or top nav (Dashboard, User Management, Manage Classes, Analytics, Settings), logout, and `<router-outlet>`. Remove duplicate nav from dashboard, user-management, manage-classes (and any other child that has its own nav). |
| **User management** | High | Replace in-memory `UserService` (signals + hardcoded list) with HTTP calls to new school-scoped user API (e.g. `GET/POST/PATCH/DELETE /api/school/users`). Add loading and error handling. |
| **Add/Edit class form** | High | `ClassFormComponent` only shows an alert and navigates; it does not call the API. Either wire it to `POST api/classes` (if backend allows School to create) or to an admin/school endpoint that creates a class and assigns a teacher. Pass `schoolId` from auth/school context. |
| **Analytics / reports** | Medium | `ReportsService` returns hardcoded data; no HTTP. Replace with calls to backend (e.g. `GET /api/school/analytics` or reuse dashboard stats) and use real data in `ReportsDashboardComponent` and `PerformanceChartComponent`. |
| **Settings** | Low | Settings is a placeholder (“settings works!”). Add at least school profile or preferences and wire to backend when available. |
| **Dashboard schoolId** | Medium | When backend is fixed to scope by `currentUser.SchoolId`, frontend can stay as-is (no query param). If backend expects `schoolId` for some endpoints, get it from auth (e.g. from JWT or a “me” API) and pass it in query or body. |
| **Design system** | Low | Apply the same design system (e.g. `styles.scss` variables, typography) to school layout and pages for consistency with the rest of the app. |
| **RemixIcon** | Low | Templates use `ri-*` (RemixIcon). Ensure the icon library is loaded (e.g. in `index.html` or Angular config); otherwise icons will not show. |

### 3.3 Minor / UX

- Manage-classes list: “Teachers” and “Students” in the quick stats are hardcoded (e.g. 10 and 235). Derive from API or remove until real data exists.
- Pagination in manage-classes is static (Prev, 1, 2, 3, Next). Hook it to actual list length and page size when list is large.
- User list pagination uses `[].constructor(totalPages())`; consider a simple range (e.g. `*ngFor="let p of [].constructor(totalPages()); let i = index"`) or a small helper for clarity and AOT compatibility.

---

## 4. Checklist summary

| # | Area | Action |
|---|------|--------|
| 1 | Backend | Scope SchoolController by current user’s `SchoolId` for School role; allow optional `schoolId` only for Admin. |
| 2 | Backend | Add school-scoped user API (list/create/update/delete users for that school). |
| 3 | Backend | Decide if School can create classes; if yes, add School to CreateClass and document request body (e.g. teacherId, schoolId). |
| 4 | Frontend | Add single school layout (nav + outlet) in `SchoolComponent`; remove duplicate nav from child pages. |
| 5 | Frontend | Replace in-memory UserService with HTTP calls to school user API. |
| 6 | Frontend | Wire ClassFormComponent to create/update class API and school/teacher context. |
| 7 | Frontend | Replace ReportsService stub with real API and use in analytics/reports. |
| 8 | Both | Ensure School user has `SchoolId` at registration/login and that it is used consistently (backend + frontend). |

---

## 5. Conclusion

The school role is **not ready** for production as-is. The main gaps are:

1. **Backend:** No school-scoped user API; dashboard (and sync) not strictly scoped to the current School user’s `SchoolId`.
2. **Frontend:** User management is in-memory; class form does not call the API; analytics/reports are stub data; no shared school layout and duplicate navs.

Implementing the checklist above (in order of priority) will align the school role with the rest of the app and make it production-ready from both a software-engineering and a frontend/backend perspective.
