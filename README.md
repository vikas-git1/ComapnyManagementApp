# Company Management App

A full-stack company records application for creating, viewing, editing, and deleting company information.

## Features

- View all companies
- Create a company
- Edit an existing company
- Delete a company
- REST API documented with Swagger
- SQL Server LocalDB persistence
- Angular reactive forms with client-side validation

## Tech Stack

### Frontend

- Angular 22
- TypeScript
- Angular Router
- Reactive Forms
- RxJS

### Backend

- ASP.NET Core 8 Web API
- Entity Framework Core 8
- SQL Server / LocalDB
- AutoMapper
- Swagger / OpenAPI

## Company Data

Each company record contains:

| Field | Description |
|---|---|
| `id` | Unique company identifier |
| `name` | Company name |
| `mainAddress` | Primary company address |
| `saleAddress` | Sales or billing address |
| `pinCode` | Postal or PIN code |
| `contactNumber` | Company contact number |
| `email` | Company email address |
| `createDate` | Record creation date |

## Project Structure

```text
CompanyManagement/
|-- CompanyManagement.Api/          # ASP.NET Core Web API
|   |-- Controllers/               # HTTP API endpoints
|   |-- DTOs/                      # API request and response models
|   |-- Data/                      # Entity Framework DbContext
|   |-- Mapping/                   # AutoMapper configuration
|   |-- Migrations/                # Database migrations
|   |-- Models/                    # Entity models
|   |-- Repositories/              # Database access implementations
|   `-- Services/                  # Application service layer
`-- company-management-ui/         # Angular frontend
    `-- src/app/
        |-- components/            # Company list, create, and edit pages
        |-- models/                # Frontend company model
        `-- services/              # API communication
```

## Prerequisites

- Windows 10 or 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) and npm
- SQL Server LocalDB (included with supported Visual Studio installations)
- Angular CLI 22

## Getting Started

### 1. Clone the repository

```powershell
git clone <repository-url>
cd CompanyManagement
```

### 2. Configure the database

The development configuration uses SQL Server LocalDB:

```json
Server=(localdb)\MSSQLLocalDB;
Database=CompanyManagementDB;
Trusted_Connection=True;
TrustServerCertificate=True;
```

The connection string is stored in `CompanyManagement.Api/appsettings.Development.json`.

Install the Entity Framework CLI tool if it is not already available:

```powershell
dotnet tool install --global dotnet-ef
```

Create the database:

```powershell
dotnet ef database update --project .\CompanyManagement.Api\CompanyManagement.Api.csproj
```

### 3. Start the API

```powershell
dotnet run --project .\CompanyManagement.Api\CompanyManagement.Api.csproj
```

The API may use `https://localhost:7212` and `http://localhost:5266`. Use the URLs shown in the terminal output.

In the Development environment, Swagger is available at:

```text
https://localhost:<https-port>/swagger
```

### 4. Start the Angular application

```powershell
cd .\company-management-ui
npm install
npm start
```

Open `http://localhost:4200`.

> The Angular service currently calls `https://localhost:7212/api/Company`. If the API launches on different HTTPS ports, update `apiUrl` in `src/app/services/company.service.ts`.

## API Endpoints

Base route: `/api/Company`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/Company` | Get all companies |
| `GET` | `/api/Company/{id}` | Get a company by ID |
| `POST` | `/api/Company` | Create a company |
| `PUT` | `/api/Company/{id}` | Update a company |
| `DELETE` | `/api/Company/{id}` | Delete a company |

### Example Create Request

```http
POST /api/Company
Content-Type: application/json

{
  "name": "Example Company",
  "mainAddress": "123 Main Street",
  "saleAddress": "456 Sales Avenue",
  "pinCode": "560001",
  "contactNumber": "+91-9876543210",
  "email": "contact@example.com"
}
```

## Running in Visual Studio

1. Open `CompanyManagement.slnx`.
2. Set `CompanyManagement.Api` as the startup project.
3. Press `F5` to run the API.
4. In a separate terminal, start the Angular app with `npm start` in `company-management-ui`.

## Frontend Routes

| Route | Page |
|---|---|
| `/` | Company list |
| `/companies/create` | Create company |
| `/companies/edit/:id` | Edit company |

## Build and Test

Build the API:

```powershell
dotnet build .\CompanyManagement.Api\CompanyManagement.Api.csproj
```

Build the Angular application:

```powershell
cd .\company-management-ui
npm run build
```

Run Angular unit tests:

```powershell
npm test
```
