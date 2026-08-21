# mtg-collection-api

A small ASP.NET Core Web API for saving Magic: The Gathering cards to a
personal collection, backed by PostgreSQL and [Scryfall](https://scryfall.com/docs/api)
for card data.

This is a rebuild of an old personal project (originally Java/Spring Boot +
MongoDB) done to get hands-on experience with C#/.NET. It's deliberately
scoped small — functional competence, not a polished portfolio piece.

## Stack

- ASP.NET Core Web API, .NET 10
- Entity Framework Core + PostgreSQL (Npgsql provider)
- JWT-based register/login (no roles/RBAC — just enough to associate a
  collection with a user)
- [Scryfall API](https://scryfall.com/docs/api) for card search/lookup (public, no auth required)

## Features

- Register / log in
- Search for cards by name, or fetch one by exact name, via Scryfall
- Save a card to your collection; list your collection
- Two different users can independently save the same card (a bug present
  in the original project is fixed here — see [Design notes](#design-notes))

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A local PostgreSQL server

## Setup

### 1. Database

Create a dedicated role and database (adjust names/password as you like):

```sql
CREATE ROLE mtg_api WITH LOGIN PASSWORD 'change-me';
CREATE DATABASE mtg_collection_api OWNER mtg_api;
```

If your Postgres install defaults local connections to `ident` auth (common
on Fedora/RHEL), switch the `host` entries for `127.0.0.1`/`::1` in
`pg_hba.conf` to `scram-sha-256` so a non-OS-user role can log in with a
password, then restart Postgres.

### 2. Secrets

This project never puts credentials in a committed file. Configure secrets
via `dotnet user-secrets` for local dev:

```bash
cd src/MtgCollectionApi
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=127.0.0.1;Port=5432;Database=mtg_collection_api;Username=mtg_api;Password=change-me"
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"
dotnet user-secrets set "Jwt:Issuer" "mtg-collection-api"
dotnet user-secrets set "Jwt:Audience" "mtg-collection-api-clients"
```

For a deployed environment, set the equivalent environment variables instead
(e.g. `ConnectionStrings__Default`, `Jwt__Key`) — ASP.NET Core's
configuration system reads both the same way.

### 3. Migrations

EF Core tooling is a repo-pinned local tool (see `dotnet-tools.json`):

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update --project src/MtgCollectionApi --startup-project src/MtgCollectionApi
```

### 4. Run

```bash
dotnet run --project src/MtgCollectionApi
```

Swagger UI opens at `/swagger` in development.

## Demo

Swagger UI, showing all endpoints:

![Swagger UI overview](docs/swagger-overview.png)

A live search against Scryfall through `GET /api/cards/search`:

![Search demo](docs/swagger-search-demo.png)

## API

All request/response bodies are JSON.

| Method | Route                     | Auth | Description                          |
|--------|---------------------------|------|---------------------------------------|
| POST   | `/api/auth/register`      | —    | `{ email, password }` → 201          |
| POST   | `/api/auth/login`         | —    | `{ email, password }` → `{ token }`  |
| GET    | `/api/cards/search?q=`    | —    | Fuzzy search via Scryfall            |
| GET    | `/api/cards/named?exact=` | —    | Exact-name lookup via Scryfall       |
| GET    | `/api/collection`         | Bearer JWT | List the caller's saved cards  |
| POST   | `/api/collection`         | Bearer JWT | `{ scryfallCardId }` → save card |

Example:

```bash
curl -X POST localhost:5045/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"you@example.com","password":"correcthorsebattery"}'

TOKEN=$(curl -s -X POST localhost:5045/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"you@example.com","password":"correcthorsebattery"}' | jq -r .token)

curl "localhost:5045/api/cards/search?q=lightning+bolt"

curl -X POST localhost:5045/api/collection \
  -H "Content-Type: application/json" -H "Authorization: Bearer $TOKEN" \
  -d '{"scryfallCardId":"<id from search results>"}'

curl localhost:5045/api/collection -H "Authorization: Bearer $TOKEN"
```

## Design notes

- **Secrets**: connection strings and the JWT signing key live only in
  `dotnet user-secrets` (stored outside the repo, under
  `~/.microsoft/usersecrets/`) or environment variables — never in
  `appsettings.json`. The original project had a live database credential
  committed to source control; this rebuild treats that as a hard
  requirement to avoid from the start.
- **Per-user collection uniqueness**: `CollectionCard` has a unique index on
  `(UserId, ScryfallCardId)`, not on the Scryfall id alone. The original
  project used the Scryfall card id as its own primary key, which meant two
  different users could never save the same card.
- **No ASP.NET Core Identity / RBAC**: auth is deliberately minimal —
  `PasswordHasher<T>` for hashing and a hand-issued JWT, no roles or claims
  beyond user id and email. Scope didn't call for more.

## Attribution

Card data and images are provided by [Scryfall](https://scryfall.com).
This project is not affiliated with or endorsed by Scryfall or Wizards of
the Coast.
