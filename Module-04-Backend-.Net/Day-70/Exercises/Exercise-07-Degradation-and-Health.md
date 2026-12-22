# Day 70 — Exercise 7: Degradation Matrix and Health Checks

## Objective

Document how Addis Eats behaves when optional services fail and distinguish process liveness from application readiness.

## Initial degradation matrix

| Dependency | Expected behavior if unavailable |
|---|---|
| Email | Ordering continues; email notification is unavailable or retried. |
| SMS | Ordering continues; SMS notification is unavailable or retried. |
| AI | Complaint is accepted and uses the general support fallback. |
| File storage | Ordering continues; image upload is unavailable. |
| SignalR hub | Ordering continues; clients may miss live updates and need another refresh mechanism. |
| Database | Current implementation uses in-memory stores; production database failure behavior is not applicable yet. |

Update this matrix with actual runtime evidence.

## Liveness

Proposed endpoint:

`GET /api/v1/health/live`

Purpose:

- Confirm the API process is running.
- Avoid checking optional external dependencies.
- Avoid returning secrets or internal configuration.

## Readiness

Proposed endpoint:

`GET /api/v1/health/ready`

Purpose:

- Report whether the API can safely serve requests.
- Check only hard dependencies required for core API operation.
- Do not make optional email, SMS, AI or SignalR services mandatory if the API is designed to degrade without them.

## Existing finding

Dedicated liveness and readiness endpoints were not identified in the inspected Program.cs.

## Implementation and verification

**Status: Pending.**

After implementation:

1. Start the API.
2. Call both endpoints.
3. Record their status codes and response bodies.
4. Simulate failure of a hard dependency if one exists.
5. Confirm optional services do not incorrectly make readiness fail.

Do not expose connection strings, credentials, stack traces or internal framework details in health responses.

## Conclusion

Complete after health endpoints and the degradation behavior have been verified.
