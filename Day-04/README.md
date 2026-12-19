# Addis Eats Menu API

A versioned ASP.NET Core 8 Web API for browsing and creating Addis Eats menu items.

## Requirements

- .NET 8 SDK
- Internet access on first restore to download the Swagger package

## Run

```bash
dotnet restore
dotnet build
dotnet run
```

Swagger UI: `http://localhost:5080/swagger` (using the included HTTP launch profile).

## Endpoints

Base route: `/api/v1/menu`

| Method | Endpoint | Description | Success | Failure |
|---|---|---|---|---|
| GET | `/api/v1/menu` | Returns up to configured default page size | `200 OK` | — |
| GET | `/api/v1/menu?category=Pizza` | Filters by category (case-insensitive) | `200 OK` | — |
| GET | `/api/v1/menu/{id}` | Gets one menu item | `200 OK` | `404 Not Found` |
| POST | `/api/v1/menu` | Creates a menu item | `201 Created` with `Location` header | `400 Bad Request` |

### Example GET

```bash
curl "http://localhost:5080/api/v1/menu?category=Pizza"
```

### Example GET by ID

```bash
curl http://localhost:5080/api/v1/menu/1
```

### Example POST

```bash
curl -i -X POST http://localhost:5080/api/v1/menu \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Kitfo",
    "description": "Ethiopian minced beef dish",
    "category": "Traditional",
    "price": 650.00
  }'
```

A successful POST returns `201 Created`, the created item, and a `Location` header. A zero or negative price returns `400 Bad Request`. `[ApiController]` also automatically returns 400 for invalid request models.

## Configuration

`appsettings.json`:

```json
{
  "MenuOptions": {
    "DefaultPageSize": 10
  }
}
```

This section binds to `MenuOptions`, is validated at startup, and is injected into `MenuController` using `IOptions<MenuOptions>`.

## Project structure

```text
Controllers/MenuController.cs
DTOs/CreateMenuItemDto.cs
DTOs/MenuItemDto.cs
Data/MenuStore.cs
Interfaces/IMenuService.cs
Models/MenuItem.cs
Options/MenuOptions.cs
Services/MenuService.cs
Program.cs
appsettings.json
```

## Design notes

- `IMenuService` is registered as **scoped** and implemented by `MenuService`.
- The controller receives dependencies through constructor injection; it does not instantiate services.
- `MenuStore` is a singleton in-memory store so additions remain visible across HTTP requests while the app is running.
- Menu prices use `decimal`, not `double`.
- This mini-project uses in-memory storage. Data resets when the process stops; SQL Server persistence can be added in the capstone.

## Self-check

- [x] Service interface and implementation with scoped registration
- [x] GET collection with optional category and 200
- [x] GET by ID with 200/404
- [x] POST with 201 and Location header
- [x] Non-positive ETB price returns 400
- [x] Default page size configured, bound, validated, and injected
- [x] Swagger endpoint metadata for response codes
- [x] No manual `new MenuService()` in controller or application setup
- [x] Currency uses `decimal`
- [x] `bin/` and `obj/` excluded by `.gitignore`

## Push into the mini-projects repository

Copy this `AddisEats.Api` folder into the root of your existing repository, then run from the repository root:

```bash
git add AddisEats.Api
git commit -m "Add Addis Eats Menu API"
git push
```
