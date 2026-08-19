# Deployment Guide — Education Center (No GitHub Required)

This guide deploys the full-stack **British School / Education Center** project online without using GitHub.

---

## Project Analysis Summary

| Component | Technology | Version | Notes |
|-----------|-----------|---------|-------|
| **Backend API** | ASP.NET Core (C#) | **.NET 10.0** | Serves `/api/*`, JWT auth, EF Core |
| **Public Website** | Static HTML/CSS/JS | — | **Not Angular** — folder `website/` |
| **Admin Panel** | Angular | **20.3.x** (CLI 20.3.6) | folder `frontend/education-center/` |
| **Database (dev)** | SQLite | EF Core 10.0.11 | File: `educationcenter.db` |
| **Database (prod option)** | SQL Server | EF Core 10.0.11 | Supported via connection string |
| **Telegram Bot** | — | — | **Not implemented** in this project |

### Current Architecture (Single Container — Recommended)

```
https://your-domain.com/          → Public Website
https://your-domain.com/admin/    → Admin Panel
https://your-domain.com/api/      → Backend API
https://your-domain.com/health    → Health check
```

### Separate-Domain Architecture (Advanced)

```
https://website-domain.com   →  Static website (config.js → API URL)
https://admin-domain.com     →  Angular admin (config.js → API URL)
https://api-domain.com       →  Backend API only
         ↓
    SQL Server (or SQLite)
```

---

## Hosting Provider Comparison (No GitHub)

| Provider | Difficulty | Docker | SQL Server | Free Tier | No GitHub? |
|----------|-----------|--------|------------|-----------|------------|
| **Render** | ⭐ Easiest | ✅ | ❌ (use SQLite) | ✅ | ✅ via Docker Hub |
| **Railway** | ⭐⭐ Easy | ✅ | ❌ (PostgreSQL only) | Limited | ✅ `railway up` CLI |
| **Fly.io** | ⭐⭐ Medium | ✅ | ❌ | ✅ | ✅ `fly deploy` CLI |
| **Azure** | ⭐⭐⭐ Complex | ✅ | ✅ Azure SQL | Trial | ✅ Azure CLI |

### ✅ Recommended: **Render + Docker Hub** (simplest, no GitHub)

One Docker container serves website + admin + API. SQLite database on persistent disk.

For **SQL Server**, use **Azure App Service + Azure SQL Database** (see Section 8).

---

## What You Must Provide

Before deploying, prepare these values:

| Variable | Description | Example |
|----------|-------------|---------|
| `Jwt__Key` | Random secret, **min 32 characters** | `a8f3k2...your-random-string...x9z1` |
| `ConnectionStrings__DefaultConnection` | Database connection | See below |
| `Cors__AllowedOrigins__0` | Website URL (if separate domain) | `https://britishschool.tj` |
| `Cors__AllowedOrigins__1` | Admin URL (if separate domain) | `https://admin.britishschool.tj` |

### Database Connection Strings

**SQLite (simplest — Render free tier):**
```
Data Source=/data/educationcenter.db
```

**SQL Server (Azure SQL example):**
```
Server=tcp:YOUR-SERVER.database.windows.net,1433;Database=EducationCenter;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;
```

**Self-hosted SQL Server:**
```
Server=YOUR_SERVER_IP,1433;Database=EducationCenter;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;Encrypt=True
```

> ⚠️ **SQL Server migration note:** Existing EF migrations were generated for SQLite. They work automatically with SQLite. For SQL Server, see [Section 8 — SQL Server Setup](#8-sql-server-setup).

### Telegram Bot Token

**Not used** in the current codebase. No configuration needed. A placeholder exists in `.env.example` for future use.

---

## 1. Prepare the Backend

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Docker Desktop (for container deployment)

### Verify local build
```powershell
cd backend\src\EducationCenter.API
dotnet build -c Release
dotnet run --launch-profile http
# Test: http://localhost:5080/health
```

### Production configuration files
| File | Purpose |
|------|---------|
| `appsettings.json` | Base config (no secrets) |
| `appsettings.Development.json` | Local dev JWT + CORS |
| `appsettings.Production.json` | Template with placeholders |
| `.env.example` | All environment variables documented |
| `production.env.example` | Production env template |

Secrets are loaded from **environment variables**, never from source code in production.

---

## 2. Prepare the Website

The public website is **static HTML** in the `website/` folder.

### Configure API URL

Edit `website/js/config.js`:

```javascript
// Same-origin (single domain deployment):
window.APP_CONFIG = { apiUrl: '' };

// Separate API domain:
window.APP_CONFIG = { apiUrl: 'https://api.yourdomain.com' };
```

No build step required — just upload the `website/` folder (or use Docker which includes it automatically).

---

## 3. Prepare the Admin Panel

### Requirements
- Node.js 22+
- npm

### Install dependencies
```powershell
cd frontend\education-center
npm ci
```

### Configure API URL

Edit `frontend/education-center/public/config.js`:

```javascript
// Same-origin (served at /admin/ on same domain):
window.APP_CONFIG = { apiUrl: '' };

// Separate API domain:
window.APP_CONFIG = { apiUrl: 'https://api.yourdomain.com' };
```

### Production build
```powershell
cd frontend\education-center
npm run build
```

Output: `frontend/education-center/dist/education-center/browser/`

This build uses `baseHref: /admin/` — required for routing under `/admin/`.

### Copy to deploy folder (optional)
```powershell
Copy-Item -Recurse -Force `
  frontend\education-center\dist\education-center\browser\* `
  deploy\admin\
```

---

## 4. Full Production Build (Automated)

Run the build script from project root:

```powershell
# Same-origin deployment (all on one domain):
.\scripts\build-production.ps1

# Separate API domain:
.\scripts\build-production.ps1 -ApiUrl "https://api.yourdomain.com"

# Skip Docker (only build frontends):
.\scripts\build-production.ps1 -SkipDocker
```

This script:
1. Sets `config.js` in website and admin
2. Builds Angular admin panel
3. Copies admin to `deploy/admin/`
4. Builds Docker image `education-center:latest`

---

## 5. Deploy with Docker (Recommended — No GitHub)

### 5a. Test locally with Docker Compose

Create a `.env` file in project root:
```env
JWT_KEY=your-random-secret-at-least-32-characters-long
```

```powershell
docker compose up --build
```

| URL | Description |
|-----|-------------|
| http://localhost:8080/ | Website |
| http://localhost:8080/admin/ | Admin Panel |
| http://localhost:8080/api/ | API |
| http://localhost:8080/health | Health check |
| http://localhost:8080/swagger | Swagger (dev only) |

**Default login credentials** (seeded on first run):
| Role | Username | Password |
|------|----------|----------|
| Owner | `owner` | `owner123` |
| Admin | `admin` | `admin123` |
| Teacher | `ikrom` | `teacher123` |

> ⚠️ Change all default passwords immediately after first login in production!

### 5b. Deploy to Render via Docker Hub (No GitHub)

**Step 1 — Build and push Docker image:**
```powershell
# Login to Docker Hub
docker login

# Build
docker build -t YOUR_DOCKERHUB_USERNAME/education-center:latest .

# Push
docker push YOUR_DOCKERHUB_USERNAME/education-center:latest
```

**Step 2 — Create Render Web Service:**
1. Go to [render.com](https://render.com) → **New +** → **Web Service**
2. Choose **Deploy an existing image from a registry**
3. Image URL: `docker.io/YOUR_DOCKERHUB_USERNAME/education-center:latest`
4. Plan: Free
5. Add environment variables (see table below)
6. Add **Disk**: mount path `/data`, size 1 GB
7. Health Check Path: `/health`
8. Click **Deploy**

**Step 3 — Environment variables on Render:**

| Key | Value |
|-----|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | `Data Source=/data/educationcenter.db` |
| `WEBROOT_PATH` | `/data/wwwroot` |
| `WEBSITE_ROOT` | `/app/website` |
| `ADMIN_ROOT` | `/app/admin` |
| `Jwt__Key` | *(your random 32+ char secret)* |
| `Jwt__Issuer` | `EducationCenter` |
| `Jwt__Audience` | `EducationCenter` |
| `Seed__ResetDatabase` | `false` |

**Step 4 — Test:**
```
https://YOUR-RENDER-URL.onrender.com/health
https://YOUR-RENDER-URL.onrender.com/admin/
https://YOUR-RENDER-URL.onrender.com/
```

### 5c. Deploy to Railway (No GitHub)

```powershell
# Install Railway CLI
npm install -g @railway/cli

# Login
railway login

# Deploy from project root
railway init
railway up
```

Set the same environment variables in the Railway dashboard.

---

## 6. Deploy Website & Admin on Separate Domains

If you want three separate URLs:

### Option A — API only in Docker, frontends as static sites

1. Deploy API to Render/Railway (Docker) **without** `WEBSITE_ROOT` and `ADMIN_ROOT`
2. Set CORS origins to your frontend domains
3. Deploy website to **Cloudflare Pages** or **Netlify** (direct upload, no GitHub):

**Cloudflare Pages (Wrangler CLI):**
```powershell
npm install -g wrangler
# Set API URL first:
# Edit website/js/config.js → apiUrl: 'https://api.yourdomain.com'
wrangler pages deploy website --project-name=british-school-website
```

**Netlify CLI:**
```powershell
npm install -g netlify-cli
netlify deploy --prod --dir=website
```

4. Deploy admin panel similarly:
```powershell
# Set API URL in frontend/education-center/public/config.js first
cd frontend\education-center
npm run build
netlify deploy --prod --dir=dist/education-center/browser
```

### Option B — All on one domain (simplest)

Use the single Docker container. Point your domain to Render/Railway URL.
No separate frontend deployment needed.

---

## 7. Configure CORS

CORS is required when website/admin are on **different domains** than the API.

Set environment variables:
```
Cors__AllowedOrigins__0=https://your-website-domain.com
Cors__AllowedOrigins__1=https://your-admin-domain.com
```

For **same-origin** deployment (single domain), CORS is not needed — leave `Cors__AllowedOrigins` empty.

---

## 8. SQL Server Setup

> ⚠️ Existing EF Core migrations were created for **SQLite**. They run automatically on SQLite.
> For SQL Server, you must bootstrap the schema once.

### Step 1 — Create SQL Server database

**Azure SQL Database (recommended for production):**
1. Azure Portal → Create **SQL Database**
2. Note: Server name, Database name, Admin login, Password
3. Allow Azure services / your IP in firewall rules

### Step 2 — Set connection string

```
ConnectionStrings__DefaultConnection=Server=tcp:YOUR-SERVER.database.windows.net,1433;Database=EducationCenter;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;
```

### Step 3 — Bootstrap SQL Server schema

From your dev machine (one-time):

```powershell
cd backend\src\EducationCenter.API

# Temporarily set SQL Server connection
$env:ConnectionStrings__DefaultConnection = "Server=...;Database=EducationCenter;..."

# Generate and apply SQL Server migrations
dotnet ef migrations add SqlServerInitial `
  --project ..\EducationCenter.Infrastructure `
  --context ApplicationDbContext

dotnet ef database update `
  --project ..\EducationCenter.Infrastructure
```

> Alternatively, run `dotnet ef migrations script` to generate a `.sql` file and execute it in SQL Server Management Studio.

### Step 4 — Deploy API with SQL Server connection string

Set `ConnectionStrings__DefaultConnection` to your SQL Server string in the hosting dashboard.

---

## 9. Testing Checklist

### API
```powershell
# Health check
curl https://YOUR-API-URL/health

# Login
curl -X POST https://YOUR-API-URL/api/auth/login `
  -H "Content-Type: application/json" `
  -d '{"username":"owner","password":"owner123"}'

# Public site data
curl "https://YOUR-API-URL/api/public/site?lang=tg"
```

### Website
- [ ] Homepage loads
- [ ] Courses, teachers, contact sections load from API
- [ ] Contact form submits successfully
- [ ] Language switcher works (TG/RU/EN)
- [ ] Mobile menu opens/closes

### Admin Panel
- [ ] Login page loads at `/admin/`
- [ ] Login with owner/admin credentials works
- [ ] Dashboard loads after login
- [ ] Browser refresh on any admin route works (SPA routing)
- [ ] API calls succeed (check browser Network tab)

---

## 10. Production Build Commands Reference

```powershell
# Backend only
cd backend\src\EducationCenter.API
dotnet publish -c Release -o ./publish

# Admin panel only
cd frontend\education-center
npm ci
npm run build

# Full production build + Docker
.\scripts\build-production.ps1

# Docker compose (local production test)
docker compose up --build

# Push to Docker Hub (for Render deploy without GitHub)
docker build -t YOUR_USER/education-center:latest .
docker push YOUR_USER/education-center:latest
```

---

## 11. Environment Variables Reference

| Variable | Required | Description |
|----------|----------|-------------|
| `PORT` | Auto | HTTP port (set by host, default 8080) |
| `ASPNETCORE_ENVIRONMENT` | Yes | `Production` |
| `ConnectionStrings__DefaultConnection` | Yes | SQLite or SQL Server connection string |
| `Jwt__Key` | **Yes (prod)** | JWT signing secret, min 32 chars |
| `Jwt__Issuer` | No | Default: `EducationCenter` |
| `Jwt__Audience` | No | Default: `EducationCenter` |
| `Cors__AllowedOrigins__0` | If split domains | Website origin URL |
| `Cors__AllowedOrigins__1` | If split domains | Admin origin URL |
| `WEBSITE_ROOT` | If serving website | Path to website folder |
| `ADMIN_ROOT` | If serving admin | Path to admin build folder |
| `WEBROOT_PATH` | Yes | Uploads directory (persistent disk) |
| `Seed__ResetDatabase` | No | `false` in production (never `true`!) |

---

## 12. Files Changed / Created

### Modified
| File | Change |
|------|--------|
| `backend/src/EducationCenter.Infrastructure/DependencyInjection.cs` | SQL Server support, JWT validation |
| `backend/src/EducationCenter.Infrastructure/EducationCenter.Infrastructure.csproj` | Added SqlServer package |
| `backend/src/EducationCenter.Infrastructure/Services/AuthService.cs` | Removed hardcoded JWT fallback |
| `backend/src/EducationCenter.API/Program.cs` | CORS from config, improved `/health` |
| `backend/src/EducationCenter.API/appsettings.json` | Removed secrets |
| `backend/src/EducationCenter.API/appsettings.Development.json` | Dev JWT + CORS |
| `frontend/education-center/src/app/core/config/api-config.ts` | Reads `window.APP_CONFIG.apiUrl` |
| `frontend/education-center/src/index.html` | Loads `config.js` |
| `website/js/main.js` | Reads `window.APP_CONFIG.apiUrl` |
| `website/index.html` | Loads `config.js` |
| `Dockerfile` | Multi-stage: builds Angular admin inside Docker |
| `render.yaml` | Updated env vars, health check |

### Created
| File | Purpose |
|------|---------|
| `DEPLOYMENT.md` | This guide |
| `.env.example` | All env vars with placeholders |
| `production.env.example` | Production env template |
| `docker-compose.yml` | Local production testing |
| `.dockerignore` | Faster Docker builds |
| `backend/.../DatabaseProviderExtensions.cs` | SQLite/SQL Server auto-detection |
| `backend/.../appsettings.Production.json` | Production template |
| `website/js/config.js` | Runtime API URL for website |
| `frontend/.../public/config.js` | Runtime API URL for admin |
| `scripts/build-production.ps1` | Automated production build |

---

## 13. Final Architecture

### Single Domain (Recommended)
```
https://your-app.onrender.com/
├── /              → Website (static HTML)
├── /admin/        → Admin Panel (Angular 20.3)
├── /api/          → ASP.NET Core 10 API
├── /health        → Health check
└── /data/         → SQLite DB + uploads (persistent disk)
```

### Three Domains (Advanced)
```
https://website.com  ──config.js──→  https://api.com  ←──config.js──  https://admin.com
                                           ↓
                                      SQL Server
```

---

*Last updated: August 2026*
