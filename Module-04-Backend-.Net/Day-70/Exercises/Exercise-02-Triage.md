# Day 70 — Exercise 2: Gap Triage

## Objective

Classify audit findings into four priority bands.

## Priority definitions

1. **Must fix today:** Customer-reachable incorrect or unprotected behavior.
2. **Must fix this week:** Features implemented but not properly wired.
3. **Should have a test:** Features wired but without sufficient verification.
4. **Known and accepted:** Deliberate limitations documented in the project.

## Findings

### Must fix today

No confirmed customer-reachable authorization gap has been identified in the inspected controllers and authorization handlers.

This classification remains subject to the remaining runtime checks.

### Must fix this week

- Verify SMS channel integration with order notifications.
- Verify all required OrderPlaced listeners are registered and invoked.
- Investigate notification dispatch behavior when an individual handler fails.
- Verify startup dependency-injection validation.
- Add liveness and readiness health checks if absent.

### Should have a test

- CORS and authentication pipeline experiment.
- Notification fan-out count and downstream effects.
- Startup configuration validation.
- Mail, AI and file-storage failure drills.
- SignalR reconnection behavior.
- Strict restaurant and menu JSON response schemas.
- Automated upload-validator coverage.

### Known and accepted

- User, order and restaurant data currently use in-memory stores.
- Notification and complaint queues are in-memory.
- Local email and SMS adapters are development implementations.
- Hosted AI provider integration is not configured.
- Daily digest currently logs a summary.
- Production database and durable message broker are future work.

## Rule

Do not fix an item merely because it is incomplete in a historical exercise.

First establish whether it is customer-reachable, incorrectly wired, or simply missing additional test evidence.

## Status

Initial triage recorded. Update this file as runtime experiments reveal new findings.
