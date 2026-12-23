# Day-12 — Authorization & Protected Routes (Capstone Week 13)

.NET 8 Web API sample demonstrating endpoint authorization, a fallback policy, named role-and-claim policy, and resource-based authorization for order operations.

## Run

```powershell
dotnet restore
dotnet run
```

Use the HTTPS URL printed by `dotnet run` to update `@baseUrl` in `Day12.http`, then open `/swagger`.

## Demo accounts

This is a local learning sample. `POST /api/auth/demo-login` issues a 15-minute demo JWT for one of these seeded identities:

| Account | Role | Subject | Restaurant |
|---|---|---|---|
| CustomerA | Customer | `aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa` | — |
| CustomerB | Customer | `bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb` | — |
| RestaurantOwner | RestaurantOwner | `cccccccc-cccc-cccc-cccc-cccccccccccc` | Restaurant A |
| Courier | Courier | `dddddddd-dddd-dddd-dddd-dddddddddddd` | — |
| Admin | Admin | `eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee` | — |

## Permission matrix

Legend: **Own only** means the resource handler must verify the current user's subject, restaurant claim, or assigned courier ID against the loaded order. **All** means the Admin role can act on any order. **—** means forbidden.

| Endpoint / operation | Anonymous | Customer | RestaurantOwner | Courier | Admin |
|---|---:|---:|---:|---:|---:|
| `POST /api/auth/demo-login` | Allow | Allow | Allow | Allow | Allow |
| `POST /api/orders` create | 401 | Allow | 403 | 403 | 403 |
| `GET /api/orders/{id}` read | 401 | Own only | Own restaurant | Assigned only | All |
| `PATCH /api/orders/{id}/cancel` | 401 | Own only, status Placed | 403 | 403 | 403 |
| `PATCH /api/orders/{id}/status` | 401 | 403 | Own restaurant | Assigned only | All |
| `GET /api/restaurant/management` | 401 | 403 | Role + claim | 403 | Role + claim |

The API intentionally uses `Forbid()` for authorization failures (403). `Unauthorized()` is not used for permission checks. Missing/invalid bearer tokens are rejected by authentication middleware with 401 before controller code runs.

## Authorization design

- `OrdersController` and `RestaurantController` have controller-level `[Authorize]`.
- `AuthController` has explicit `[AllowAnonymous]`.
- `FallbackPolicy` requires an authenticated user by default, so newly added endpoints are protected unless explicitly marked `[AllowAnonymous]`.
- Named policy `RestaurantManager` requires either `RestaurantOwner` or `Admin` **and** the `permission=restaurant:manage` claim.
- `OrderAuthorizationHandler` enforces the resource rules for every operation on an order:
  - Read: customer owns the order, restaurant owner owns the restaurant, courier is assigned, or admin.
  - Cancel: customer owns it and order status is `Placed`.
  - Update status: restaurant owner owns the restaurant, courier is assigned, or admin.
- Every failed resource/policy authorization returns `Forbid()` (403), never 401.

## Seeded order resources

| Order ID | Customer | Restaurant | Assigned courier | Status |
|---|---|---|---|---|
| `10000000-0000-0000-0000-000000000001` | CustomerA | Restaurant A | Courier | Placed |
| `10000000-0000-0000-0000-000000000002` | CustomerB | Restaurant B | Unassigned | Placed |

## HTTP test coverage

`Day12.http` includes token acquisition for demo identities, own-order access, cross-account attempts for read and cancel, owner cross-restaurant access, courier unassigned-order status update, admin access, and a missing-token 401 check.

Expected examples:
- CustomerA reading Order A: 200.
- CustomerA reading or cancelling Order B: 403.
- RestaurantOwner reading Order B: 403.
- Courier updating Order B: 403.
- Missing token on protected route: 401.
- A valid role/claim pair calling restaurant management: 200.

## Signing key warning

The signing key is in `appsettings.json` only for this training sample. It is a temporary development key and must be moved to environment variables or a secret manager and replaced with a secure key by Day 63. Do not use this sample key in production.

## Limitations

This sample uses seeded in-memory demo data and a demo-login endpoint, not real user registration or persistent storage. It is intended to demonstrate authorization mechanics, not production authentication. The order create action demonstrates customer role gating but does not persist a newly created order. For production, use a database, validated ownership relationships, transaction-safe updates, and security review.
