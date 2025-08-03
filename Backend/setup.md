# Backend Setup Guide

## Prerequisites
- .NET Core 8 SDK
- SQL Server (LocalDB, Express, or Developer Edition)
- Visual Studio 2022 or Visual Studio Code

## Installation Steps

1. Navigate to the backend directory:
```bash
cd Backend
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Update the connection string in `HRMS.API/appsettings.json` if needed:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HRMSDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

4. Create and apply database migrations:
```bash
cd HRMS.API
dotnet ef migrations add InitialCreate
dotnet ef database update
```

5. Run the application:
```bash
dotnet run
```

The API will be available at `https://localhost:7001` and Swagger documentation at `https://localhost:7001/swagger`.

## Database Setup

The application uses Entity Framework Core with Code First approach. The database will be created automatically when you run the migrations.

### Seed Data

The application includes seed data for:
- Default roles (Admin, HR, Employee)
- Sample departments
- Sample leave types
- Demo user accounts

## Default Users

The following demo accounts are created automatically:

- **Admin**: admin@hrms.com / Admin123!
- **HR Manager**: hr@hrms.com / HR123!
- **Employee**: employee@hrms.com / Employee123!

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `GET /api/auth/me` - Get current user

### Employees
- `GET /api/employees` - Get all employees
- `POST /api/employees` - Create employee
- `GET /api/employees/{id}` - Get employee by ID
- `PUT /api/employees/{id}` - Update employee
- `DELETE /api/employees/{id}` - Delete employee

### Leaves
- `GET /api/leaves` - Get all leaves
- `POST /api/leaves` - Create leave request
- `PUT /api/leaves/{id}/status` - Update leave status

### Attendance
- `POST /api/attendance/clock-in` - Clock in
- `POST /api/attendance/clock-out` - Clock out
- `GET /api/attendance` - Get attendance records

### Payroll
- `GET /api/payroll` - Get all payrolls
- `POST /api/payroll/generate` - Generate payroll
- `GET /api/payroll/{id}/payslip` - Download payslip

## Security

- JWT-based authentication
- Role-based authorization
- Password hashing with ASP.NET Identity
- CORS configured for frontend

## Project Structure

```
HRMS.API/
├── Controllers/         # API controllers
├── Models/             # Entity models
├── DTOs/               # Data transfer objects
├── Services/           # Business logic services
├── Repositories/       # Data access layer
├── Data/               # Database context
└── Helpers/            # Utility classes
``` 