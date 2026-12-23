# Security review — Week 13 API security capstone

**Review status:** educational security pass / demonstration scaffold. This is not a production penetration test. The login endpoint is intentionally a 501 stub; do not deploy this sample as an authentication system.

## Checklist and findings

- [x] No signing key, password, token, connection string, or other secret is stored in tracked files. `Jwt:SigningKey` is supplied only through environment configuration (`Jwt__SigningKey`) and the app refuses to start if it is absent or shorter than 32 characters.
- [x] If a signing key was ever committed in any branch, tag, fork, CI log, or Git history, treat it as compromised: rotate it immediately, invalidate sessions/tokens, and purge the exposed history where feasible. A normal new commit does **not** remove a secret from history.
- [x] Request DTOs do not expose role, customer ID, paid flag, total, unit price, or permission fields. The order customer identity is read from validated claims. Product price and payment status must be calculated/verified by trusted server-side services.
- [x] CORS uses a specific allow-list from `Cors:AllowedOrigins`; no wildcard origin is enabled.
- [x] HSTS is enabled outside Development. Four response headers are set: `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, and `Permissions-Policy`. Kestrel's `Server` header is disabled and the response header is also removed.
- [x] Request body is capped at 64 KB at Kestrel and by a content-length middleware. Create-order quantity is capped at 20; list page is 1–10,000 and page size is 1–50.
- [x] Login is rate-limited to 5 attempts per minute per IP. Ordering is rate-limited to 10 requests per minute per authenticated identity (IP fallback). Rejections return 429 and a `Retry-After` header.
- [x] Generic exception response contains no stack trace, database/table name, or personal data. The sample avoids logging request bodies, credentials, tokens, phone numbers, or addresses.
- [x] `.http` contains oversized-body, excessive-quantity, excessive-page-size, spoofed-identity/money/role, and CORS-origin test cases.

## Six threat-model answers

1. **What are we protecting?** Account credentials, signing keys, access tokens, customer identity, order ownership, payment state, prices/totals, menu data, and service availability.
2. **Who might attack it?** Unauthenticated internet users, malicious authenticated customers/couriers, compromised accounts, automated credential-stuffing clients, and misconfigured or overly permissive integrations.
3. **How could they attack?** Credential guessing, token theft/replay, mass requests, oversized payloads, parameter tampering, IDOR/cross-account access, malicious origins, and exploiting verbose errors or leaked logs.
4. **What are the trust boundaries?** Browser/mobile client to API; API to identity/token validation; API to database/payment provider; configuration/secrets store to application; and application to logs/monitoring. Client-supplied values are untrusted across the first boundary.
5. **What happens if an attack succeeds?** Account takeover, unauthorized order access or changes, incorrect charges/refunds, disclosure of personal data, service exhaustion, and signing-key compromise that enables forged tokens.
6. **How do we reduce and detect the risk?** Validate allow-listed DTO fields and bounded values, derive identity from claims, calculate money server-side, enforce authorization, HTTPS/HSTS, explicit CORS, rate limits, safe errors, secret management/rotation, dependency updates, and alert on repeated 401/403/429 and unusual traffic without logging sensitive payloads.

## Operational actions before production

- Implement real credential verification with a modern password hash and MFA where appropriate; remove the demo login stub.
- Store secrets in a managed secret store; rotate any key that may have entered Git history. Revoke old tokens and sessions after rotation.
- Add persistent distributed rate limiting, account-based throttling, monitoring, and abuse response. The in-memory limiter here is per process and resets on restart.
- Add real database-backed resource authorization, payment-provider verification, antiforgery protections where cookie auth is used, and automated security tests.
- Verify TLS/HSTS, proxy body limits, CORS origins, and headers in the deployed environment. Add a maximum collection result count to every future collection endpoint.
- Run `git log --all -p` and your hosting provider's secret scanner. If a secret was committed, rotate first; history rewriting alone is not remediation.

## Review limitations

This project is a teaching scaffold, not a complete production API. The login endpoint intentionally returns 501 until connected to a real credential store. Order creation is a validation/security-boundary demonstration and does not persist or charge an order. The in-memory rate limiter is not distributed. Review all future endpoints against this checklist.
