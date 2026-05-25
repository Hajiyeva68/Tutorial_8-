# Tutorial 7 - REST API for PCs and Components

## Endpoints
- `GET /api/pcs`
- `GET /api/pcs/{id}/components`
- `POST /api/pcs`
- `PUT /api/pcs/{id}`
- `DELETE /api/pcs/{id}`

## Run
1. Open the folder in Rider or Visual Studio.
2. Check `appsettings.json` and update the SQL Server connection string if needed.
3. Run:

```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Swagger will be available in Development mode.

## Architecture
- `Models` - EF Core database entities
- `Data` - `AppDbContext`, relationships, restrictions, seed data
- `Dtos` - request/response classes for API communication
- `Services` - business logic
- `Controllers` - API/presentation layer
