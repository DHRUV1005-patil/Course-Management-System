# Course Management System (ASP.NET Core MVC) - Demo

## What this is
A minimal ASP.NET Core MVC demo project for managing courses and student enrollments. It uses in-memory services (no database) so it's easy to run and experiment with.

## Run locally
Requirements: .NET 7 SDK or later.

1. Unzip the project.
2. Open a terminal in `CourseManagement` folder.
3. Run:
   ```
   dotnet restore
   dotnet run
   ```
4. Open `http://localhost:5000` or the URL shown in console.

## Notes
- Data is stored in-memory and resets when app restarts.
- Enrollments are linked to courses by CourseId.
- To add persistence, replace services with EF Core + a database.
