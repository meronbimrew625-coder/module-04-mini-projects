# Day-11 — JWT Authentication (Capstone Week 13)

A .NET 8 Web API sample implementing registration, login, short-lived JWT access tokens, opaque rotating refresh tokens, logout, and a protected profile endpoint.

## Run

```powershell
dotnet restore
dotnet run
```

Open `/swagger` using the HTTPS URL printed by `dotnet run`. Update `@baseUrl` in `Day11.http` to match that URL.

## Endpoints

| Method | Route | Access | Success | Important failures |
|---|---|---|---:|---|
| POST | `/api/auth/register` | Public | 201 | 400, 409 |
| POST | `/api/auth/login` | Public | 200 | 400, 401 |
| POST | `/api/auth/refresh` | Public | 200 | 400, 401 |
| POST | `/api/auth/logout` | Public | 204 | 400, 401 |
| GET | `/api/profile/me` | Bearer JWT required | 200 | 401 |

The four authentication lifecycle routes are intentionally public so a user can establish or renew a session. Every application endpoint that returns protected user data is decorated with `[Authorize]`. In a later authorization capstone, role/policy requirements can be added.

## Token design

- Access token lifetime: 15 minutes.
- JWT claims: `sub`, `jti`, `name`, and `role`.
- The required `name` claim contains the generic value `Authenticated User`, not a person's name. This resolves the requirement for a `name` claim while keeping personal data out of the JWT payload.
- Refresh token: 64 cryptographically random bytes, represented as opaque Base64 text. Only its SHA-256 hash is stored.
- Refresh token lifetime: 7 days.
- Refresh tokens have expiry, revocation time, and `ReplacedByTokenHash`. A successful refresh revokes the old token and issues a replacement.
- Passwords are hashed with PBKDF2-HMAC-SHA256, a per-password random salt, and 210,000 iterations. Passwords and hashes are never returned or logged.

## JWT validation

`Program.cs` explicitly enables all four checks:

1. `ValidateIssuer = true`
2. `ValidateAudience = true`
3. `ValidateIssuerSigningKey = true`
4. `ValidateLifetime = true`

`ClockSkew` is 30 seconds. Missing or invalid bearer tokens are handled by JWT bearer authentication as 401 responses, not by application exception handling.

## Signing key — temporary until Day 63

The key is in `appsettings.json` for this learning exercise. **This is temporary and must be replaced by a secret manager / environment variable before Day 63 and before any real deployment.** Never commit a production signing key. The sample key is development-only.

## Refresh-token and password-change notes

Refresh tokens are single-use: the old token is revoked during rotation, and its replacement hash is stored in `ReplacedByTokenHash`. The demo's in-memory store is protected by a lock for individual operations, but a production implementation must perform token lookup, revocation, and replacement in one database transaction with concurrency protection.

`AuthService.RevokeAllSessionsForUser(Guid userId)` revokes every active refresh token for a user. Call it immediately after a successful password change. A password-change endpoint is intentionally not included in this week's requested endpoint list.

## Logging and privacy

- No password, password hash, access token, refresh token, authorization header, or request body is logged.
- Logs use user IDs and role values only.
- Do not add token values to logging templates, scopes, exception messages, or telemetry.
- Never log authentication request DTOs.

## Demo limitations

This project uses in-memory storage; users and refresh tokens disappear when the process restarts. It is not production-ready. Use a persistent database, unique constraints, transactional refresh rotation, rate limiting, account lockout, email verification, secure secret storage, HTTPS, and security review for a real system.
