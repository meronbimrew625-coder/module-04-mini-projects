# Day-07 — REST API Design Capstone (Week 12)

This project aligns the API with one published REST design. It does not add a new business feature. The sample data is in-memory and resets when the application restarts.

## Run the API

```powershell
dotnet restore
dotnet run
```

Open the Swagger URL printed by `dotnet run` (usually `/swagger` in Development).

## Design rules

- Resource paths are lowercase plural nouns: `restaurants`, `orders`.
- Path segments identify resources; filters and pagination are query parameters.
- Maximum nesting is two resource levels. `orders/{id}/status` uses the noun `status` as a sub-resource representing the order's status field; it is a named partial-update route, not an action verb.
- GET reads resources, POST creates an order, PATCH partially updates order status, DELETE removes an order.
- Collections are always paginated. `limit` defaults to 10 and is capped at 100.
- Empty collections return `200 OK` with an empty `items` array, never `404`.
- `400` is for caller input errors, `404` for missing resources, and `500` only for unexpected server failures.
- All error responses use `application/problem+json` and the same ProblemDetails fields plus a stable `code`.

## Route table

| Method | Path | Query parameters | Success | Failure |
|---|---|---|---|---|
| GET | `/api/v1/restaurants` | `area`, repeated `areas`, `maxFeeEtb`, `page`, `limit` (1–100) | 200 | 400 invalid page/filter/limit |
| GET | `/api/v1/restaurants/{id:int:min(1)}` | — | 200 | 404 not found; 400/404 for invalid or absent route/resource as applicable |
| GET | `/api/v1/orders` | `page`, `limit` (1–100) | 200 | 400 invalid page/limit |
| GET | `/api/v1/orders/{id:int:min(1)}` | — | 200 | 404 not found |
| POST | `/api/v1/orders` | — | 201 + `Location` | 400 invalid body; 404 restaurant not found |
| PATCH | `/api/v1/orders/{id:int:min(1)}/status` | — | 200 | 400 invalid status; 404 order not found |
| DELETE | `/api/v1/orders/{id:int:min(1)}` | — | 204 | 404 order not found |

### Why PATCH `/orders/{id}/status`?

The operation changes only one part of an existing order, so PATCH is more accurate than PUT. The final path segment `status` is a noun identifying the part being updated; it is not a verb such as `cancel` or `complete`.

## Error catalogue

Every application-generated error uses the same ProblemDetails structure:

```json
{
  "type": "https://httpstatuses.com/400",
  "title": "Invalid limit",
  "status": 400,
  "detail": "Limit must be between 1 and 100.",
  "instance": "/api/v1/orders",
  "code": "INVALID_LIMIT"
}
```

| Code | HTTP | Meaning |
|---|---:|---|
| `INVALID_PAGE` | 400 | Page must be 1 or greater |
| `INVALID_LIMIT` | 400 | Limit must be between 1 and 100 |
| `INVALID_FILTER` | 400 | A filter value is outside its valid range |
| `INVALID_RESTAURANT_ID` | 400 | Restaurant id must be positive |
| `INVALID_ITEMS` | 400 | At least one non-empty item is required |
| `INVALID_AMOUNT` | 400 | Order total must be greater than zero |
| `INVALID_ORDER_STATUS` | 400 | Supplied order status is unsupported |
| `RESTAURANT_NOT_FOUND` | 404 | Restaurant does not exist |
| `ORDER_NOT_FOUND` | 404 | Order does not exist |
| `INTERNAL_ERROR` | 500 | Unexpected server-side failure |

ASP.NET Core's `[ApiController]` handles malformed JSON and binding/model-validation errors using the framework ProblemDetails response. The middleware catches unexpected exceptions and returns the same standard ProblemDetails envelope with `INTERNAL_ERROR`.

## Response conventions

- JSON property names are camelCase.
- Null properties are omitted.
- Enums are serialized as camelCase strings.
- Collection response shape is always `items`, `page`, `limit`, `totalItems`, and `totalPages`.
- POST returns `201 Created` with a `Location` header that resolves to the created order.
- DELETE returns `204 No Content` with no response body.

## Self-check before pushing

- [ ] Every route is lowercase and uses plural resource nouns.
- [ ] No action verb appears in a path without a documented reason.
- [ ] Identifiers are in path segments; filters are query parameters.
- [ ] Every collection has pagination and a maximum `limit` of 100.
- [ ] Empty collection responses are `200` with `items: []`.
- [ ] Caller mistakes return 4xx, not 500.
- [ ] Error bodies use ProblemDetails and include a stable code.
- [ ] Error catalogue has at least eight codes.
- [ ] POST returns 201 and a resolvable Location header.
- [ ] DELETE returns 204 with no response body.
- [ ] All routes appear in Swagger.

## Notes

This is an educational in-memory sample, not a production persistence layer. For production, add database persistence, authentication/authorization, logging/monitoring, and integration tests.
