FROM node:22-alpine AS admin-build
WORKDIR /admin
COPY frontend/education-center/package*.json ./
RUN npm ci
COPY frontend/education-center/ ./
RUN npm run build -- --base-href=/admin/

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /src

COPY backend/ ./backend/
COPY website/ ./website/

WORKDIR /src/backend/src/EducationCenter.API
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=api-build /app/publish .
COPY --from=api-build /src/website ./website
COPY --from=admin-build /admin/dist/education-center/browser ./admin

ENV ASPNETCORE_ENVIRONMENT=Production
ENV WEBSITE_ROOT=/app/website
ENV ADMIN_ROOT=/app/admin
ENV WEBROOT_PATH=/data/wwwroot

EXPOSE 8080
ENTRYPOINT ["dotnet", "EducationCenter.API.dll"]
