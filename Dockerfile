# ── Stage 1: Build Angular Admin Panel ──
FROM node:22-alpine AS admin-build
WORKDIR /src
COPY frontend/education-center/package*.json ./
RUN npm ci
COPY frontend/education-center/ ./
RUN npm run build

# ── Stage 2: Build ASP.NET Core API ──
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /src
COPY backend/ ./backend/
WORKDIR /src/backend/src/EducationCenter.API
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

# ── Stage 3: Production runtime ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=api-build /app/publish .
COPY website/ ./website
COPY --from=admin-build /src/dist/education-center/browser ./admin

ENV ASPNETCORE_ENVIRONMENT=Production
ENV WEBSITE_ROOT=/app/website
ENV ADMIN_ROOT=/app/admin
ENV WEBROOT_PATH=/data/wwwroot

EXPOSE 8080
ENTRYPOINT ["dotnet", "EducationCenter.API.dll"]
