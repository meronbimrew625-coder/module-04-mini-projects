# Addis Eats Restaurant API — Week 11 Capstone

An ASP.NET Core 8 Web API with seeded Addis Eats restaurant data. The project separates domain entities from response DTOs and uses a scoped service so additional features can be added without putting business logic in controllers.

## Run locally

Requirements: .NET 8 SDK.

```powershell
dotnet restore
dotnet build
dotnet run
```

Open Swagger at `http://localhost:5080/swagger` (or the HTTPS URL printed by `dotnet run`). No database setup or manual seeding is required; the in-memory seed data loads automatically.

## Project layout

- `Controllers/` — HTTP routes and status-code handling.
- `Models/` — Restaurant and MenuItem domain entities.
- `DTOs/` — API response contracts and entity-to-DTO mapping.
- `Services/` — `IRestaurantService`, implementation, and seed data.

## Seed data

The API seeds 12 restaurants: 3 each in Bole, Kazanchis, Piassa, and Lideta. Each restaurant has 6 menu items. Menu prices use `decimal` ETB values.

## Endpoints

Base URL: `/api/v1/restaurants`

| Method | Endpoint | Query parameters | Success | Failure |
|---|---|---|---|---|
| GET | `/api/v1/restaurants` | `area` optional; `page` (default 1); `limit` (default 5, max 50) | `200 OK` with paginated DTO results | `400 Bad Request` for invalid page/limit |
| GET | `/api/v1/restaurants/{id}` | None | `200 OK` with RestaurantDto | `404 Not Found` if the restaurant does not exist |
| GET | `/api/v1/restaurants/{id}/menu` | None | `200 OK` with menu item DTOs | `404 Not Found` if restaurant does not exist or its menu is empty |

The collection endpoint returns `items`, `page`, `limit`, `totalItems`, and `totalPages`. Area matching is case-insensitive. Pagination is one-based.

## Six Swagger checks

1. `GET /api/v1/restaurants` — returns the first page.
2. `GET /api/v1/restaurants?area=Bole` — filters by area.
3. `GET /api/v1/restaurants?page=2&limit=5` — returns a different page from page 1.
4. `GET /api/v1/restaurants/1` — returns one restaurant.
5. `GET /api/v1/restaurants/999` — returns 404.
6. `GET /api/v1/restaurants/1/menu` — returns six menu items.

Additional edge checks are included in `AddisEats.Api.http`: invalid pagination, and a menu request for a missing restaurant. The menu action explicitly handles both missing restaurant and empty menu cases.

## CORS

The `Frontend` policy allows `http://localhost:3000` and `http://localhost:5173` by default. Change `Cors:AllowedOrigins` in `appsettings.json` to match your frontend origin(s).

## Design notes

- `IRestaurantService` is registered with `AddScoped`.
- Controllers depend on the interface through constructor injection.
- Entities are never returned from controller actions; `RestaurantDto.FromEntity` and `MenuItemDto.FromEntity` map domain objects to response DTOs.
- Seed data is in-memory and is recreated when the application starts.
- `bin/`, `obj/`, and `.vs/` are ignored by Git.
