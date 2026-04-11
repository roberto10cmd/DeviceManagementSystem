# Device Management System

Device Management System is a full-stack application for managing company-owned mobile devices, users, and device assignments.

The application includes:

- complete device management (CRUD)
- user management
- JWT-based authentication and authorization
- assign/unassign device actions for the currently authenticated user
- automatic AI-generated device descriptions (Ollama + Llama)

## Demo Scope (Requirements Coverage)

### Phase 1 - DB + Backend + API

- [x] MongoDB database
- [x] idempotent initialization and seed scripts
- [x] backend-to-database connection
- [x] CRUD endpoints for Device and User
- [x] layered architecture integration (Controllers -> Services -> Repositories)
- [x] (Bonus) integration tests

### Phase 2 - Angular UI

- [x] device list with assigned user
- [x] device selection and details view
- [x] create device with validation
- [x] update device with validation
- [x] delete device directly from list

### Phase 3 - Authentication + Authorization

- [x] register (email + password)
- [x] login
- [x] device assignment to authenticated user
- [x] device unassignment by authenticated user

### Phase 4 - AI Integration

- [x] AI device description generator
- [x] local Ollama integration
- [x] fallback description when AI model is unavailable

## Tech Stack

- Backend: C#, ASP.NET Core Web API, .NET 8
- Frontend: Angular 20+
- Database: MongoDB
- Auth: JWT Bearer
- AI: Ollama (`llama3.1:8b`)
- Version control: Git + GitHub

## Project Structure

```text
DeviceManagementSystem/
  DeviceManagement.sln
  DeviceManagement.Api/                # ASP.NET Core Web API
  DeviceManagement.Ui/                 # Angular app
  DeviceManagement.IntegrationTests/   # integration tests
  Scripts/                             # Mongo init/seed scripts
```

## Data Model

### Device

- Name
- Manufacturer
- Type (phone/tablet)
- OperatingSystem
- OsVersion
- Processor
- RamAmountMB
- Description
- UserId (optional - device assignment)

### User

- Name
- Role
- Location
- Email (for authentication)
- PasswordHash (for authentication)

## Prerequisites

Make sure you have installed:

- .NET SDK 8+
- Node.js 18+ and npm
- MongoDB (local) + `mongosh`
- Ollama (local)

## Local Setup

### 1. Clone repository

```bash
git clone https://github.com/roberto10cmd/DeviceManagementSystem.git
cd DeviceManagementSystem
```

### 2. Initialize and seed MongoDB

The scripts are idempotent.

```bash
cd Scripts
mongosh --file mongo-init.js
mongosh --file mongo-seed.js
```

Backend DB configuration:

- Connection String: `mongodb://localhost:27017`
- Database: `DeviceManagementDb`

### 3. Install the AI model in Ollama

```bash
ollama pull llama3.1:8b
```

Optional, verify installed models:

```bash
ollama list
```

### 4. Start the backend

From the project root:

```bash
dotnet run --project DeviceManagement.Api/DeviceManagement.Api.csproj
```

Backend URL (default):

- `http://localhost:5211`

Swagger:

- `http://localhost:5211/swagger`

### 5. Start the frontend

In a separate terminal:

```bash
cd DeviceManagement.Ui
npm install
npx ng serve --host localhost --port 4200
```

Frontend URL:

- `http://localhost:4200`

## AI Device Description Generator

The AI feature automatically generates concise descriptions based on technical specifications:

- Name
- Manufacturer
- Type
- OperatingSystem + OsVersion
- RAM
- Processor

Flow:

1. UI sends a request to `POST /api/ai/device-description`
2. API builds the prompt
3. API calls Ollama (`/api/generate`) with the configured model
4. If the model is unavailable, API returns a fallback description

AI configuration in `DeviceManagement.Api/appsettings*.json`:

```json
"OllamaSettings": {
  "BaseUrl": "http://localhost:11434",
  "Model": "llama3.1:8b"
}
```

## Authentication & Authorization

- register/login through `AuthController`
- JWT token stored in UI local storage
- protected endpoints require `Authorization: Bearer <token>`
- device assign/unassign is available for authenticated users

## Main API Endpoints

### Auth

- `POST /api/auth/register`
- `POST /api/auth/login`

### Devices

- `GET /api/devices`
- `GET /api/devices/{id}`
- `POST /api/devices`
- `PUT /api/devices/{id}`
- `DELETE /api/devices/{id}`
- `POST /api/devices/{id}/assign`
- `POST /api/devices/{id}/unassign`

### Users

- `GET /api/users`
- `GET /api/users/{id}`
- `POST /api/users`
- `PUT /api/users/{id}`
- `DELETE /api/users/{id}`

### AI

- `POST /api/ai/device-description`

## Testing

### Backend build

```bash
dotnet build DeviceManagement.Api/DeviceManagement.Api.csproj
```

### Integration tests

```bash
dotnet test DeviceManagement.IntegrationTests/DeviceManagement.IntegrationTests.csproj
```

## Troubleshooting

### MongoDB database does not appear in VS Code extension

- reconnect to `mongodb://localhost:27017`
- refresh the MongoDB connection in the extension
- run scripts again from `Scripts/`

### Register returns 400

- most likely the email already exists
- use a different email or login with an existing account

### AI description is not generated

- check Ollama: `http://localhost:11434`
- check installed model: `ollama list`
- if missing, run: `ollama pull llama3.1:8b`

## License

This project was built for educational/technical assessment purposes.
