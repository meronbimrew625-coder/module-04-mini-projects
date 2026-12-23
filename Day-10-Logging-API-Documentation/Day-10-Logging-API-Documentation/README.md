# Day 10 — Logging & API Documentation Capstone

.NET 8 ASP.NET Core Web API sample for structured logging, correlation IDs, and OpenAPI documentation.

## Run locally

```powershell
dotnet restore
dotnet run
```

Open `/swagger` in Development. Import `docs/openapi.json` into Postman.

## Logging policy

- Every application log call uses a message template with named placeholders. Do not interpolate values into log messages.
- Use Debug for diagnostic detail, Information for normal successful events, Warning for recoverable or unexpected outcomes, and Error for failures.
- Category levels are configured in `appsettings.json`: framework categories are generally Warning; `Day10.LoggingApi` is Debug; services and controllers are Information.
- `CorrelationIdMiddleware` accepts a safe `X-Correlation-ID` header or generates one. It returns the ID in the response header and puts it in a logging scope.
- Never log personal data or secrets: no full phone numbers, street addresses, access tokens, passwords, request bodies, or customer names. Log safe IDs, status values, counts, and operational metadata only.
- Review templates during code review. Do not expose secrets or personal data through exception details.

## Example structured log calls

```csharp
_logger.LogInformation("Order created OrderId={OrderId} Status={Status}", order.Id, order.Status);
_logger.LogWarning("Order not found OrderId={OrderId}", id);
```

The correlation ID is included in the logging scope. Configure the chosen console formatter to include scopes in production so the ID appears in console output.

## Route table

| Method | Route | Success response | Error response |
|---|---|---|---|
| GET | `/api/orders` | 200 `OrderResponse[]` | — |
| GET | `/api/orders/{id}` | 200 `OrderResponse` | 404 `ApiErrorResponse` |
| POST | `/api/orders` | 201 `OrderResponse` | 400 `ValidationProblemDetails` |

## Documentation checklist

- Every action declares `ProducesResponseType` with the response body type.
- XML summaries and response tags are enabled through XML documentation generation and Swagger XML comments.
- Request DTO properties have realistic Addis examples.
- Controllers are tagged; `OpenApiInfo` defines title, version, and description.
- `docs/openapi.json` is committed and contains routes, response codes, schemas, and examples.

## Correlation ID example

Send `X-Correlation-ID: day10-demo-001`. Safe IDs may contain letters, digits, hyphens, and underscores, up to 64 characters. If the supplied value is invalid or missing, the middleware generates a new ID. The response always includes `X-Correlation-ID`.

## Notes

This is an educational in-memory sample; data resets when the application restarts. The OpenAPI file is a static export for Postman import. Regenerate and compare it with the live Swagger document whenever routes or DTOs change.
