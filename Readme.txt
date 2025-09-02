# NotesLite (MAUI + ASP.NET Core + MariaDB in Docker)

## Run backend
docker compose up -d
# API httplocalhost8080swagger

## Run app
- Open NotesLite.sln in Visual Studio
- Start the MAUI app (WindowsAndroid)
- The app uses BASE_URL = httplocalhost8080

## Tech
- MAUI (MVVM, 2+ pages, addeditdelete)
- ASP.NET Core Web API
- EF Core + Pomelo MySQLMariaDB
- MariaDB in Docker
- Docker Compose for API + DB

## Dev notes
- In Docker, schema is created via `EnsureCreated()` on startup.
- Locally, use migrations
  - Add migration `Add-Migration InitialCreate`
  - Update DB `Update-Database`
