# Granite Contact Search Application

## Overview

This project is a solution to the **Granite Take-Home Technical Assessment**.

It provides a simple and intuitive way for Granite customers to **quickly find key contacts for a selected office location**.

The application allows users to:

* Browse available office locations
* Select an office
* Optionally search contacts by name or email
* View paginated contact results in UI

---

## Features

* View available Granite office locations
* Search contacts within a selected office
* Search by contact name or email
* Paginated contact results
* Friendly empty states when no results are found
* Basic error handling in both API and UI
* Pre-seeded in-memory data for instant local setup

---

## Architecture / Project Structure

```
ContactSystem.sln
├── ContactSystem
│   └── ASP.NET Core Web API (backend)
├── ContactSystem.Application
│   └── Business logic, DTOs, services, interfaces
├── ContactSystem.Infrastructure
│   └── Data access, EF Core InMemory context, repositories, seeding
├── ContactSystem.Client
│   └── ASP.NET Core MVC frontend (Razor views)
```

### Request Flow

1. The MVC client calls backend APIs using typed `HttpClient` services
2. Controllers delegate requests to application services
3. Services validate and process inputs
4. Repositories query the EF Core InMemory database

This ensures **clear separation of concerns** and maintainable code structure.

---

## Technology Stack

* C#
* .NET 8
* ASP.NET Core Web API
* ASP.NET Core MVC (Razor Views)
* Entity Framework Core
* EF Core InMemory Provider
* AutoMapper

---

## Running Locally

### Prerequisites

* .NET 8 SDK

---

### 1. Clone the repository

```bash
git clone <YOUR_REPOSITORY_URL>
cd <YOUR_REPOSITORY_FOLDER>
```

---

### 2. Run the backend API

```bash
dotnet run --project ContactSystem
```

Default URLs:

* https://localhost:7260
* http://localhost:5272

Swagger available at:

* https://localhost:7260/swagger

---

### 3. Run the frontend client

```bash
dotnet run --project ContactSystem.Client
```

Default URLs:

* https://localhost:7206
* http://localhost:5120

---

### 4. Open the application

Open in browser:

👉 https://localhost:7206

The application will load the contact search UI directly.

---

## Configuration Notes

The frontend communicates with the backend API over HTTP.

Configuration files:

* `ContactSystem.Client/appsettings.json`
* `ContactSystem.Client/appsettings.Development.json`

Example:

```json
"ApiSettings": {
  "BaseUrl": "https://localhost:7260/"
}
```

### Important Notes

* Start the API **before** starting the client
* The client depends on the API being available at the configured `BaseUrl`
* No manual database setup is required
* Seed data is loaded automatically on application startup

---

## API Overview

### Get Offices

```http
GET /api/v1/offices
```

Returns available office locations.

---

### Get Contacts

```http
GET /api/v1/offices/{officeId}/contacts?searchTerm=&page=1&pageSize=10
```

Returns paginated contacts for a selected office with optional filtering.