# Addis Eats API — Day 70 Integration Audit

**Project:** Addis Eats API  
**Module:** 4 — Backend / .NET 8  
**Audit:** Day 70 — Capstone Integration

## Audit method

- **Exists:** The implementation is present in the codebase.
- **Wired:** The implementation is registered and connected to the running application.
- **Tested:** There is recorded runtime or automated test evidence.

A feature is not marked Tested simply because its source code exists.

## 1. Implementation audit

| Day / Capability | Exists | Wired | Tested | Evidence / Finding |
|---|---|---|---|---|
| 51–55: API structure and project setup | Yes | Yes | Yes | ASP.NET Core controller API; project builds and runs. |
| 51–55: Restaurant and menu endpoints | Yes | Yes | Yes | Public discovery and menu endpoints covered by regression tests. |
| 51–55: DTO mapping and dependency injection | Yes | Yes | Yes | Services registered; DTOs protect internal restaurant fields. |
| 56–57: Routing and route constraints | Yes | Yes | Yes | Constrained routes, filtering and pagination implemented. |
| 56–57: Query validation | Yes | Yes | Yes | Unknown query parameters rejected; pagination limits documented. |
| 57–58: DTO and business validation | Yes | Yes | Yes | Validation and business error scenarios documented and exercised. |
| 57–58: Result pattern and error catalogue | Yes | Yes | Yes | Result/error handling and eight HTTP error scenarios documented. |
| 58: Server-calculated order totals | Yes | Yes | Yes | Client-supplied total rejected; server calculates total. |
| 59: Exception, correlation and timing middleware | Yes | Yes | Partial | Correlation ID and middleware implemented; historical timing/log evidence incomplete. |
| 59: API key branch and audit filter | Yes | Yes | Yes | API key rejection/acceptance tested; audit filter registered. |
| 60: Structured logging and privacy safeguards | Yes | Yes | Partial | Structured logging and safeguards exist; complete runtime privacy and volume measurements not recorded. |
| 60: Swagger and OpenAPI | Yes | Yes | Yes | OpenAPI document exists; regeneration required for Day 70 evidence pack. |
| 61: Register, login and refresh rotation | Yes | Yes | Yes | Day 61 smoke report records successful authentication scenarios. |
| 61: Logout and refresh-token revocation | Yes | Yes | Yes | Refresh reuse and post-logout refresh rejected. Existing access JWT remains valid until expiry. |
| 62: Roles and fallback authorization | Yes | Yes | Yes | Fallback policy and role policies registered; authorization smoke tests recorded. |
| 62: Resource authorization | Yes | Yes | Yes | Customer, restaurant and courier handlers implemented; cross-account test exists. |
| 63: HTTPS, CORS and security headers | Yes | Yes | Partial | Middleware and CORS configured; Day 70 pipeline experiment still pending. |
| 63: Request limits and rate limiting | Yes | Yes | Yes | Body limit and rate policies configured; login rate limit covered by Newman. |
| 63: Secure configuration | Yes | Yes | Partial | JWT startup validation and User Secrets support exist; DataAnnotations and broader startup validation need review. |
| 64: Image validation and safe storage | Yes | Yes | Partial | File signature, MIME, extension, size and storage safeguards implemented; automated validator coverage incomplete. |
| 64: Authorized image reads and uploads | Yes | Yes | Partial | Controller authorization implemented; automated upload-validator test not completed. |
| 65: Notification contracts and event publishing | Yes | Yes | Partial | OrderPlaced event and notification queue implemented; full independent listener fan-out not demonstrated. |
| 65: Email and SMS channels | Yes | Partial | Partial | Email processing is wired; SMS channel is registered but order notification dispatch to SMS needs verification. |
| 65: Retry and dead-letter behavior | Yes | Yes | Partial | Retry and dead-letter mechanisms exist; full failure behavior needs runtime verification. |
| 66: Secured SignalR hub | Yes | Yes | Partial | Authenticated hub and resource-authorized group joining implemented; reconnect behavior needs verification. |
| 67: AI client and fallback | Yes | Yes | Partial | Fake/hosted client selection, validation, caching and fallback implemented; live provider not verified. |
| 68: Background notification worker | Yes | Yes | Partial | Bounded in-memory queue and hosted worker registered; event fan-out and failure behavior need verification. |
| 68: Orphan cleanup and daily digest | Yes | Yes | Partial | Hosted jobs registered; digest currently logs a summary rather than sending a production email. |
| 70: Liveness and readiness health checks | No evidence | No evidence | No | Dedicated endpoints not identified in the inspected Program.cs. |

## 2. Confirmed security findings

- `UseCors("frontend")` runs before authentication.
- Authentication runs before authorization.
- `MapInboundClaims = false` preserves the `sub` claim used by resource authorization handlers.
- A fallback authorization policy requires authentication unless an endpoint explicitly permits anonymous access.
- Development-only complaint, concurrency, notification and diagnostic endpoints return 404 outside Development.
- Menu photo reads are intentionally public; uploads require the appropriate restaurant role and policy.
- Order confirmation photo reads are protected by resource authorization.
- Customer order access checks ownership.
- Courier order operations check assignment.
- Restaurant operations check ownership.

No confirmed customer-reachable authorization gap has been identified in the inspected controllers and handlers.

## 3. Known integration gaps

1. Full five-listener OrderPlaced fan-out has not been demonstrated.
2. Order notification processing appears to dispatch email only; SMS wiring needs verification.
3. The bounded in-memory event queue can reject an event when full.
4. Notification queue and dead-letter data are not durable across restarts.
5. Unexpected notification-channel exceptions may interrupt dispatch.
6. Dedicated liveness and readiness health endpoints have not been identified.
7. ValidateOnBuild and ValidateScopes need verification.
8. JwtOptions uses custom startup validation but does not yet use DataAnnotations validation.
9. Strict JSON Schema validation for both restaurant and menu responses remains incomplete.
10. Automated renamed-executable upload validation remains incomplete.
11. Live hosted AI provider integration is not verified.
12. SignalR reconnect behavior needs runtime verification.

## 4. Historical evidence

- Day 61 authentication smoke test: 9 documented scenarios.
- Day 62 authorization smoke test: 23 passed, 0 failed.
- Day 69 Newman regression test: 20 requests, 25 assertions, 0 failures.
- Day 69 repeatability: two consecutive successful runs, with the API restarted between runs.
- Day 69 known test gaps: strict JSON Schema coverage and automated upload-validator coverage.

## 5. Triage

| Priority | Finding | Planned action |
|---|---|---|
| Must fix today | Confirmed customer-reachable unprotected or incorrect endpoint | None confirmed so far; continue audit and runtime verification. |
| Must fix this week | Registered but unused or incorrectly connected integrations | Investigate SMS and event fan-out. |
| Should have a test | Implemented behavior without sufficient runtime coverage | Add evidence for middleware, uploads, SignalR and failure handling. |
| Known and accepted | In-memory stores, queues and non-production adapters | Document limitations; production persistence is outside this day's scope. |

## 6. Day 70 verification status

The audit is based on the inspected source, existing exercise records and available automated test reports.

Runtime exercises that have not yet been executed must remain Pending until their results are recorded.

**Important:** This audit is a working record. Update it when Day 70 experiments establish new evidence or change an implementation.
