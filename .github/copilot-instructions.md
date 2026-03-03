<!-- FRM .NET Solution Development Guidelines -->

## Project Overview

FRM is a multi-project .NET 10 solution using ASP.NET Core MVC architecture with a layered design:
- **FRM.Web**: ASP.NET Core MVC web application (presentation layer)
- **FRM.Business**: Business logic and services layer
- **FRM.Data**: Data access layer with repositories
- **FRM.Models**: Shared domain models and entities

## Quick Commands

### Build the solution
```powershell
cd C:\Code\FRM
dotnet build FRM.slnx
```

### Run the web application
```powershell
cd src/FRM.Web
dotnet run
```

### Run tests (when added)
```powershell
dotnet test FRM.slnx
```

### Add a NuGet package to FRM.Web
```powershell
cd src/FRM.Web
dotnet add package PackageName
```

## Coding Standards

### Project References
- Maintain the dependency hierarchy: Web → Business → Data → Models
- Models should have no dependencies on other projects
- Avoid circular dependencies

### Naming Conventions
- Use PascalCase for class names and methods
- Use C# naming conventions for properties and fields
- Use appropriate prefixes (I for interfaces, etc.)

### Folder Structure
- Keep Controllers in FRM.Web/Controllers
- Keep Views in FRM.Web/Views
- Keep Services in FRM.Business/Services
- Keep Repositories in FRM.Data/Repositories
- Keep Entities/Models in FRM.Models

## Common Development Tasks

### Adding a New Feature

1. **Define the model** (FRM.Models)
   - Create entity classes in Models/

2. **Create database access** (FRM.Data)
   - Add repository interface and implementation
   - Add DbContext if using Entity Framework Core

3. **Create business logic** (FRM.Business)
   - Add service interface and implementation
   - Register in dependency injection

4. **Create UI** (FRM.Web)
   - Add controller actions
   - Create views
   - Register services in Program.cs

### Installing Entity Framework Core
```powershell
cd src/FRM.Data
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

### Creating a Database Migration
```powershell
cd src/FRM.Data
dotnet ef migrations add InitialCreate -p FRM.Data.csproj -s ../FRM.Web/FRM.Web.csproj
```

## Environment Setup

- **.NET SDK**: 10.0.0 (specified in global.json)
- **Target Framework**: net10.0
- **Solution Format**: .slnx (new format, compatible with latest tooling)

## Debugging

To debug the application:
1. Set breakpoints in Visual Studio Code or Visual Studio
2. Use `dotnet run` or press F5 in Visual Studio
3. The app runs at `https://localhost:5001`

## Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [.NET Best Practices](https://docs.microsoft.com/en-us/dotnet/fundamentals/)
