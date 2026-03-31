# Device Management System - Phase 1

Un sistem de gestionare a dispozitivelor mobile pentru a ține evidența tuturor dispozitivelor companiei, detaliilor acestora, locației și cine le folosește momentan.

## Tehnologii Folosite

- **Backend**: ASP.NET Core Web API (.NET 8)
- **Database**: Microsoft SQL Server (LocalDB pentru development)
- **ORM**: Entity Framework Core
- **API Documentation**: Swagger/OpenAPI

## Structura Proiectului

```
DeviceManagement.Api/
├── Controllers/           # API Controllers (CRUD operations)
├── Data/                 # DbContext și configurarea bazei de date
├── Models/               # Entitatea Device și User
├── Properties/           # Launch settings
└── Program.cs            # Application startup
Scripts/
├── 01-CreateDatabase.sql # Script pentru crearea bazei de date
└── 02-SeedData.sql       # Script pentru popularea cu date de test
```

## Modele de Date

### User

- Id (int)
- Name (string)
- Role (string)
- Location (string)
- CreatedAt/UpdatedAt (DateTime)

### Device

- Id (int)
- Name (string)
- Manufacturer (string)
- Type (string) - phone/tablet
- OperatingSystem (string)
- OsVersion (string)
- Processor (string)
- RamAmount (int)
- Description (string)
- UserId (int?, nullable pentru dispozitive nealelocate)
- CreatedAt/UpdatedAt (DateTime)

## Setup și Rulare

### Prerequisite

- .NET 8 SDK
- Visual Studio 2022 sau VS Code
- SQL Server LocalDB (instalat cu Visual Studio sau SQL Server Express)

### Pași pentru Setup

1. **Clonează repository-ul:**

   ```bash
   git clone <repository-url>
   cd DeviceManagementSystem
   ```

2. **Restaurează pachetele NuGet:**

   ```bash
   dotnet restore DeviceManagement.Api/
   ```

3. **Configurează baza de date:**

   **Opțiunea A: Folosește Entity Framework Migrations**

   ```bash
   cd DeviceManagement.Api
   dotnet ef database update
   ```

   **Opțiunea B: Rulează scripturile SQL manual**
   - Deschide SQL Server Management Studio sau Azure Data Studio
   - Conectează-te la `(localdb)\\mssqllocaldb`
   - Rulează `Scripts/01-CreateDatabase.sql`
   - Rulează `Scripts/02-SeedData.sql`

4. **Rulează aplicația:**

   ```bash
   cd DeviceManagement.Api
   dotnet run
   ```

5. **Testează API-ul:**
   - Navegheză la `https://localhost:7123/swagger` (portul poate varia)
   - Sau folosește Postman/curl pentru testare

## API Endpoints

### Users

- `GET /api/users` - Obține toți utilizatorii
- `GET /api/users/{id}` - Obține utilizator by ID
- `GET /api/users/{id}/devices` - Obține dispozitivele unui utilizator
- `POST /api/users` - Creează utilizator nou
- `PUT /api/users/{id}` - Actualizează utilizator
- `DELETE /api/users/{id}` - Șterge utilizator

### Devices

- `GET /api/devices` - Obține toate dispozitivele
- `GET /api/devices/{id}` - Obține dispozitiv by ID
- `GET /api/devices/unassigned` - Obține dispozitive nealelocate
- `POST /api/devices` - Creează dispozitiv nou
- `PUT /api/devices/{id}` - Actualizează dispozitiv
- `PUT /api/devices/{deviceId}/assign/{userId}` - Alocă dispozitiv unui user
- `PUT /api/devices/{deviceId}/unassign` - Dezalocă dispozitiv
- `DELETE /api/devices/{id}` - Șterge dispozitiv

## Exemple de Request Bodies

### Creare User

```json
{
  "name": "John Doe",
  "role": "Software Developer",
  "location": "Bucharest"
}
```

### Creare Device

```json
{
  "name": "iPhone 15 Pro",
  "manufacturer": "Apple",
  "type": "phone",
  "operatingSystem": "iOS",
  "osVersion": "17.2",
  "processor": "A17 Pro",
  "ramAmount": 8,
  "description": "Latest iPhone pentru testing",
  "userId": 1
}
```

## Connection String

În `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DeviceManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

## Database Schema

Relația dintre entități:

- User poate avea multiple Devices (One-to-Many)
- Device poate apartine unui User sau să fie nealelocat (Foreign Key nullable)
- Cascade delete pe Users setează UserId pe NULL pentru devices

## Next Steps (Phase 2)

- Frontend Angular
- Autentificare și autorizare
- Logging și monitoring
- Unit tests și integration tests
- Docker containerization

## Contributing

1. Fork repository-ul
2. Creează un branch pentru feature (`git checkout -b feature/NewFeature`)
3. Commit schimbările (`git commit -m 'Add some NewFeature'`)
4. Push pe branch (`git push origin feature/NewFeature`)
5. Deschide un Pull Request

## License

Acest proiect este licențiat sub MIT License.
