# Project K - Enterprise Management System

## Overview
Project K is a comprehensive enterprise management system built with .NET 8.0 that provides APIs for managing employees, departments, and projects.

## Features
- **Employee Management**: Create, read, update, and delete employee records
- **Department Management**: Manage organizational departments
- **Project Management**: Track and manage projects with status, budget, and team information

## Technology Stack
- .NET 8.0
- ASP.NET Core Web API
- Swagger/OpenAPI for API documentation
- In-Memory data storage (ready for database integration)

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code

### Running the Application

1. Navigate to the project directory:
```bash
cd project_k
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run the application:
```bash
dotnet run
```

4. Access the API:
- Swagger UI: `http://localhost:5000/swagger`
- API Base URL: `http://localhost:5000/api`

## API Endpoints

### Employee Management
- `GET /api/employee` - Get all employees
- `GET /api/employee/{id}` - Get employee by ID
- `POST /api/employee` - Create new employee
- `PUT /api/employee/{id}` - Update employee
- `DELETE /api/employee/{id}` - Delete employee

### Department Management
- `GET /api/department` - Get all departments
- `GET /api/department/{id}` - Get department by ID
- `POST /api/department` - Create new department
- `PUT /api/department/{id}` - Update department
- `DELETE /api/department/{id}` - Delete department

### Project Management
- `GET /api/project` - Get all projects
- `GET /api/project/{id}` - Get project by ID
- `POST /api/project` - Create new project
- `PUT /api/project/{id}` - Update project
- `DELETE /api/project/{id}` - Delete project

## CORS Configuration
The API is configured to allow requests from Angular applications running on `http://localhost:4200`.

## Data Storage
Currently using in-memory storage for demonstration purposes. The repository pattern is implemented to allow easy migration to a database in the future.

## Project Structure
```
project_k/
├── Controllers/          # API Controllers
├── Models/
│   └── DTOs/            # Data Transfer Objects
├── Services/            # Business logic layer
│   └── Interfaces/      # Service interfaces
├── Repositories/        # Data access layer
│   ├── Interfaces/      # Repository interfaces
│   └── InMemory/        # In-memory implementations
├── Exceptions/          # Custom exception classes
├── Utils/               # Utility classes
├── Program.cs           # Application entry point
├── appsettings.json     # Configuration
└── project_k.csproj     # Project file
```

## Development Notes
- All DTOs include validation attributes
- Controllers implement proper HTTP status codes
- Services contain business logic validation
- Repository pattern allows for easy database integration
- Swagger documentation available for all endpoints

## Future Enhancements
- Database integration (SQL Server/PostgreSQL)
- Authentication and authorization
- Logging and monitoring
- Unit and integration tests
- Docker containerization