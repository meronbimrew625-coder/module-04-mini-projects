# Day-09 — Middleware Capstone (Week 12)

A .NET 8 Web API demonstrating three custom middleware components, an MVC action filter,
a short-circuiting `Map` branch, and a deliberately documented request pipeline.

## Run it

```powershell
dotnet restore
dotnet run
```

Use the HTTPS URL printed by `dotnet run`. The sample API key is `day09-demo-key`.
It is deliberately stored in `appsettings.json` for learning only. Never commit a real key;
use user secrets or a secure secret store in a real application.

## Components

| Component | Responsibility |
|---|---|
| `ExceptionHandlingMiddleware` | First middleware; catches downstream exceptions and returns safe ProblemDetails without stack traces. |
| `CorrelationIdMiddleware` | Accepts a valid GUID from `X-Correlation-ID` or generates one; stores it in `HttpContext.Items` and returns it in the response header. |
| `RequestTimingMiddleware` | Logs method, path, status, elapsed milliseconds and correlation ID; uses Warning at/above configured threshold. |
| `ApiKeyMiddleware` | Protects only the `/api/secure` branch; returns 401 and does not call the next delegate when the key is absent/invalid. |
| `AuditActionFilter` | Logs MVC action start and finish with the correlation ID. |

### Middleware constructor rule

No scoped service is injected into any middleware constructor. The middleware constructors
use `RequestDelegate`, `ILogger<T>`, `IConfiguration`, and `IOptions<RequestTimingOptions>`.
If a middleware later needs a scoped service, inject it into `InvokeAsync` rather than the
constructor, or resolve it from the request scope carefully.

## Canonical pipeline order

| Order | Component | Why it is here |
|---:|---|---|
| 1 | `ExceptionHandlingMiddleware` | Must wrap every later component to catch downstream exceptions. |
| 2 | `CorrelationIdMiddleware` | Establishes the ID before timing, routing, branch middleware or endpoints. |
| 3 | `RequestTimingMiddleware` | Measures the complete downstream request and logs the correlation ID. |
| 4 | Swagger (Development only) | Exposes API documentation during development. |
| 5 | `UseHttpsRedirection` | Redirects insecure requests. |
| 6 | `UseRouting` | Selects the endpoint and establishes route data. |
| 7 | `Map("/api/secure", ...)` + `ApiKeyMiddleware` | Applies the API-key check only to the secure branch. |
| 8 | `MapControllers` | Executes public controller endpoints. |
| Future | `UseRateLimiter` | Add after routing and before authentication/authorization/endpoints. |
| Future | `UseAuthentication` | Add after routing and before authorization. |
| Future | `UseAuthorization` | Add after authentication and before endpoint execution. |

The future components are intentionally commented in `Program.cs`:

```csharp
// app.UseRateLimiter();       // After routing; before authentication/authorization.
// app.UseAuthentication();    // After routing; before authorization.
// app.UseAuthorization();     // After authentication; before endpoint execution.
```

When enabling them, configure the required services and policies first. Keep the exception
middleware first and correlation middleware immediately after it.

## Short-circuit proof

The API key middleware is installed inside the `Map("/api/secure", ...)` branch.
Try `GET /api/secure/secure/report` without `X-API-Key`:

- Response: `401 Unauthorized`.
- Response body includes the correlation ID.
- Log includes `API key rejected ... Controller execution short-circuited.`
- There must be no `SECURE CONTROLLER ACTION EXECUTED.` log line.

Then send `X-API-Key: day09-demo-key`. The response is `200`, and the controller log line
appears. This proves the invalid-key request was stopped before controller execution.

## Test requests

The companion `Day-09-Middleware-Capstone.http` file contains requests for:
- normal health response;
- caller-supplied correlation ID;
- missing API key (401);
- valid API key (200);
- unhandled exception (500 ProblemDetails);
- slow response (Warning timing log).

For `/api/fail`, the response is a ProblemDetails document with `correlationId`.
The stack trace is written only to server logs through the exception logger, never returned
to the client.

## Example log output

The following are representative expected log lines (durations and generated IDs vary).
They are included as the requested comparison record; run the project locally to capture
your machine's exact timestamps and duration values.

### Correctly ordered pipeline

```text
info: CorrelationIdMiddleware[0]
      Correlation ID established: 11111111-1111-1111-1111-111111111111
info: DiagnosticsController[0]
      Health controller action executed.
info: RequestTimingMiddleware[0]
      HTTP GET /api/health returned 200 in 18ms. CorrelationId: 11111111-1111-1111-1111-111111111111
```

For a rejected secure request:

```text
info: CorrelationIdMiddleware[0]
      Correlation ID established: 22222222-2222-2222-2222-222222222222
warn: ApiKeyMiddleware[0]
      API key rejected for /secure/report. Controller execution short-circuited.
info: RequestTimingMiddleware[0]
      HTTP GET /api/secure/secure/report returned 401 in 4ms. CorrelationId: 22222222-2222-2222-2222-222222222222
```

For an exception response:

```text
fail: ExceptionHandlingMiddleware[0]
      Unhandled exception. CorrelationId: 33333333-3333-3333-3333-333333333333
info: RequestTimingMiddleware[0]
      HTTP GET /api/fail returned 500 in 7ms. CorrelationId: 33333333-3333-3333-3333-333333333333
```

### Deliberately reordered pipeline — diagnostic comparison

To demonstrate why order matters, temporarily move `RequestTimingMiddleware` before
`ExceptionHandlingMiddleware` and run the same `/api/fail` request:

```csharp
app.UseMiddleware<RequestTimingMiddleware>();   // deliberately wrong
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();
```

Representative output:

```text
info: RequestTimingMiddleware[0]
      HTTP GET /api/fail returned 200 in 3ms. CorrelationId: unavailable
fail: ExceptionHandlingMiddleware[0]
      Unhandled exception. CorrelationId: 33333333-3333-3333-3333-333333333333
```

Why this is wrong: the timing middleware is outside the exception handler and observes the
exception escaping before the handler writes the 500 response. Its `finally` block therefore
sees the default 200 status and has no correlation ID yet. The exception handler can still
produce the correlated 500 response, but the timing log is misleading. Restore the canonical
order in `Program.cs` after the experiment.

## Self-check before submission

- [ ] No scoped service is injected into a middleware constructor.
- [ ] Exception middleware is registered first.
- [ ] Correlation ID is returned in every response header, including errors.
- [ ] Error ProblemDetails body includes `correlationId` and no stack trace.
- [ ] Timing log includes status, duration and correlation ID; slow requests use Warning.
- [ ] Invalid API key short-circuits the secure branch; controller does not run.
- [ ] Audit filter logs action start and finish.
- [ ] Pipeline order matches the table; future rate limiter/authentication/authorization lines remain commented.
- [ ] Run the correct and reordered experiments and replace/augment the representative logs above
      with your actual console output before final submission.
