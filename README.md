# DevTrack API

REST API for managing software projects and their tickets, built in C# with ASP.NET Core.

> Work in progress. The API currently manages projects with in-memory data, which is reset on every restart.

## Tech stack

- C# and .NET 10
- ASP.NET Core Web API with controllers
- OpenAPI

## Getting started

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download). Visual Studio 2026 is recommended for development.

```bash
git clone https://github.com/<username>/devtrack-api.git
cd devtrack-api
dotnet run --project DevTrack.Api --launch-profile https
```

Alternatively, open the `DevTrack` solution in Visual Studio and press F5.

The API address and port are shown in the console at startup and configured in `DevTrack.Api/Properties/launchSettings.json`. In the development environment the OpenAPI document is available at `/openapi/v1.json`.

## Endpoints

| Method | URL | Description | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/progetti` | List all projects | `200` |
| `GET` | `/api/progetti/{id}` | Get a project by id | `200`, `404` |
| `POST` | `/api/progetti` | Create a project | `201`, `400`, `409` if the code is already in use |

Example request:

```http
POST /api/progetti
Content-Type: application/json

{ "codice": "MOB", "nome": "App mobile" }
```

```http
HTTP/1.1 201 Created
Location: /api/Progetti/3

{ "id": 3, "codice": "MOB", "nome": "App mobile" }
```

Sample requests for every endpoint are in `DevTrack.Api/DevTrack.Api.http` and can be run directly from Visual Studio.

## Project structure

```
DevTrack.Api/
├── Controllers/         API endpoints
├── Models/              domain classes
├── Properties/          launch profiles
├── DevTrack.Api.http    sample requests
└── Program.cs           application setup and startup
```

## Author

Simone Bisato · [simo.gldigital.it](https://simo.gldigital.it)
