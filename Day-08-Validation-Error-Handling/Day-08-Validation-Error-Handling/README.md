# Day-08 — Validation & Error Handling (Week 12)

ASP.NET Core Web API (.NET 8) demonstrating request validation, business-rule results, and global exception handling across all controllers.

## Run

```powershell
dotnet restore
dotnet run
```

Swagger is enabled in Development. The sample uses in-memory data.

## Validation layers

1. **Transport/model binding:** ASP.NET Core binds JSON, route, and query values.
2. **Data annotations:** every request DTO has required/range/string-length/custom validation messages.
3. **Custom attributes:** `EthiopianMobileAttribute` accepts `09XXXXXXXX` and `+2519XXXXXXXX`; `EtbAmountAttribute` validates ETB decimal ranges.
4. **Object-level rules:** `CreateRestaurantRequest` and `CreateOrderRequest` implement `IValidatableObject`.
5. **Business rules:** services return `Result<T>` for expected failures; controllers translate codes into 4xx ProblemDetails.

## Important money rule

`CreateOrderRequest` contains no `totalEtb` or monetary total. It accepts product IDs and quantities only. The service calculates the total using server-owned product prices plus the restaurant delivery fee. `deliveryFeeEtb` is accepted only when creating a restaurant in this training sample; in a production API, that value should also be admin-controlled and not customer supplied.

## Routes

| Verb | Path | Success | Failure examples |
|---|---|---:|---|
| GET | `/api/v1/restaurants?page=1&limit=10` | 200 | 400 `INVALID_PAGE`, `INVALID_LIMIT` |
| GET | `/api/v1/restaurants/{id:int:min(1)}` | 200 | 404 `RESTAURANT_NOT_FOUND` |
| POST | `/api/v1/restaurants` | 201 | 400 `VALIDATION_FAILED`; 409 `RESTAURANT_NAME_EXISTS` |
| POST | `/api/v1/customers` | 201 | 400 `VALIDATION_FAILED`; 409 `CUSTOMER_MOBILE_EXISTS` |
| GET | `/api/v1/orders?page=1&limit=10` | 200 | 400 `INVALID_PAGE`, `INVALID_LIMIT` |
| GET | `/api/v1/orders/{id:int:min(1)}` | 200 | 404 `ORDER_NOT_FOUND` |
| POST | `/api/v1/orders` | 201 | 400 `VALIDATION_FAILED`, `AMOUNT_LIMIT_EXCEEDED`; 404 `RESTAURANT_NOT_FOUND`, `PRODUCT_NOT_FOUND` |
| PATCH | `/api/v1/orders/{id:int:min(1)}/status` | 200 | 400 `VALIDATION_FAILED`; 404 `ORDER_NOT_FOUND`; 409 `ORDER_STATUS_FINAL` |

## Standard error response

Every error response uses `application/problem+json`, includes a stable `code` and `traceId`, and never includes stack traces or raw exception messages.

```json
{
  "type": "https://httpstatuses.com/400",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "Correct the invalid fields and submit the request again.",
  "instance": "/api/v1/customers",
  "errors": {
    "MobileNumber": [
      "Enter a valid Ethiopian mobile number, for example 0912345678 or +251912345678."
    ]
  },
  "code": "VALIDATION_FAILED",
  "traceId": "0H..."
}
```

## Error catalogue

| Code | HTTP | Trigger |
|---|---:|---|
| `VALIDATION_FAILED` | 400 | One or more annotation/custom validation failures |
| `INVALID_PAGE` | 400 | Page is below 1 |
| `INVALID_LIMIT` | 400 | Limit is outside 1–100 |
| `AMOUNT_LIMIT_EXCEEDED` | 400 | Server-calculated total exceeds the cap |
| `RESTAURANT_NOT_FOUND` | 404 | Restaurant ID does not exist |
| `ORDER_NOT_FOUND` | 404 | Order ID does not exist |
| `PRODUCT_NOT_FOUND` | 404 | Product ID does not exist |
| `RESTAURANT_NAME_EXISTS` | 409 | Duplicate restaurant name |
| `CUSTOMER_MOBILE_EXISTS` | 409 | Duplicate customer mobile |
| `ORDER_STATUS_FINAL` | 409 | Attempt to change delivered/cancelled order |
| `INTERNAL_ERROR` | 500 | Unexpected exception; generic response only |

All expected service failures are returned through `Result<T>`. The global exception middleware is registered first in the pipeline, logs the exception with the request trace ID, and returns generic ProblemDetails without exception details.

## Sample validation rejections

- Invalid phone: `POST /api/v1/customers` with `"mobileNumber": "12345"` → 400 `VALIDATION_FAILED`.
- Invalid ETB delivery fee: `POST /api/v1/restaurants` with a negative or over-limit fee → 400 `VALIDATION_FAILED`.
- Multiple invalid fields: the validation response includes every field error in one `errors` object.
- Invalid product ID: order creation with an unknown product → 404 `PRODUCT_NOT_FOUND`.
- Duplicate restaurant name → 409 `RESTAURANT_NAME_EXISTS`.
- Unexpected exception → 500 `INTERNAL_ERROR` with trace ID; no stack trace or exception message.

## Checklist

- [ ] Every request DTO has custom validation messages.
- [ ] Ethiopian mobile and ETB amount custom attributes are applied.
- [ ] At least one DTO implements `IValidatableObject`.
- [ ] Client cannot submit an order total.
- [ ] Every service method that can fail returns `Result<T>`.
- [ ] Error codes are reachable from real requests.
- [ ] Middleware is first and logs trace IDs.
- [ ] Every error body includes `code` and `traceId`.
- [ ] No exception message or stack trace is returned.
- [ ] `.http` includes rejection cases.
