# Day 63 – Exercise 1: API Security Threat Model

## Project
Addis Eats REST API – ASP.NET Core Web API

## 1. What can I reach without a token?

The following endpoints are intentionally public:

- POST `/api/v1/auth/register`
- POST `/api/v1/auth/login`
- POST `/api/v1/auth/refresh`
- POST `/api/v1/auth/logout`
- GET `/api/v1/restaurants`
- GET `/api/v1/restaurants/{id}`
- GET `/api/v1/restaurants/{id}/menu`

These endpoints support account creation, authentication, token management, and public restaurant browsing.

Order operations and restaurant menu management require authentication and appropriate authorization.

The development diagnostics endpoint is not intended for production and is available only in the Development environment.

## 2. What happens with the wrong token?

A valid Courier token cannot manage restaurant menus because those operations require the Restaurant role and the VerifiedRestaurant policy.

An authenticated user without the required permission receives HTTP 403 Forbidden.

Invalid or expired authentication tokens should receive HTTP 401 Unauthorized.

## 3. What happens if I change an ID?

Order endpoints retrieve the requested order and perform resource-based authorization before returning or modifying it.

A user attempting to access another customer's order must not receive access merely by changing the order ID.

Restaurant menu operations also check restaurant ownership.

Existing resource authorization handlers provide protection against Broken Object Level Authorization (BOLA).

## 4. What happens if I send extra fields?

The API uses request DTOs instead of binding database entities directly.

System.Text.Json is configured with UnmappedMemberHandling.Disallow. Unexpected JSON properties are rejected rather than silently bound.

For example, registration must not allow a client to assign itself the Restaurant role, and order creation must not accept client-controlled totals or payment status.

The authenticated identity supplies the customer ID and phone number used by the order controller.

## 5. What happens if I send too much?

Restaurant pagination currently clamps the requested limit to a maximum of 100.

However, request body size limits, collection-size validation, and rate limiting need additional protection.

Day 63 introduces a 2 MB request body limit, collection validation, and endpoint rate limits.

## 6. What information do errors reveal?

The exception middleware returns sanitized error responses.

Unexpected exceptions return a generic HTTP 500 response and a trace ID. Detailed exception information is written to server logs rather than returned to clients.

Validation errors return structured problem details.

Production diagnostics and sensitive internal information must not be exposed.

## OWASP API Security Top 10 Assessment

| Risk | Assessment |
|---|---|
| API1 – Broken Object Level Authorization | Resource-based authorization handlers implemented in Day 62. |
| API2 – Broken Authentication | Password hashing, JWT validation, short-lived access tokens, and refresh-token rotation implemented. |
| API3 – Broken Object Property Level Authorization | Request DTOs and strict JSON property handling restrict client-controlled properties. |
| API4 – Unrestricted Resource Consumption | Pagination limits exist; request-size limits, collection limits, and rate limiting are added in Day 63. |
| API5 – Broken Function Level Authorization | Role-based authorization, fallback authentication, and verified restaurant policies implemented. |
| API6 – Unrestricted Access to Sensitive Business Flows | Authentication and authorization protect core order and menu operations; additional abuse controls are added in Day 63. |
| API7 – Server-Side Request Forgery | No external URL-fetching feature is currently implemented. Review if such functionality is introduced. |
| API8 – Security Misconfiguration | HTTPS, HSTS, CORS restrictions, and security response headers are addressed in Day 63. |
| API9 – Improper Inventory Management | API documentation and endpoint inventory must be maintained as the API evolves. |
| API10 – Unsafe Consumption of APIs | No external payment provider is currently integrated. Validate third-party responses when integrations are introduced. |

## Conclusion

The Addis Eats API already contains important authentication, authorization, DTO, and error-handling protections. Day 63 strengthens its transport security, input limits, configuration, and abuse protection.

The application currently uses in-memory data stores and is a learning project, not a production payment platform.