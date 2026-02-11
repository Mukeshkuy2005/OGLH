## Copilot / AI agent instructions — frontend (Angular)

Short: This is an Angular 19 single-page application organized by feature modules. Aim for small, local changes; reference bootstrapping, routing, and core interceptors before touching API calls or auth flows.

Quick commands
- Start dev server: `npm start` (runs `ng serve`) — opens http://localhost:4200
- Run unit tests: `npm test` (Karma)
- Build production: `npm run build` (uses Angular CLI build)

High-level architecture
- Angular v19, bootstrapped with `bootstrapApplication(AppComponent, appConfig)` (see `src/main.ts` and `src/app/app.config.ts`).
- Routing uses a central `appRoutes` (in `src/app/app-routing.module.ts`) which lazy-loads feature routing modules (e.g. `features/public` and `features/school`). Feature modules export route constants like `PUBLIC_ROUTES` / `SCHOOL_ROUTES`.
- Feature-first layout under `src/app/features/<feature>/...` (each feature has its own routing module). Keep feature-local components and tests inside their folder.
- Core utilities live in `src/app/core/` — common services, interceptors, guards. Example files: `core/auth/token.interceptor.ts`, `core/api/http-error.interceptor.ts`, `core/auth/auth.service.ts`, `core/api/api.service.ts`.

Important conventions & patterns (do not assume standard defaults)
- Styling: project-wide SCSS (`angular.json` sets component style to `scss`). Use the existing style patterns in `src/styles.scss` and component `.scss` files.
- Assets: static assets are served from the `public/` folder (configured in `angular.json`). i18n JSON files live in `src/assets/i18n/*.json` (e.g. `en.json`, `fr.json`).
- Translation: app uses `@ngx-translate/*` loaders — follow existing translate keys and shape.
- Auth token: `AuthService` reads/writes token to `localStorage` (see `src/app/core/auth/auth.service.ts`); HTTP requests are decorated by `tokenInterceptor` and error handling via `httpErrorInterceptor` configured in `appConfig` via `provideHttpClient(withInterceptors([...]))`.
- Lazy-loading: Add routes by creating the feature routing module and exporting a route constant, then update `app-routing.module.ts` to lazy-load it. Example pattern used in repo:

```ts
// app-routing.module.ts
export const appRoutes: Routes = [
  { path: 'school', loadChildren: () => import('./features/school/school-routing.module').then(m => m.SCHOOL_ROUTES) }
];
```

Testing and CI cues
- Unit tests use Karma/Jasmine. Test files sit beside sources as `*.spec.ts`.
- There is no lint script in package.json; avoid introducing global lint changes without CI context.

Dependencies & integrations worth noting
- Phaser is included for mini-games (`phaser` dependency) under `src/app/features/gamification/mini-games` — be careful when changing canvas/game lifecycle code.
- Charting uses `chart.js` and `@types/chart.js`.
- Do not change dependency versions in `package.json` unless asked — prefer small PRs that pin minimal upgrades.

Files to inspect before making changes
- `package.json`, `angular.json`, `src/main.ts`, `src/app/app.config.ts`, `src/app/app-routing.module.ts`
- `src/app/core/` for auth, interceptors, guards
- `src/app/features/` for feature-specific patterns and lazy-loading
- `public/` and `src/assets/i18n/` for static assets and translations

Style for changes by an AI
- Prefer minimal, isolated edits with tests. If you change behavior across modules, add or update tests in the same commit.
- Avoid reformatting unrelated files. Keep to existing SCSS and TypeScript styles.
- When adding routes, mirror existing lazy-load patterns (exported route constants) instead of altering `bootstrapApplication` or `appConfig`.

Gotchas / discovered issues
- `src/environments/environment.ts` is empty; do not assume populated environment variables — check both dev/prod before wiring feature flags.

Questions to ask the maintainers (if uncertain)
- Is there a CI pipeline that enforces additional linting or code style? (none visible in package.json)
- Are runtime environment variables supplied externally during deployment? If so, where are they documented?

If anything here is unclear or you'd like more examples (route patterns, interceptor tests, or a sample PR), tell me which area to expand and I'll update this file.
