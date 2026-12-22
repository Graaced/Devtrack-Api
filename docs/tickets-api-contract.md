# Tickets API contract

The contract between the DevTrack API and its clients for everything about tickets. The frontend can build against it with mock data before the endpoints exist. The backend builds exactly what is described here.

| Endpoint | Action | Status |
| --- | --- | --- |
| `POST /api/projects/{projectId}/tickets` | [Create a ticket](#1-create-a-ticket) | planned |
| `GET /api/projects/{projectId}/tickets` | [List a project's tickets](#2-list-a-projects-tickets) | partially implemented |
| `GET /api/tickets/{id}` | [Get a ticket](#3-get-a-ticket) | planned |
| `POST /api/tickets/{id}/transitions` | [Change the status](#4-change-the-status) | planned |
| `PUT /api/tickets/{id}/assignee` | [Assign to a user](#5-assign-to-a-user) | planned |
| `POST /api/tickets/{id}/comments` | [Add a comment](#6-add-a-comment) | planned |

## General rules

**Format.** Requests and responses are JSON with `camelCase` field names. Enums are exchanged as text:

- `status`: `Open`, `InProgress`, `InReview`, `Closed`
- `type`: `Bug`, `Feature`, `Task`
- `priority`: `Low`, `Medium`, `High`, `Critical`

Enum values in query strings ignore case (`status=open` works). Dates are ISO 8601 in UTC, for example `2026-11-02T09:30:00Z`.

**Fields set by the server.** `id`, `status`, `createdAt`, `closedAt` and the comment author are never read from the request body. If a client sends them, they are ignored.

**404 or 400.** One rule for the whole API:

- an id **in the URL** that points to nothing returns `404`. The address itself is wrong. This is why creating a ticket in a project that does not exist returns `404`: the project is part of the URL.
- an id **in the body** that points to nothing returns `400`, with the field in `errors`, like any other invalid value. Example: assigning a ticket to a user that does not exist.

**Errors.** Every error is a [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) object, content type `application/problem+json`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "Project 99 does not exist.",
  "traceId": "00-8a9fd43fa9ba0b7df82aa50b523b64a9-41e1a643d2bc3b88-02"
}
```

Validation errors (`400`) add `errors`, a map from field name to messages:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "status": ["The value 'Blocked' is not valid."] },
  "traceId": "00-dd8b5c6cf42f0ba776fb058bd3153ee0-7d89381f26f0acb2-02"
}
```

Clients branch on `status` and on the keys of `errors`. `title`, `detail` and the messages are for humans and may change: never parse them. In the error tables below, the "Cause" column describes the situation, not the exact message.

**The ticket object.** Returned by the list and, with comments, by the detail:

```json
{
  "id": 1,
  "projectId": 1,
  "title": "Login returns 500 with empty password",
  "type": "Bug",
  "priority": "High",
  "status": "Open",
  "estimatedHours": 3,
  "assigneeId": null,
  "createdAt": "2026-11-02T09:30:00Z",
  "closedAt": null
}
```

`estimatedHours`, `assigneeId` and `closedAt` can be `null`.

---

## 1. Create a ticket

`POST /api/projects/{projectId}/tickets`

```json
{
  "title": "Login returns 500 with empty password",
  "type": "Bug",
  "priority": "High",
  "estimatedHours": 3
}
```

| Field | Rules |
| --- | --- |
| `title` | required, 1 to 200 characters, not only spaces |
| `type` | required, one of the `type` values |
| `priority` | required, one of the `priority` values |
| `estimatedHours` | optional, integer from 1 to 1000 |

**Success:** `201 Created`. The `Location` header is `/api/tickets/{id}` and the body is the new ticket, with `status` `Open`, `assigneeId` `null` and `closedAt` `null`.

| Status | Cause |
| --- | --- |
| `400` | `title` missing, empty or longer than 200 characters |
| `400` | `type` or `priority` missing or not a valid value |
| `400` | `estimatedHours` outside 1 to 1000 |
| `400` | body missing or not valid JSON |
| `404` | the project `projectId` does not exist |

## 2. List a project's tickets

`GET /api/projects/{projectId}/tickets?status=Open&priority=High&page=1&pageSize=20`

| Parameter | Rules |
| --- | --- |
| `status` | optional, one of the `status` values |
| `priority` | optional, one of the `priority` values |
| `page` | optional, integer ≥ 1, default `1` |
| `pageSize` | optional, integer from 1 to 100, default `20` |

Filters combine: `status=Open&priority=High` returns the open tickets with high priority. Tickets are ordered by `id`, which is their creation order, so pages stay stable.

**Success:** `200 OK`

```json
{
  "items": [
    { "id": 1, "projectId": 1, "title": "Login returns 500 with empty password", "type": "Bug", "priority": "High", "status": "Open", "estimatedHours": 3, "assigneeId": null, "createdAt": "2026-11-02T09:30:00Z", "closedAt": null }
  ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 1
}
```

`totalCount` counts all the tickets that match the filters, across all pages. A filter with no matches, or a page after the last one, returns `200` with `items: []`, not an error.

| Status | Cause |
| --- | --- |
| `400` | `status` or `priority` not a valid value |
| `400` | `page` lower than 1, or `pageSize` outside 1 to 100 |
| `404` | the project `projectId` does not exist |

## 3. Get a ticket

`GET /api/tickets/{id}`

**Success:** `200 OK`. The body is the ticket object plus its comments, oldest first:

```json
{
  "id": 1,
  "projectId": 1,
  "title": "Login returns 500 with empty password",
  "type": "Bug",
  "priority": "High",
  "status": "InProgress",
  "estimatedHours": 3,
  "assigneeId": 7,
  "createdAt": "2026-11-02T09:30:00Z",
  "closedAt": null,
  "comments": [
    { "id": 12, "ticketId": 1, "authorId": null, "text": "Reproduced on staging.", "createdAt": "2026-11-03T14:05:00Z" }
  ]
}
```

| Status | Cause |
| --- | --- |
| `404` | the ticket `id` does not exist |

## 4. Change the status

`POST /api/tickets/{id}/transitions`

```json
{ "newStatus": "InReview" }
```

Allowed transitions:

| From | To |
| --- | --- |
| `Open` | `InProgress`, `Closed` |
| `InProgress` | `Open`, `InReview` |
| `InReview` | `InProgress`, `Closed` |
| `Closed` | `Open` (reopen) |

Moving to `Closed` sets `closedAt`. Reopening sets it back to `null`. Every transition is recorded with the old status, the new status and the time.

**Success:** `200 OK`. The body is the updated ticket, so the client can refresh the page without a second call.

| Status | Cause |
| --- | --- |
| `400` | `newStatus` missing or not a valid value |
| `404` | the ticket `id` does not exist |
| `409` | the transition is not allowed from the current status, including a move to the status the ticket already has |

A `409` includes the current status and the allowed targets, so the client can show the right options:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Ticket 4 cannot move from Closed to InReview.",
  "currentStatus": "Closed",
  "allowedStatuses": ["Open"]
}
```

**Why a transition and not `PATCH`.** The alternative was `PATCH /api/tickets/{id}` with `{ "status": "Closed" }`. A status change is a workflow step with its own rules, its own side effects (`closedAt`) and its own history. A dedicated endpoint makes that explicit: each `POST` records one transition, and an invalid move gets a clear `409` instead of being mixed with ordinary field edits. `POST` is not idempotent, and we use that on purpose. A double click sends `Closed` twice: the second call gets `409` instead of silently writing a second "closed" entry in the history. `PATCH` stays available for editing plain fields such as `title` or `priority`, if we need it later.

## 5. Assign to a user

`PUT /api/tickets/{id}/assignee`

```json
{ "userId": 7 }
```

The assignee is a single value that the request replaces, so `PUT` fits: sending the same request twice leaves the same result.

**Success:** `204 No Content`

| Status | Cause |
| --- | --- |
| `400` | `userId` missing or not a positive integer |
| `400` | no user with that `userId` (the id is in the body, see [404 or 400](#general-rules)) |
| `404` | the ticket `id` does not exist |
| `409` | the ticket is `Closed`. Reopen it first |

To remove the assignee: `DELETE /api/tickets/{id}/assignee`, which returns `204`, or `404` if the ticket does not exist.

## 6. Add a comment

`POST /api/tickets/{id}/comments`

```json
{ "text": "Reproduced on staging." }
```

| Field | Rules |
| --- | --- |
| `text` | required, 1 to 2000 characters, not only spaces |

Comments are allowed in every status, including `Closed`. The author is never read from the body: it will be the authenticated user once authentication exists. Until then, `authorId` is `null`.

**Success:** `201 Created`. The `Location` header is `/api/tickets/{id}` (comments are read through the ticket detail), and the body is the comment:

```json
{ "id": 12, "ticketId": 1, "authorId": null, "text": "Reproduced on staging.", "createdAt": "2026-11-03T14:05:00Z" }
```

| Status | Cause |
| --- | --- |
| `400` | `text` missing, empty or longer than 2000 characters |
| `404` | the ticket `id` does not exist |

---

## Changing the contract

Once the frontend builds on this contract, field names, URLs, status codes and the meaning of values are fixed. Adding is free: a new optional field, a new filter, a new endpoint. A breaking change, such as renaming `estimatedHours` to `hoursEstimate`, is not made in place, because it breaks every client already reading the old name. If the reason is strong enough, the new name is added next to the old one, the old one is marked deprecated here with a removal date, and it is removed only after every client has moved. A rename that is only a matter of taste is declined: consistency with the rest of the API (`createdAt`, `closedAt`, `estimatedHours`) is worth more.

## Gaps in the current implementation

What the backend still has to change to match this contract:

- the list returns a plain array: it must return the paged object (`items`, `page`, `pageSize`, `totalCount`) **before** the frontend uses it
- the list has no `priority`, `page` or `pageSize` parameters yet
- `404` responses have no `detail`
- `Ticket` has no `assigneeId`, and there are no comments or transition history yet
- dates are written without the time zone (`2026-11-02T00:00:00`), not in UTC with `Z`
- `type` and `priority` are non-nullable enums: a body without them would silently become `Bug` and `Low`. Creation needs a request model with nullable, required fields
- the project endpoints return `409` as plain text: they should return ProblemDetails too, as this contract requires

The requests that check the implemented cases are in `DevTrack.Api/DevTrack.Api.http`.
