# ParkSmart
AI-Powered Smart Parking Management System.

## Backend PostgreSQL setup

The API reads its database connection string from .NET user-secrets in Development.
The secret stays outside the repository. Set the Development environment before
running EF commands so the startup project loads user-secrets:

From the repository root, configure the local connection string (replace the example
username and password with your own PostgreSQL credentials; do not commit them):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=parksmart_db;Username=postgres;Password=YOUR_LOCAL_POSTGRES_PASSWORD" --project backend\ParkSmart.API
```

In the same PowerShell window, select Development and apply the existing migration:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

```powershell
dotnet ef database update --project backend\ParkSmart.API
```

To insert the three example locations in PostgreSQL, run this SQL in `parksmart_db`
after the migration. It skips any location whose name is already present:

```sql
INSERT INTO "ParkingLocations"
    ("Name", "Address", "Latitude", "Longitude", "TotalSpaces", "HourlyRate")
SELECT v."Name", v."Address", v."Latitude", v."Longitude", v."TotalSpaces", v."HourlyRate"
FROM (VALUES
    ('Fort Central Parking', 'Colombo Fort', 6.9344, 79.8428, 120, 150),
    ('Liberty Plaza Parking', 'Kollupitiya', 6.9111, 79.8514, 80, 200),
    ('Moratuwa Town Parking', 'Moratuwa', 6.7951, 79.9009, 50, 100)
) AS v("Name", "Address", "Latitude", "Longitude", "TotalSpaces", "HourlyRate")
WHERE NOT EXISTS (
    SELECT 1
    FROM "ParkingLocations" AS p
    WHERE p."Name" = v."Name"
);
```

Run the API and request `http://localhost:5062/api/ParkingLocations`. The endpoint
queries PostgreSQL through Entity Framework Core; it no longer returns an in-memory list.

## Modules
- Module 2 (Search, Maps, Recommendations): Shehana
- Module 5 (Admin, Analytics, Payments): Partner