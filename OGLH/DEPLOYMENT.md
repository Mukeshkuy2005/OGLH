# OGLH – Production Deployment Guide

## Environment Variables (Required in Production)

Set these via your hosting platform (Azure App Service, AWS, Docker, etc.):

| Variable | Description | Example |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string | `Host=db.example.com;Port=5432;Database=oglh;Username=oglh;Password=***;SSL Mode=Require` |
| `JWT_KEY` | JWT signing key (min 32 chars) | Use a cryptographically secure random string |
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Production` |

## Configuration

- **CORS**: Update `Cors:AllowedOrigins` in `appsettings.Production.json` with your frontend URLs.
- **AllowedHosts**: Update with your production domain(s).
- **Database**: Run migrations separately in production:
  ```bash
  dotnet ef database update --project src/Infrastructure --startup-project src/WebAPI
  ```

## Health Endpoints

- `/health` – Basic liveness
- `/health/ready` – Readiness (includes DB check when using PostgreSQL)

## Security Checklist

- [ ] JWT key set via `JWT_KEY` (never in config files)
- [ ] Connection string set via env var
- [ ] CORS configured with explicit origins
- [ ] HTTPS enforced (HSTS enabled in production)
- [ ] Swagger disabled in production (automatic when `ASPNETCORE_ENVIRONMENT=Production`)
