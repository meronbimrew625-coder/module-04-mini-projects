# Day 13 — API Security Capstone

.NET 8 security-pass scaffold for the AddisEats API.

## Run locally (PowerShell)

```powershell
$env:Jwt__SigningKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet restore
dotnet run
```

The key is generated for this local process only and is not written to the repository. Set a stable secret through your deployment secret manager for a real environment. Configure `Cors:AllowedOrigins` with the exact HTTPS origins used by your frontend.

## What is covered

- Explicit CORS origin allow-list from configuration.
- HSTS outside Development; four security headers; Kestrel Server header disabled.
- 64 KB request-body cap; bounded quantity, page and page-size inputs.
- Fixed-window auth and ordering rate limits with `Retry-After`.
- JWT issuer, audience, signature and lifetime validation with 30-second clock skew.
- Fallback authorization policy requiring authentication.
- DTOs omit identity, role, payment and money fields.
- Generic exception response; no request-body or credential logging.
- `SECURITY.md` records the checklist, six threat-model answers, limitations and production actions.

## Important limitation

The login endpoint intentionally returns 501. This sample does not contain a user database or real credential verification. Order creation demonstrates validation and trust boundaries only; it does not persist or charge orders. Do not deploy as-is.

## Git submission

From the repository root, stage only this folder and inspect the staged list:

```powershell
git switch main
git add .\Day-13-API-Security-Capstone\
git status
git commit -m "Add Day-13 API security capstone"
git push origin main
```

Do not stage `.vs`, `bin`, `obj`, or other project folders. Before pushing, inspect repository history for any previously committed secrets. If a key was ever committed, rotate it; deleting the file in a later commit is not enough.
