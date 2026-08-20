# ── Build ASP.NET Core API ──
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /src
COPY backend/ ./backend/
COPY website/ ./website/
COPY deploy/admin/ ./admin/
WORKDIR /src/backend/src/EducationCenter.API
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

# ── Production runtime ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN mkdir -p /data/wwwroot/uploads/teachers /app/seed

COPY --from=api-build /app/publish .
COPY deploy/seed/educationcenter.db /app/seed/educationcenter.db
COPY website/ ./website
COPY deploy/admin/ ./admin

ENV ASPNETCORE_ENVIRONMENT=Production
ENV WEBSITE_ROOT=/app/website
ENV ADMIN_ROOT=/app/admin
ENV WEBROOT_PATH=/data/wwwroot
ENV ConnectionStrings__DefaultConnection="Data Source=/data/educationcenter.db"
ENV Jwt__Key=EducationCenterRenderProductionKey2026ChangeMeInDashboard!
ENV Jwt__Issuer=EducationCenter
ENV Jwt__Audience=EducationCenter

EXPOSE 8080
ENTRYPOINT ["dotnet", "EducationCenter.API.dll"]
