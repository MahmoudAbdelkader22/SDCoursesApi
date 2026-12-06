# SDCoursesApi — ASP.NET Core Web API

An ASP.NET Core Web API (.NET 10) for managing Software Development (SD) courses and departments using **Entity Framework Core (Code First)**, **SQL Server**, **Swagger**, and **Postman** documentation.

## Features

### Task 01 — Courses Management (`/api/Courses`)
- `GET /api/Courses` — Returns `200 OK` with all courses, or `404 Not Found` if empty.
- `GET /api/Courses/{id:int}` — Returns `200 OK` with a course by ID, or `404 Not Found`.
- `GET /api/Courses/{name}` — Returns `200 OK` with a course by name, or `404 Not Found`.
- `POST /api/Courses` — Creates a new course (`201 Created` or `400 Bad Request`).
- `PUT /api/Courses/{id}` — Updates an existing course (`204 No Content`, `400 Bad Request`, or `404 Not Found`).
- `DELETE /api/Courses/{id}` — Deletes a course and returns `200 OK` with the remaining list, or `404 Not Found`.

### Task 02 — Departments & Serialization (`/api/Departments`)
- One-to-Many relationship between `Department (stID, Name)` and `Course`.
- `POST /api/Departments` — Creates a new department.
- `GET /api/Departments/serialization` — Returns department name and number of courses using **custom `JsonSerializerOptions` and `JsonConverter`**.
- `GET /api/Departments/dto` — Returns department name and number of courses using **`DepartmentCoursesDto`**.

## Getting Started

1. **Navigate to the project folder:**
   ```powershell
   cd SDCoursesApi
   ```

2. **Apply EF Core Migrations:**
   ```powershell
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

3. **Run the API:**
   ```powershell
   dotnet run
   ```

4. **Test & Explore:**
   - **Swagger UI:** Open `/swagger` in your browser.
   - **Postman:** Import `SDCoursesApi/SDCoursesApi.postman_collection.json` into Postman.

