# Day 14 — File Uploads

.NET 8 educational API demonstrating two upload paths: public menu photographs and private delivery confirmations.

## Run

```powershell
dotnet restore
dotnet run
```

Swagger is available in Development.

## Storage and validation

- `IFileStorage` has a scoped `LocalFileStorage` implementation.
- Files are written outside `wwwroot` to `../Day14PrivateStorage` by default.
- The storage directory is ignored by Git.
- Stored names are generated GUIDs; client filenames are retained only as display text.
- Validation checks maximum size, extension, declared content type, and file signature.
- Signature inspection uses a read-only stream; the stream is rewound before storage.
- Menu photos: JPEG, PNG, WEBP, maximum 3 MiB.
- Delivery confirmations: JPEG, PNG, PDF, maximum 5 MiB.
- Public menu photos use `Cache-Control: public, max-age=3600`.
- Delivery confirmations use `Cache-Control: private, no-store`.

## Authorization

The sample uses role claims:
- `RestaurantOwner` / `RestaurantManager`: upload menu photos.
- `Courier`: upload delivery confirmations.
- Private confirmation reads are restricted to the record owner or the restaurant staff whose `restaurant_id` claim matches the record.
- Menu photo reads are public.

This project does not include a real identity provider or order database. Configure authentication and replace the demo resource metadata with database-backed order/restaurant ownership checks before production.

## Replacement behavior

The storage API supports deleting a previous object. In a production implementation, persist a stable logical resource key (for example restaurant menu photo), save the new file, atomically update the metadata, then delete the old file after the update succeeds. This sample creates a new upload record for each upload; it does not implement a restaurant-menu replacement endpoint yet.

## Route table

| Method | Route | Access | Purpose |
|---|---|---|---|
| POST | `/api/uploads/menu-photo` | RestaurantOwner / RestaurantManager | Upload menu image |
| POST | `/api/uploads/orders/{orderId}/delivery-confirmation` | Courier | Upload private confirmation |
| GET | `/api/uploads/{id}/menu-photo` | Public | Read menu image |
| GET | `/api/uploads/{id}/delivery-confirmation` | Authorized owner / matching restaurant staff | Read private confirmation |

## Error catalogue

| Code | Meaning |
|---|---|
| `UPLOAD_EMPTY` | Empty file |
| `UPLOAD_TOO_LARGE` | File exceeds the configured size limit |
| `UPLOAD_EXTENSION_NOT_ALLOWED` | Extension is not allowed |
| `UPLOAD_CONTENT_TYPE_INVALID` | Declared content type does not match extension |
| `UPLOAD_SIGNATURE_INVALID` | File signature does not match the declared type |

Upload errors contain no physical storage path.

## Test requests

See `Day14.http`. Add local test fixtures under `samples/` yourself; do not commit sensitive or executable files. The request examples cover valid upload, oversized upload, disallowed extension, and renamed executable signature rejection.

## Security notes

- Never use the original filename as a storage path.
- Keep upload storage outside the web root and out of source control.
- Scan files for malware and consider image re-encoding before public delivery in production.
- Enforce authorization against persisted resource ownership, not just role claims.
- Add database-backed replacement semantics and transactional cleanup before production.
