FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/ ./backend/
COPY website/ ./website/

WORKDIR /src/backend/src/EducationCenter.API
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
COPY --from=build /src/website ./website

ENV ASPNETCORE_ENVIRONMENT=Production
ENV WEBSITE_ROOT=/app/website

EXPOSE 8080
ENTRYPOINT ["dotnet", "EducationCenter.API.dll"]
