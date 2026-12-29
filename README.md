# DevTrack API

REST API for managing software projects and their tickets, built in C# with ASP.NET Core.

> Work in progress. The API currently manages projects and lists their tickets with in-memory data, which is reset on every restart.

## Tech stack

- C# and .NET 11
- ASP.NET Core Web API with controllers
- OpenAPI

## Getting started

Requirements: [.NET 11 SDK](https://dotnet.microsoft.com/download). Visual Studio 2026 is recommended for development.

```bash
git clone https://github.com/Graaced/Devtrack-Api.git
cd Devtrack-Api
dotnet run --project DevTrack.Api --launch-profile http
```

Alternatively, open the `DevTrack` solution in Visual Studio and press F5.

The API address and port are shown in the console at startup and configured in `DevTrack.Api/Properties/launchSettings.json`. In the development environment the OpenAPI document is available at `/openapi/v1.json`.

## Endpoints

| Method | URL | Description | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/projects` | List all projects | `200` |
| `GET` | `/api/projects?search={text}` | List the projects whose name contains the text, ignoring case | `200`, with an empty list if nothing matches |
| `GET` | `/api/projects/{id}` | Get a project by id | `200`, `404` |
| `POST` | `/api/projects` | Create a project | `201`, `400`, `409` if the code is already in use |
| `PUT` | `/api/projects/{id}` | Replace the code and name of a project | `204`, `400`, `404`, `409` if the code is already in use |
| `DELETE` | `/api/projects/{id}` | Delete a project | `204`, `404` |
| `GET` | `/api/projects/{id}/tickets` | List the tickets of a project | `200`, `404` if the project does not exist |
| `GET` | `/api/projects/{id}/tickets?status={status}` | List the tickets of a project with the given status | `200`, with an empty list if nothing matches; `400` if the status is not valid; `404` if the project does not exist |
| `GET` | `/api/info` | Show the environment name and the maximum page size | `200`, `404` in Production |

Every response includes an `X-Response-Time-Ms` header with the time the server took to produce it, in milliseconds. Requests slower than the configured threshold are also logged as warnings.

The full contract of the ticket endpoints, including the planned ones, is in [docs/tickets-api-contract.md](docs/tickets-api-contract.md).

Project codes are unique: they identify the project in ticket references such as `API-12`.

Enums are exchanged as text in JSON:

- ticket status: `Open`, `InProgress`, `InReview`, `Closed`
- ticket type: `Bug`, `Feature`, `Task`
- priority: `Low`, `Medium`, `High`, `Critical`

The `status` filter ignores case (`open` works too).

Example request:

```http
POST /api/projects
Content-Type: application/json

{ "code": "MOB", "name": "Mobile app" }
```

```http
HTTP/1.1 201 Created
Location: /api/Projects/3

{ "id": 3, "code": "MOB", "name": "Mobile app" }
```

Sample requests for every endpoint are in `DevTrack.Api/DevTrack.Api.http` and can be run directly from Visual Studio.

## Configuration

Default values are in `appsettings.json`; `appsettings.{Environment}.json` overrides only what changes. Settings are validated at startup: the application does not start with an invalid value.

| Setting | Description | Default | Staging |
| --- | --- | --- | --- |
| `DevTrack:EnvironmentName` | Environment label shown by `/api/info` (required) | `Production` | `Test` |
| `DevTrack:MaxTicketsPerPage` | Maximum page size, from 1 to 200 | `100` | `100` |
| `Monitoring:SlowRequestThresholdMs` | Slow request threshold in milliseconds | `500` | `200` |

To run with the staging settings, use `--launch-profile staging`. Keep secrets out of these files: in development, use `dotnet user-secrets`.

## Project structure

```
docs/                    API contracts
DevTrack.Api/
├── Controllers/         API endpoints: HTTP only, no data or business logic
├── Exceptions/          domain errors, such as a conflict with existing data
├── Middleware/          components that run on every request
├── Models/              domain classes
├── Options/             typed application settings
├── Services/            business logic and data access behind interfaces (in-memory for now)
├── Properties/          launch profiles
├── DevTrack.Api.http    sample requests
└── Program.cs           application setup and startup
```

## Author

Simone Bisato · [simo.gldigital.it](https://simo.gldigital.it)
