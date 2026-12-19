# Day 57 — REST API Design (Week 12 Capstone)

ASP.NET Core 8 Web API demonstrating route constraints, query-object model binding, multi-value filtering, order creation, status updates, pagination, and consistent JSON serialization.

## Run the API

```powershell
dotnet restore
dotnet build
dotnet run
```

Open Swagger at `/swagger` using the local URL printed by `dotnet run`. Update `@baseUrl` in `Day-57-REST-API-Design.http` to match that URL.

## Route table

| Verb | Route | Constraints | Query parameters | Success | Other status codes |
|---|---|---|---|---|---|
| GET | `/api/v1/restaurants` | None | `area` (optional), `areas` (repeatable), `maxFeeEtb` (optional), `page` (default 1), `limit` (default 10) | 200 | 400 invalid pagination/fee |
| GET | `/api/v1/restaurants/{id}` | `id:int:min(1)` | None | 200 | 404 |
| GET | `/api/v1/orders` | None | `page` (default 1), `limit` (default 10) | 200 | 400 invalid pagination |
| GET | `/api/v1/orders/{id}` | `id:int` | None | 200 | 404 |
| POST | `/api/v1/orders` | None | None | 201 with `Location` header | 400 invalid body; 404 restaurant missing |
| PATCH | `/api/v1/orders/{id}/status` | `id:int` | None | 200 | 400 invalid status; 404 order missing |

## Example requests

### Multi-value filtering

```http
GET /api/v1/restaurants?areas=Bole&areas=Piassa&maxFeeEtb=30&page=1&limit=5
```

`areas` is a repeated query parameter. `Area` and `Areas` can both be supplied; when both are supplied, both filters apply.

### Create an order

```http
POST /api/v1/orders
Content-Type: application/json

{
  "restaurantId": 1,
  "customerName": "Aster",
  "items": ["Shiro", "Injera"],
  "totalEtb": 280.00
}
```

The API returns `201 Created`. `CreatedAtAction` generates a `Location` header pointing to `GET /api/v1/orders/{id}`.

### Update order status

```http
PATCH /api/v1/orders/1/status
Content-Type: application/json

{
  "status": "confirmed"
}
```

Allowed enum values: `pending`, `confirmed`, `preparing`, `outForDelivery`, `delivered`, `cancelled`.

## Design notes

- Every ID route segment is constrained with `:int`; restaurant IDs also require `:min(1)`.
- `RestaurantQuery` is bound with `[FromQuery]`. Optional filters (`Area`, `Areas`, `MaxFeeEtb`) are nullable. Pagination defaults are declared on the query class.
- `IRestaurantService.GetRestaurants` accepts the complete query object rather than separate filter arguments.
- Restaurant and order collection endpoints return the same `PagedResult<T>` envelope (`items`, `page`, `limit`, `totalCount`, `totalPages`).
- JSON uses camelCase, omits null properties, and serializes enums as camelCase strings.
- POST returns `CreatedAtAction`, so its `Location` resolves to the order GET route.
- The in-memory store resets when the application restarts; this capstone focuses on HTTP/API design rather than persistence.

## Self-check

1. `GET /api/v1/orders/not-an-integer` does not match the `{id:int}` route.
2. `POST /api/v1/orders` returns 201 and a `Location` header.
3. Follow the `Location` header to retrieve the new order.
4. Both collection endpoints use `PagedResult<T>`.
5. Swagger documents all controller actions.
6. No optional filter is a non-nullable value type.
