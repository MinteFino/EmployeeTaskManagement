# Employee Task Management System

An employee task management web application built with C#, ASP.NET Core MVC, Entity Framework Core, and SQL Server. The application allows administrators to manage employees and assign tasks, while employees can view and track their assigned tasks.

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Bootstrap
- xUnit
- Git and GitHub
- GitHub Actions

## Features

### Admin Features
- Secure administrator login.
- Create and manage employee accounts.
- Automatically assign Employee roles and link employee accounts.
- Create, edit, view, and delete tasks.
- Assign tasks to employees.
- View dashboard statistics.
- Search, filter, and sort tasks.
- Prevent deletion of employees who have assigned tasks.

### Employee Features
- Secure employee login.
- View assigned tasks.
- View task details.
- Track task completion.
- Search, filter, and sort assigned tasks.
- Employees can only access their own tasks.

### Security
- Authentication using ASP.NET Core Identity.
- Role-based authorization for Admin and Employee.
- Task ownership validation.
- Protection against unauthorized access to employee records and tasks.

### Testing and CI
- Unit tests using xUnit.
- Entity Framework Core InMemory database for testing.
- GitHub Actions workflow for automated building and testing.

## Database

The application uses SQL Server and Entity Framework Core.

Main entities:
- **Employee:** Stores employee information and links to an Identity account.
- **EmployeeTask:** Stores task information and its assigned employee.
- **IdentityUser:** Manages user login and authentication.
- **IdentityRole:** Manages Admin and Employee roles.

## Getting Started

1. Clone the repository.
2. Open the solution in Visual Studio 2022.
3. Configure your SQL Server connection string in your local `appsettings.json`.
4. Apply Entity Framework Core migrations:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

6. Log in using an administrator account or an employee account created by the administrator.

## Testing

Run the automated tests using:

```bash
dotnet test
```

## Future Improvements

- Require employees to change temporary passwords on first login.
- Add email notifications for assigned tasks.
- Improve deployment and production configuration.
