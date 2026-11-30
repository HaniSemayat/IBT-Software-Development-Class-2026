# Day 60 Exercises — Logging and API Documentation

**Project:** Addis Eats API  
**Module:** 4 — Backend with .NET  
**Day:** 60

This report records the implementation and verification for the eight Day 60 exercises.

## Exercise 1 — Structured logging

**Implementation:** Complete.

Service log calls use structured message templates with named placeholders. String interpolation and concatenation are not used in the OrderService log calls.

Example:

```csharp
_logger.LogInformation(
    "Order {OrderId} created for restaurant {RestaurantId}",
    order.Id,
    order.RestaurantId);
```

Only operational identifiers and non-sensitive business facts are logged.

## Exercise 2 — Category log levels and volume comparison

**Configuration:** Implemented.

- AddisEats: Debug
- Microsoft.AspNetCore: Warning
- Microsoft.EntityFrameworkCore: Warning
- Default: Information

**Measurement:** Record actual line counts after running the API under both configurations. Do not report estimated counts as measured results.

The application currently uses in-memory stores, so EF Core may not emit database activity logs.

Suggested comparison:
1. Run one identical API request with Microsoft.AspNetCore set to Information.
2. Count the framework log lines.
3. Repeat with Microsoft.AspNetCore set to Warning.
4. Record the two counts and explain which framework events were filtered.

## Exercise 3 — Correlation ID propagation

**Implementation:** Complete.

`CorrelationIdMiddleware` validates or generates the correlation ID, returns it in the `X-Correlation-Id` response header, and adds it to a logging scope together with the request path.

The scope surrounds downstream middleware execution, so logs created inside OrderService inherit the correlation ID through the configured logging provider.

## Exercise 4 — Personal information audit

**Implementation:** Logging safeguards applied.

- The audit action filter does not log bound action arguments.
- OrderService log templates do not include customer phone numbers or delivery notes.
- Exception logging does not expose unexpected exception details in API responses.
- Request completion logs use operational request metadata.

**Runtime audit:** Inspect a representative period of actual application logs before recording the final audit result. Confirm that phone numbers, notes, credentials, and tokens are absent.

## Exercise 5 — Response type documentation

**Implementation:** Complete.

Controller actions declare their success and error status codes with `ProducesResponseType`, including the correct response body types such as `OrderDto`, `RestaurantDto`, `PagedResult<RestaurantDto>`, and `ProblemDetails`.

## Exercise 6 — XML documentation and examples

**Implementation:** XML documentation is enabled for the project. Controller summaries and response documentation are included. DTO properties include XML summaries and examples, including CreateOrderRequest fields.

## Exercise 7 — Swagger grouping and API information

**Implementation:** Complete.

- OpenAPI title: Addis Eats API
- Version: v1
- Orders controller tag: Orders
- Restaurants controller tag: Restaurants

The Swagger document groups all six API routes under their respective controller tags.

## Exercise 8 — OpenAPI export and Postman

**Export:** Complete.

The generated specification is available at:

`Project/AddisEats.Api/docs/openapi.json`

It contains all six expected routes.

**Postman verification:** Import the collection file `AddisEats-Day60.postman_collection.json`, start the API locally, run the requests, and record any failures and their causes. The collection is prepared for import; execution results should only be recorded after running it.

## Submission checklist

- [x] Structured service log templates
- [x] Category log-level configuration
- [x] Correlation ID logging scope
- [x] Personal-data logging safeguards
- [x] Response type annotations
- [x] XML documentation and DTO examples
- [x] Swagger controller tags and API information
- [x] OpenAPI JSON exported
- [ ] Record measured log-volume comparison
- [ ] Complete runtime log privacy audit
- [ ] Import and execute Postman collection; record actual results
