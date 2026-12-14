# Day 68 - Concurrency and Background Jobs

## Overview

Day 68 adds bounded background notification processing, scoped job execution, scheduled maintenance, and a thread-safe singleton counter to Addis Eats.

## Notification Architecture

1. `OrderService` publishes an `OrderPlaced` event.
2. `OrderEventQueue` stores events in a bounded Channel with a capacity of 1,000.
3. `NotificationWorker` consumes queued events asynchronously.
4. The worker creates a new dependency injection scope for each event.
5. `OrderNotificationProcessor` renders and dispatches customer and restaurant notifications.
6. The worker uses the host stopping token and handles job exceptions without terminating the processing loop.

The existing development email and SMS channels remain in place.

## Queue Reliability

The notification queue is in memory and bounded. Events can be lost if the application stops before processing them.

A production deployment should use a durable message broker or persistent job queue for critical customer notifications.

The queue does not receive the HTTP request cancellation token. Once an order is accepted, notification processing is independent of the client connection.

## Scheduled Jobs

### Hourly orphaned-file cleanup

`OrphanCleanupWorker` runs once per hour.

It compares stored image names against references in `MenuStore` and `OrderStore`. Only unreferenced image files older than 24 hours are deleted.

### Restaurant daily digest

`RestaurantDailyDigestWorker` schedules a run at 21:00 in the `Africa/Addis_Ababa` time zone.

The current implementation logs a summary of restaurant order counts. It is a scheduling demonstration, not a production email delivery integration.

## Dependency Injection

`NotificationWorker` and the scheduled workers are hosted services and therefore singleton instances.

`NotificationWorker` uses `IServiceScopeFactory` and creates a separate scope for each notification job.

`OrderNotificationProcessor` is registered as scoped.

## Thread Safety

`RequestCounter` is registered as a singleton.

It uses `Interlocked.Increment` and `Interlocked.Read` to protect shared counter state from concurrent access.

The development endpoint is:

- `POST /api/v1/dev/concurrency-counter`
- `GET /api/v1/dev/concurrency-counter`

These endpoints are only available in Development.

## Async and Cancellation

- Background loops use `stoppingToken`.
- Scheduled delays receive the stopping token.
- Image cleanup checks cancellation while enumerating files.
- Queued jobs do not inherit request cancellation.
- No `.Result` or `.Wait()` blocking calls were introduced.

## Performance Measurement

Record real response-time measurements here after comparing the order endpoint before and after background processing.

| Measurement | Average response time |
|---|---|
| Before background processing | Pending measurement |
| After background processing | Pending measurement |

## Limitations

- The notification queue is in-memory and not durable.
- The daily digest currently logs a summary rather than sending an email.
- Multiple application instances would require distributed scheduling coordination.
- Production notification delivery should use durable storage and idempotent job handling.
