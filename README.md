# FRM - .NET Web Application

A multi-project .NET 10 solution for the FRM web application using ASP.NET Core MVC architecture.

## Project Structure

```
FRM/
├── src/
│   ├── FRM.Web/              # ASP.NET Core MVC web application
│   ├── FRM.Business/         # Business logic layer
│   ├── FRM.Data/             # Data access layer
│   └── FRM.Models/           # Shared domain models and entities
├── FRM.slnx                  # Solution file
├── global.json               # .NET SDK version configuration
└── README.md
```

## Project Details

### FRM.Web
- **Framework**: ASP.NET Core MVC (net10.0)
- **Purpose**: Main web application with views, controllers, and UI logic
- **Startup**: Configured as the startup project

### FRM.Business
- **Framework**: Class Library (net10.0)
- **Purpose**: Business logic layer containing services and business rules
- **Dependencies**: References FRM.Models and FRM.Data

### FRM.Data
- **Framework**: Class Library (net10.0)
- **Purpose**: Data access layer with repository patterns
- **Dependencies**: References FRM.Models

### FRM.Models
- **Framework**: Class Library (net10.0)
- **Purpose**: Shared domain models, entities, and DTOs
- **Dependencies**: No dependencies on other projects

## Prerequisites

- **.NET SDK 10.0.0** or later
- **Visual Studio Code** or **Visual Studio**
- **PowerShell** 5.1 or later

## Getting Started

### Restore Dependencies
```powershell
cd C:\Code\FRM
dotnet restore
```

### Build the Solution
```powershell
dotnet build FRM.slnx
```

### Run Tests (when added)
```powershell
dotnet test FRM.slnx
```

### Run the Web Application
```powershell
cd src/FRM.Web
dotnet run
```

The application will be available at `https://localhost:5001` (or `http://localhost:5000`).

## Development Workflow

1. **Update Models**: Modify domain models in `FRM.Models`
2. **Implement Business Logic**: Add services in `FRM.Business`
3. **Implement Data Access**: Add repository logic in `FRM.Data`
4. **Create UI**: Add controllers and views in `FRM.Web`

## Adding NuGet Packages

To add a package to a specific project:
```powershell
cd src/FRM.Web
dotnet add package PackageName
```

## Project References

The project reference hierarchy is:
- FRM.Web → references FRM.Business, FRM.Models
- FRM.Business → references FRM.Data, FRM.Models
- FRM.Data → references FRM.Models
- FRM.Models → no dependencies

This creates a clean layered architecture with dependency flow from UI → Business → Data → Models.

## Configuration

The solution is configured to use .NET 10.0 as specified in `global.json`. This ensures all developers and CI/CD systems use the same SDK version.

## Next Steps

1. Install Entity Framework Core if planning to use MSSQL/other databases
2. Configure appsettings.json for your environment
3. Set up authentication/authorization if needed
4. Create database migrations if using Entity Framework Core
5. Implement your business requirements

For more information on ASP.NET Core, visit: https://docs.microsoft.com/aspnet/core/
