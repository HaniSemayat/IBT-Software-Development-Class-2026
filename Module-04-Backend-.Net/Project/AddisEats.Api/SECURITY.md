# Addis Eats API – Day 63 Security Review

## Security scope

This document records the security review and controls implemented for the Addis Eats API. The project is an educational demonstration using in-memory data stores. It is not a production payment or ordering platform.

## 1. Threat model

### 1. Which endpoints can be accessed without authentication?

The four authentication endpoints (`register`, `login`, `refresh`, and `logout`) are anonymous by design. Restaurant browsing endpoints (`GET /api/v1/restaurants`, `GET /api/v1/restaurants/{id}`, and `GET /api/v1/restaurants/{id}/menu`) are also public. The fallback authorization policy protects other endpoints unless they explicitly allow anonymous access.

### 2. What happens when a user with the wrong role accesses an endpoint?

Role-based and policy-based authorization reject unauthorized operations. For example, only a Customer can create an order, and only a verified Restaurant user can manage its menu. An authenticated user without the required permission receives 403 Forbidden.

### 3. What happens when a user changes an order ID?

The API loads the requested order and applies resource-based authorization before returning or changing it. A user who does not own or have permission for that order receives 403 Forbidden. A nonexistent order returns 404 Not Found. Because lookup happens before authorization, the response difference can reveal whether an order ID exists; this remains a potential object-enumeration concern.

### 4. What happens when a client submits extra fields?

JSON unmapped-member handling is configured as `Disallow`. Unexpected properties such as `role`, `customerId`, `totalEtb`, and `isPaid` are rejected instead of being silently bound. Registration assigns the Customer role on the server. Order totals and customer identity are derived by server-side logic.

### 5. Can a client submit excessive data?

The API limits request bodies to 2 MB, limits order item collections to 50 entries, limits area filters to 10 entries, and caps restaurant page size at 100. Authentication and order endpoints also have rate limits. These controls reduce, but do not eliminate, resource-exhaustion risks.

### 6. Do errors expose internal information?

The exception middleware returns generic messages for unexpected server errors and includes a trace ID for support correlation. Detailed exceptions are written to server logs. Not-found exceptions use application-defined messages, so those messages must remain free of secrets and internal implementation details.

## 2. OWASP API Security Top 10 assessment

1. **API1 – Broken Object Level Authorization (BOLA):** Resource-based authorization checks order and restaurant ownership, but lookup-before-authorization can reveal whether an object exists.
2. **API2 – Broken Authentication:** Password hashing, JWT validation, and refresh-token rotation are implemented; users and refresh tokens are currently stored in memory, so persistence and production session controls remain future work.
3. **API3 – Broken Object Property Level Authorization:** Request DTOs restrict writable properties and unknown JSON fields are rejected, preventing clients from assigning server-controlled fields.
4. **API4 – Unrestricted Resource Consumption:** Request-body, collection, pagination, and rate limits reduce excessive resource use; production monitoring and infrastructure-level limits are still needed.
5. **API5 – Broken Function Level Authorization:** A fallback authenticated-user policy, role restrictions, verified-restaurant policy, and resource authorization protect restricted functions.
6. **API6 – Unrestricted Access to Sensitive Business Flows:** Order creation requires the Customer role and relevant endpoints are rate-limited; real-world abuse monitoring and business-specific fraud controls are not implemented.
7. **API7 – Server Side Request Forgery (SSRF):** The current API does not fetch user-supplied URLs; future external integrations must validate destinations and restrict outbound network access.
8. **API8 – Security Misconfiguration:** Swagger is limited to Development, CORS uses configured origins and explicit methods/headers, and security headers and HTTPS protections are configured; deployment settings still require environment-specific review.
9. **API9 – Improper Inventory Management:** API routes are versioned under `/api/v1` and documented through Swagger and HTTP request files; a formal production API inventory and deprecation process remain future work.
10. **API10 – Unsafe Consumption of APIs:** No payment provider or other third-party API is integrated; future integrations must validate responses, enforce timeouts, and handle upstream failures safely.

## 3. Security controls implemented

- JWT issuer, audience, lifetime, and signing-key validation.
- Password hashing using ASP.NET Core PasswordHasher.
- Hashed refresh-token storage and token rotation.
- Fallback authorization, role authorization, and resource-based authorization.
- Strict JSON handling that rejects unmapped properties.
- CORS allowlist configured through application settings.
- Request-body limit of 2 MB.
- Maximum 50 order items per request.
- Maximum 10 area filters.
- Restaurant page size capped at 100.
- Authentication rate limit: 5 requests per minute per remote IP.
- Order rate limit: 10 requests per minute per authenticated subject.
- Security response headers and HTTPS/HSTS configuration.
- Generic unexpected-error responses with trace IDs.

## 4. Configuration and secrets

The JWT signing key is stored in .NET User Secrets during local development. It must not be committed to source control or placed in tracked appsettings files.

For production, provide the signing key through the deployment environment using `Jwt__SigningKey`. Configure production CORS origins through `Cors__AllowedOrigins__0` and any additional indexed origin variables.

The Development CORS allowlist contains `http://localhost:5173`. Replace or supplement it only with the actual trusted frontend origin for the relevant environment.

## 5. Demo limitations

- Users, orders, restaurants, and refresh tokens use in-memory storage.
- Demo seed accounts and passwords are for local learning only.
- The payment endpoint is a demonstration response; no payment provider is connected.
- Production deployment requires persistent storage, secret management, HTTPS configuration, monitoring, and further security testing.

## Real-Time Order Updates

The order SignalR hub is authenticated and exposed at `/hubs/orders`.

### Authorization

- Hub connections require an authenticated user.
- The `Watch(orderId)` method loads the requested order.
- The caller must pass the existing `OrderOperations.Read` resource authorization check before joining the order group.
- Never trust a client-provided order ID as proof of ownership.
- Group membership must not be granted before authorization succeeds.

### Token handling

Browser SignalR clients may supply a JWT through the `access_token` query parameter because browser WebSocket APIs do not support arbitrary authorization headers in the same way as ordinary HTTP clients.

The API accepts this token only for requests under `/hubs`. Production deployments must use HTTPS and must avoid logging access tokens or complete query strings.

### Data minimization

Real-time status messages contain only the order ID and status. Do not broadcast customer details, addresses, phone numbers, payment information, secrets, or access tokens.

### Reliability

SignalR delivery is best-effort and may be missed during disconnection. Clients must retrieve the latest order through the authenticated HTTP API after reconnecting. The database remains the source of truth.

### Deployment

Multiple application instances require a SignalR backplane, such as Redis, or a managed Azure SignalR Service configuration. In-memory group management alone is not sufficient for multi-instance deployments.

## Day 67 - AI Complaint Classification

- AI is disabled by default. Do not enable it until a real provider and credentials are configured.
- Never commit API keys, tokens, passwords, payment information, or secrets.
- Store provider credentials using .NET User Secrets during development or secure environment configuration.
- Complaint access is checked against the associated order.
- Treat all model output as untrusted input. Validate categories and confidence values.
- Use Other and the general support queue when classification is unavailable or unusable.
- Do not log prompts, complaint text, phone numbers, or other personal information.
- The current phone-number sanitizer targets common Ethiopian mobile formats; it is not a complete PII detector.
- Prompt injection cannot be completely prevented. Keep secrets out of prompts and limit the model to classification.
- The current in-memory store and queue are not durable and are not production-ready.

Before production, add durable storage and queues, broader PII detection, access-controlled operational tooling, rate limits, retention controls, and provider-specific security review.
