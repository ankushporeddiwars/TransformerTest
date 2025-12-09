# Database Migration Instructions

## Prerequisites
- Ensure SQL Server is installed and running
- Update connection string in `Program.cs`

## Steps to Create and Apply Migration

### 1. Open Package Manager Console
In Visual Studio: `Tools > NuGet Package Manager > Package Manager Console`

### 2. Set Default Project
Set default project to: `Transformer.Infrastructure`

### 3. Create Initial Migration
```powershell
Add-Migration InitialCreate
```

### 4. Update Database
```powershell
Update-Database
```

## Connection String Format
Update in `Program.cs`:
```csharp
"Server=YOUR_SERVER_NAME;Database=TransformerDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

Example:
```csharp
"Server=localhost;Database=TransformerDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

## Verify Database
After migration, check SQL Server for:
- Database: `TransformerDB`
- Tables: `Users`, `TransformerTests`

## Future Migrations
When you modify entities:
```powershell
Add-Migration MigrationName
Update-Database
```
