# Addis Eats API

Permanent capstone project for the IBT Software Development .NET (C#) Backend Track.

Built using ASP.NET Core Web API and .NET 8.

## Features

- Attribute-based routing
- Route constraints
- Restaurant search and filtering
- Multi-value area filtering
- Nullable maximum delivery fee filtering
- Pagination
- Typed API responses
- Orders GET, POST and PATCH endpoints
- CreatedAtAction and HTTP 201 responses
- Consistent paged collection responses
- camelCase JSON serialization
- Null property omission
- String enum serialization
- Dependency injection
- In-memory data stores
- CORS for the React frontend
- Swagger documentation

## Project Structure

```text
AddisEats.Api/
+-- Controllers/
�   +-- RestaurantsController.cs
�   +-- OrdersController.cs
+-- Data/
�   +-- RestaurantStore.cs
�   +-- MenuStore.cs
�   +-- OrderStore.cs
+-- Models/
�   +-- Restaurant.cs
�   +-- MenuItem.cs
�   +-- Order.cs
�   +-- Queries/
�   �   +-- RestaurantQuery.cs
�   +-- Dtos/
�       +-- RestaurantDto.cs
�       +-- OrderDto.cs
�       +-- PagedResult.cs
�       +-- MappingExtensions.cs
+-- Services/
+-- Program.cs
+-- AddisEats.Api.http
+-- README.md
```

## Run the project

Requirements: .NET 8 SDK.

```bash
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:5217
```

Swagger:

`http://localhost:5217/swagger`

## Route Table

| Method | Route | Constraints | Success | Failure |
|---|---|---|---|---|
| GET | `/api/v1/restaurants` | None | 200 | 400 for invalid query binding |
| GET | `/api/v1/restaurants/{id}` | `int`, `min(1)` | 200 | 404 |
| GET | `/api/v1/restaurants/{id}/menu` | `int`, `min(1)` | 200 | 404 |
| GET | `/api/v1/orders/{id}` | `int`, `min(1)` | 200 | 404 |
| POST | `/api/v1/orders` | Request body | 201 | 400 for invalid body binding |
| PATCH | `/api/v1/orders/{id}/status` | `int`, `min(1)` | 200 | 404 |

## Restaurant Query Parameters

The collection endpoint accepts a RestaurantQuery object using `[FromQuery]`.

| Parameter | Type | Default | Description |
|---|---|---|---|
| area | string? | null | Filter by one area |
| areas | List<string> | Empty list | Filter by multiple areas |
| maxFeeEtb | decimal? | null | Maximum delivery fee |
| page | int | 1 | Page number |
| limit | int | 20 | Results per page |

Examples:

`GET /api/v1/restaurants?area=Bole`

`GET /api/v1/restaurants?areas=Bole&areas=Piassa`

`GET /api/v1/restaurants?maxFeeEtb=45`

`GET /api/v1/restaurants?areas=Bole&areas=Piassa&page=1&limit=5`

Repeated `areas` query keys are bound to a list. When no areas are supplied, the list filter is not applied.

## Collection Response

Restaurant collections use the PagedResult envelope:

```json
{
  "data": [],
  "page": 1,
  "pageSize": 20,
  "total": 12
}
```

Results are ordered alphabetically before pagination.

## Restaurant Endpoints

### GET /api/v1/restaurants

Returns restaurants with optional filtering and pagination.

Success: `200 OK`.

### GET /api/v1/restaurants/{id}

Returns a single restaurant DTO.

Success: `200 OK`.

Failure: `404 Not Found` when the restaurant is not found or the route constraint fails.

### GET /api/v1/restaurants/{id}/menu

Returns menu items belonging to an existing restaurant.

Success: `200 OK`, including an empty array when the restaurant exists but has no menu items.

Failure: `404 Not Found` when the restaurant does not exist.

## Order Endpoints

### GET /api/v1/orders/{id}

Returns an order by ID.

Success: `200 OK`.

Failure: `404 Not Found`.

### POST /api/v1/orders

Creates an order.

Example request:

```json
{
  "restaurantId": 1,
  "area": "Bole",
  "qty": 2
}
```

Success: `201 Created`.

The response includes a Location header pointing to the new order resource using CreatedAtAction and nameof(GetOne).

### PATCH /api/v1/orders/{id}/status

Updates an existing order status.

Example request:

```json
{
  "status": "Preparing"
}
```

Success: `200 OK`.

Failure: `404 Not Found`.

## JSON Serialization

Program.cs explicitly configures:

- camelCase property naming
- omission of null properties
- enums serialized as strings

Example enum JSON value: `"Preparing"`.

## Route Constraints

All ID route segments use `:int:min(1)`.

Invalid paths such as `/api/v1/restaurants/abc` and `/api/v1/orders/0` do not match their routes and return 404.

Route constraints determine whether a URL can match an endpoint. They are not business-rule validation.

## Ambiguous Routes

Two routes such as `{id}` and `{slug}` have the same route shape and can produce an AmbiguousMatchException.

Two solutions:

1. Add a constraint, such as `{id:int}`.
2. Use a distinct literal segment, such as `by-slug/{slug}`.

The actual API uses constrained ID routes and distinct resource paths.

## CORS

The `frontend` policy allows:

`http://localhost:5173`

Any HTTP header and method are permitted from that origin.

## Data Storage

This capstone currently uses in-memory data stores. Data is reset when the application restarts.

Restaurant 12 intentionally has no menu items to demonstrate the difference between a missing restaurant and an existing restaurant with an empty menu.

The order store starts with order ID 1 for GET and PATCH demonstrations.

## Future Development

This is the permanent Addis Eats capstone project. Future backend track days will extend this same codebase.

---

# Day 57 - REST API Design

## API route specification

| Method | Path | Purpose | Success | Failures |
|---|---|---|---:|---|
| GET | `/api/v1/restaurants` | List, filter, sort and paginate restaurants | 200 | 400, 422, 500 |
| GET | `/api/v1/restaurants/{id}` | Retrieve one restaurant | 200 | 404, 500 |
| GET | `/api/v1/restaurants/{id}/menu` | Retrieve a restaurant menu | 200 | 404, 500 |
| POST | `/api/v1/orders` | Create an order | 201 | 400, 404, 422, 500 |
| GET | `/api/v1/orders/{id}` | Retrieve one order | 200 | 404, 500 |
| PATCH | `/api/v1/orders/{id}/status` | Update an order status | 204 | 400, 404, 409, 500 |

The POST endpoint returns `201 Created`, the created order representation, and a `Location` header. The PATCH endpoint returns `204 No Content` and does not return a response body.

Authentication, payment processing, and order deletion are not implemented in this version of the capstone.

## Error catalogue

| Code | HTTP status | Meaning |
|---|---:|---|
| `VALIDATION_FAILED` | 400 | A request field is missing, malformed, or invalid |
| `UNKNOWN_QUERY_PARAMETER` | 400 | An unsupported query parameter was supplied |
| `RESTAURANT_NOT_FOUND` | 404 | The restaurant does not exist |
| `ORDER_NOT_FOUND` | 404 | The order does not exist |
| `RESTAURANT_CLOSED` | 409 | The requested operation conflicts with restaurant availability |
| `ORDER_ALREADY_DELIVERED` | 409 | A delivered order cannot be cancelled |
| `AMOUNT_INVALID` | 422 | A business amount is zero or negative |
| `PAYMENT_DECLINED` | 402 | A payment provider declined a payment |
| `INTERNAL_ERROR` | 500 | An unexpected server-side error occurred |

## Query conventions

The restaurant collection accepts `area`, repeated `areas`, `maxFeeEtb`, `page`, `limit`, and `sort`.

Unknown query parameters are rejected with HTTP 400 and code `UNKNOWN_QUERY_PARAMETER`. The default page is 1, the default limit is 20, and the maximum limit is 100. A larger requested limit is capped at 100.

Supported sort fields are `name`, `-name`, `deliveryFeeEtb`, and `-deliveryFeeEtb`. A leading minus indicates descending order.

## Error response convention

Errors use a ProblemDetails-style response with `type`, `title`, `status`, `detail`, `instance`, and a machine-readable `code`. Validation responses may additionally include an `errors` object keyed by field name.

## Versioning and resource design

All endpoints use `/api/v1`. Collections use plural nouns, identifiers are placed in path segments, and collection filters are placed in the query string. Nested resources are limited to the direct relationship between a parent and its child.

---

# Day 58 - Validation and Error Handling

## Validation layers

The API uses the following validation layers:

1. Route constraints reject invalid URL identifiers.
2. Model binding rejects values that cannot be converted to declared types.
3. Data annotations validate request fields and collect field errors.
4. Services enforce business rules that depend on current data and state.
5. Domain data validation protects server-owned menu prices and delivery fees.

Expected request failures are returned as ProblemDetails. Unexpected exceptions are handled by one global middleware.

## Request validation

`CreateOrderRequest` validates:

- Positive restaurant ID.
- Supported delivery area.
- Ethiopian mobile number.
- At least one order item.
- Item quantities between 1 and 50.
- Notes length.
- Scheduled-order cross-field rules.

`UpdateOrderStatusRequest` accepts only supported order statuses.

The API uses `EthiopianMobileAttribute` to accept:

- `09xxxxxxxx`
- `07xxxxxxxx`
- `+2519xxxxxxxx`
- `+2517xxxxxxxx`

The `EtbAmountAttribute` accepts positive decimal values with no more than two decimal places.

## Server-side money calculation

The client sends menu item identifiers and quantities only.

The client does not send:

- `subtotalEtb`
- `deliveryFeeEtb`
- `totalEtb`
- Menu item prices

The service retrieves menu prices and the restaurant delivery fee from server-owned data.

It calculates:

`subtotalEtb = sum(menu item price * quantity)`

`totalEtb = subtotalEtb + deliveryFeeEtb`

Unknown JSON properties are rejected. A client-supplied `totalEtb` therefore produces a validation failure instead of changing an order price.

## Business rules

`IOrderService` returns `Result<Order>` for expected failures.

The service checks:

- Restaurant existence.
- Restaurant open state.
- Menu item existence.
- Menu item ownership by the selected restaurant.
- Maximum five open orders per phone number.

Expected failures do not use exceptions.

## Global exception handling

`ExceptionHandlingMiddleware` is registered before the other middleware.

It logs the exception once, maps known exception types to HTTP status codes, and returns a generic ProblemDetails response.

The response includes a `traceId` that support staff can use to locate the corresponding server log.

Unexpected exceptions return `500 INTERNAL_ERROR`. The exception message and stack trace are never returned to the client.

The development-only diagnostics controller is excluded from Swagger and returns 404 outside Development.

## Error response shape

Every generated ProblemDetails response includes:

- `type`
- `title`
- `status`
- `detail`
- `instance`
- `code`
- `traceId`

Validation errors may additionally include an `errors` dictionary.

## Day 58 routes

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/v1/restaurants` | Search restaurants |
| GET | `/api/v1/restaurants/{id}` | Get restaurant |
| GET | `/api/v1/restaurants/{id}/menu` | Get menu |
| GET | `/api/v1/orders/{id}` | Get order |
| POST | `/api/v1/orders` | Place multi-item order |
| PATCH | `/api/v1/orders/{id}/status` | Update order status |

## Order request example

```json
{
  "restaurantId": 1,
  "area": "Bole",
  "phone": "0911234567",
  "items": [
    { "menuItemId": 1, "qty": 2 },
    { "menuItemId": 2, "qty": 1 }
  ],
  "notes": "Please call on arrival"
}
```

There is intentionally no monetary total in the request.

## Day 58 error catalogue

| Code | Status | Meaning |
|---|---:|---|
| `VALIDATION_FAILED` | 400 | Invalid request fields or JSON |
| `RESTAURANT_NOT_FOUND` | 404 | Restaurant does not exist |
| `RESTAURANT_CLOSED` | 409 | Restaurant cannot currently accept orders |
| `MENU_ITEM_NOT_IN_RESTAURANT` | 422 | Menu item belongs to another restaurant |
| `TOO_MANY_OPEN_ORDERS` | 409 | Phone number already has five open orders |
| `PAYMENT_DECLINED` | 402 | Payment provider declined the payment |
| `UPSTREAM_DOWN` | 503 | Required external service is unavailable |
| `INTERNAL_ERROR` | 500 | Unexpected server-side failure |

Additional infrastructure codes include `ORDER_NOT_FOUND`, `MENU_ITEM_NOT_FOUND`, `ORDER_ALREADY_DELIVERED`, `UNKNOWN_QUERY_PARAMETER`, `ROUTE_NOT_FOUND`, `BAD_ARGUMENT`, and `FORBIDDEN`.

## Day 58 runtime evidence

The actual response bodies for all eight main catalogue codes are recorded in:

`Day-58/Exercises/README.md`

The development-only diagnostics endpoints are test tools, not payment or gateway integrations. They verify the exception-to-ProblemDetails mappings until those integrations exist.

## Day 58 — Validation & Error Handling

### Validation layers

The API applies validation at multiple levels:

1. **Route constraints:** invalid route values do not match the route and return 404.
2. **Model binding:** malformed request values are rejected with 400.
3. **DataAnnotations:** required fields, lengths, ranges, and formats are validated before controller execution.
4. **Business validation:** service-level rules return explicit `Result<T>` failures such as missing restaurants, closed restaurants, invalid menu ownership, and order limits.
5. **Server-held data validation:** ETB prices and delivery fees are validated before calculations. Database constraints would remain the final persistence safeguard when a database is introduced.

### Order request example

```json
{
  "restaurantId": 1,
  "area": "Bole",
  "phone": "0912345678",
  "items": [
    {
      "menuItemId": 1,
      "qty": 2
    }
  ],
  "isScheduled": false
}
```

The request does not accept client-supplied monetary totals. Unknown JSON properties are rejected. The API calculates line totals, subtotal, delivery fee, and final total using server-held values.

### Error responses

Expected service failures use `Result<T>` and `Error`. Controllers translate those failures into ProblemDetails. Unexpected exceptions are handled centrally by `ExceptionHandlingMiddleware`.

Error responses include:

- HTTP status
- Stable application error code
- Human-readable detail
- Request instance
- Trace ID
- Validation field errors when applicable

The global exception middleware maps argument, authorization, not-found, payment, gateway, and unexpected exceptions to appropriate HTTP responses. Internal exception details and stack traces are not returned to clients.

### Development diagnostics

The `/api/v1/dev/errors/{kind}` diagnostic endpoint exercises mapped exception responses during development. It is not intended for production use.

### Verification

Day 58 HTTP verification covered:

| Scenario | HTTP |
|---|---:|
| VALIDATION_FAILED | 400 |
| RESTAURANT_NOT_FOUND | 404 |
| RESTAURANT_CLOSED | 409 |
| MENU_ITEM_NOT_IN_RESTAURANT | 422 |
| TOO_MANY_OPEN_ORDERS | 409 |
| PAYMENT_DECLINED | 402 |
| UPSTREAM_DOWN | 503 |
| INTERNAL_ERROR | 500 |

A client request containing `totalEtb: 1` was rejected with HTTP 400. A normal order for two items priced at 180 ETB each returned HTTP 201 with a server-calculated subtotal of 360 ETB, delivery fee of 45 ETB, and total of 405 ETB.

See `Day-58/Exercises/README.md` for the exercise explanations and complete HTTP response evidence.

---

# Day 60 - Logging and API Documentation

## Swagger and OpenAPI

The API uses Swagger and OpenAPI to describe its endpoints, request
parameters, DTO schemas, and documented response codes.

During Development:

- Swagger UI: `/swagger`
- OpenAPI JSON: `/swagger/v1/swagger.json`
- Committed specification: `docs/openapi.json`

XML documentation generated by the project is included in Swagger.

## Main API routes

| Method | Route | Success | Documented failures |
|---|---|---:|---|
| GET | `/api/v1/restaurants` | 200 | 400, 422 |
| GET | `/api/v1/restaurants/{id}` | 200 | 404 |
| GET | `/api/v1/restaurants/{id}/menu` | 200 | 404 |
| GET | `/api/v1/orders/{id}` | 200 | 404 |
| POST | `/api/v1/orders` | 201 | 400, 404, 409, 422 |
| PATCH | `/api/v1/orders/{id}/status` | 204 | 400, 404, 409 |

POST returns the newly created order and a Location header.
PATCH returns 204 No Content without a response body.

## Example order request

```json
{
  "restaurantId": 14,
  "area": "Bole",
  "phone": "0911234567",
  "items": [
    {
      "menuItemId": 1,
      "qty": 2
    }
  ],
  "isScheduled": false
}
```

The API calculates prices and totals using its own restaurant and menu data.

## Error catalogue

| Code | HTTP status | Meaning |
|---|---:|---|
| `VALIDATION_FAILED` | 400 | Invalid request data |
| `UNKNOWN_QUERY_PARAMETER` | 400 | Unsupported query parameter |
| `RESTAURANT_NOT_FOUND` | 404 | Restaurant does not exist |
| `ORDER_NOT_FOUND` | 404 | Order does not exist |
| `MENU_ITEM_NOT_FOUND` | 404 | Menu item does not exist |
| `RESTAURANT_CLOSED` | 409 | Restaurant cannot accept orders |
| `TOO_MANY_OPEN_ORDERS` | 409 | Customer reached the open-order limit |
| `ORDER_ALREADY_DELIVERED` | 409 | Delivered order cannot be cancelled |
| `MENU_ITEM_NOT_IN_RESTAURANT` | 422 | Menu item belongs to another restaurant |
| `AMOUNT_INVALID` | 422 | Invalid delivery fee amount |
| `INTERNAL_ERROR` | 500 | Unexpected server-side error |

Clients should use the stable machine-readable `code` field rather than
depending on human-readable error messages.

## Structured logging

The API uses `ILogger<T>` and structured message templates.

Example:

```csharp
_logger.LogInformation(
    "Order {OrderId} placed for {TotalEtb} ETB in {Area}",
    order.Id,
    order.TotalEtb,
    order.Area);
```

Named properties are used instead of string interpolation or concatenation.

### Logging levels

| Level | Intended use |
|---|---|
| Trace | Very detailed diagnostic information |
| Debug | Developer diagnostics |
| Information | Normal application events |
| Warning | Handled unexpected situations and slow requests |
| Error | Failed operations and unhandled request exceptions |
| Critical | Application-wide failures |

### Request logging

`RequestTimingMiddleware` records:

- HTTP method
- Request path
- Final response status
- Elapsed time
- Correlation ID

Requests taking longer than one second are logged at Warning level.
Normal completed requests are logged at Information level.

### Correlation IDs

`CorrelationIdMiddleware` makes the correlation ID available in the
response header and logging scope.

The logging scope contains:

- `CorrelationId`
- `Path`

This helps associate log entries generated during the same request.

### Privacy and security

Logs must not contain passwords, API keys, access tokens, complete request
bodies, payment details, connection strings, or unnecessary personal data.

Customer phone numbers and delivery notes must not be written to logs.
Use resource identifiers and non-sensitive operational information instead.

### Current implementation limitations

This capstone currently uses in-memory stores. It does not yet have a
database connection or a real payment gateway. Database outage and
payment-provider logging policies will apply to future integrations.

## Postman verification

1. Start the API in Development.
2. Open `/swagger/v1/swagger.json`.
3. Import `docs/openapi.json` into Postman.
4. Check that all six main API routes appear.
5. Inspect the request and response schemas.
6. Test successful and unsuccessful responses.
7. Compare the documented contract with actual API behavior.


<!-- DAY-60-CAPSTONE -->
## Day 60 Capstone — Logging and API Documentation

### API overview

Addis Eats exposes REST endpoints for restaurant discovery, menu retrieval, and customer order management.

**OpenAPI document:** `docs/openapi.json`  
**Swagger UI (Development):** `/swagger`  
**Specification:** OpenAPI v1

### Route table

| Method | Route | Success response |
|---|---|---|
| GET | `/api/v1/orders/{id}` | 200 — OrderDto |
| POST | `/api/v1/orders` | 201 — OrderDto |
| PATCH | `/api/v1/orders/{id}/status` | 204 — No content |
| GET | `/api/v1/restaurants` | 200 — PagedResult<RestaurantDto> |
| GET | `/api/v1/restaurants/{id}` | 200 — RestaurantDto |
| GET | `/api/v1/restaurants/{id}/menu` | 200 — MenuItemDto collection |

### Logging policy

1. Use structured message templates with named placeholders. Do not concatenate values or interpolate strings in log calls.
2. Use `Information` for normal business events, `Warning` for unexpected or rejected conditions, and `Error` for unhandled failures.
3. Configure application logs at `Debug`; configure Microsoft and Entity Framework Core categories at `Warning` unless troubleshooting requires a temporary increase.
4. Include the correlation ID on request-related log events through the logging scope established by `CorrelationIdMiddleware`.
5. Never log customer phone numbers, delivery notes, credentials, API keys, tokens, or complete request bodies.
6. Log identifiers and operational facts only when needed. Do not log bound controller action arguments.
7. Log request completion once in `RequestTimingMiddleware`; log unhandled exceptions in `ExceptionHandlingMiddleware`.

### Log category configuration

The application uses `appsettings.json` to configure category levels:

- `AddisEats`: Debug
- `Microsoft.AspNetCore`: Warning
- `Microsoft.EntityFrameworkCore`: Warning
- Default: Information

### Documentation and verification

- Controllers are grouped using OpenAPI tags: `Orders` and `Restaurants`.
- Controller actions declare their expected response status codes and response body types.
- XML summaries and response documentation are included.
- DTO properties include realistic XML examples.
- The generated OpenAPI document is committed at `docs/openapi.json`.

### Implementation note

The current application uses in-memory data stores. It does not claim to have a production database or payment gateway integration.

## Day 62 � Authorization and Protected Routes

### 401 versus 403

- **401 Unauthorized:** the request has no valid authenticated identity (missing, invalid, or expired token).
- **403 Forbidden:** the caller is authenticated but lacks permission. Authorization failures use `Forbid()`, not `Unauthorized()`.
- A missing order is returned as 404 before resource authorization. This avoids disclosing whether an inaccessible order exists.

### Permission matrix

| Operation | Anonymous | Customer | Restaurant | Courier |
|---|---|---|---|---|
| Browse restaurants and menus | Yes | Yes | Yes | Yes |
| Place an order | No | Yes | No | No |
| Read an order | No | Own only | Own restaurant | Assigned only |
| Cancel an order | No | Own only | Own restaurant | No |
| Update order status | No | No | Own restaurant | Assigned only |
| Create/edit menu items | No | No | Own restaurant, verified | No |
| View payment details | No | Own only | Own restaurant | No |

### Authorization implementation

- Controller-level `[Authorize]` protects API controllers by default.
- Public authentication and restaurant/menu browsing actions use explicit `[AllowAnonymous]`.
- The fallback policy requires an authenticated user unless an endpoint explicitly opts out.
- Menu writes require the Restaurant role, the `VerifiedRestaurant` policy (`verified=true`), and ownership of the target restaurant.
- Order resource authorization uses separate customer, restaurant, and courier handlers. Multiple handlers can satisfy the same operation requirement when one of their independent rules succeeds.
- Order operations include Read, Cancel, UpdateStatus, and ViewPaymentDetails.

### Demo limitations

The current stores are in-memory demonstration stores. Payment details are a placeholder and no payment provider is integrated. Replace demo data and identity storage before production deployment.

---

# Day 65 - Email and Notifications

## Architecture

The capstone separates order events from notification delivery.

1. `OrderService` validates and stores an order.
2. It publishes an `OrderPlaced` event to an in-memory event queue.
3. The order endpoint returns `201 Created` without waiting for message delivery.
4. A separate Development-only processor handles queued events.
5. `NotificationDispatcher` selects compatible registered channels.

The order service has no dependency on email or SMS delivery.

## Email contracts and templates

- `EmailMessage` contains recipient, subject, HTML body, and plain-text body.
- `IEmailSender.SendAsync` returns `Result<string>`.
- `FileEmailSender` writes `.eml` files to a private local outbox.
- HTML and plain-text templates are stored separately under `Notifications/Templates`.
- HTML substitutions are encoded before insertion.
- Subject values are cleaned to prevent header injection.

## Development safety

This implementation is file-based only. It does not connect to SMTP, an email API, or an SMS gateway.

Development email recipients must use `example.com`. Generated email and SMS outboxes are stored under the local application data directory and are excluded from Git.

Sanitized sample messages are committed under `docs/day-65/`.

## Notification channels

The API registers file-based email and SMS implementations through `INotificationChannel`. The dispatcher receives all registered implementations through dependency injection and checks `CanHandle` before delivery.

## Formatting

- ETB amounts use two decimal places and the `ETB` suffix.
- UTC timestamps are converted to Addis Ababa local time.
- Order references use `AE-` followed by a four-digit order ID.

## Retry and failure handling

Transient timeouts, HTTP 429, and HTTP 503 failures are eligible for exponential retry. Permanent failures are not retried. Delivery stops after five attempts, and permanent or exhausted failures are recorded in the development dead-letter store.

Each logical notification receives an idempotency key.

## Current event coverage

| Event | Customer | Restaurant | Courier |
|---|---|---|---|
| Order placed | Email | Email | � |
| Order accepted | Not implemented | � | � |
| Order rejected | Not implemented | � | � |
| Courier assigned | Not implemented | � | Not implemented |
| Out for delivery | Not implemented | � | � |
| Delivered | Not implemented | Not implemented | � |
| Order cancelled | Not implemented | Not implemented | Not implemented |
| Payment failed | Not implemented | � | � |

Only `OrderPlaced` is currently raised by the capstone. The other rows are planned notification behavior, not implemented events.

## Development processing

In the Development environment, process pending order events with:

`POST /api/v1/dev/notifications/process`

The endpoint is available in Swagger during Development and returns 404 outside the Development environment. It is a manual demonstration mechanism, not a background worker. It is a manual demonstration mechanism, not a background worker. Background jobs are deferred to Day 68.

## Current limitations

The project still uses in-memory order, event, preference, and dead-letter stores. Events and preferences are not durable across application restarts. Notification preferences are modeled separately; persistent preference enforcement, quiet-hour scheduling, and production provider integration remain future work.

## Day 66 - WebSockets and Real-Time Order Updates

The Addis Eats API now includes a SignalR-based real-time order status notification design.

### Backend implementation

- Secured SignalR `OrderHub` at `/hubs/orders`.
- JWT authentication for hub connections.
- Order-specific groups using `order-{orderId}`.
- Authorization before a customer or permitted user joins an order group.
- Status-change notifications containing only the order ID and status.
- Best-effort real-time broadcasting from the order service.

### Client integration

See `docs/day-66/react-live-order-status.md` for the React SignalR client guide, automatic reconnection, group rejoining, and HTTP refetch strategy.

### Reliability

The database and normal HTTP API remain the source of truth. SignalR is a best-effort notification channel. Email and SMS notifications remain separate.

### Scaling

A multi-instance deployment requires a SignalR backplane such as Redis or Azure SignalR Service.
