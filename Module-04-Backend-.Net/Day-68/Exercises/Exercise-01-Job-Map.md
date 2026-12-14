# Day 68 - Exercise 01: Background Job Map

## Addis Eats Background Job Map

| Work | Trigger | Queue / Execution | What happens if the job is lost? |
|---|---|---|---|
| Customer order confirmation email | OrderPlaced | Background notification queue | Customer may not receive confirmation |
| Restaurant new-order email | OrderPlaced | Background notification queue | Restaurant may miss a new order |
| Customer order confirmation SMS | OrderPlaced | Background notification queue | Customer may not receive SMS confirmation |
| Live order status update | StatusChanged | Direct SignalR broadcast | Connected screens may update late |
| Complaint classification | ComplaintRaised | Existing in-memory complaint queue | Complaint remains unclassified until processed |
| Menu photo upload | PhotoUploaded | Request upload operation | Upload fails and must be retried |
| Orphaned image cleanup | Hourly | Scheduled background task | Unused files consume disk space |
| Restaurant daily digest | 21:00 Africa/Addis_Ababa | Scheduled background task | One daily digest is missed |

## Queue Decisions

### In-memory bounded queue

Order notification jobs use a bounded `Channel<T>` with a capacity of 1,000 items.

Advantages:
- Fast enqueue operation.
- Asynchronous background processing.
- Backpressure prevents unlimited queue growth.
- No external infrastructure is required.

Limitations:
- Queued jobs are lost if the process stops before they are handled.
- Multiple application instances do not share the same queue.
- Critical production notifications should eventually use a durable message broker or persistent job store.

### Background worker lifetime

The `NotificationWorker` is registered as a hosted service. Hosted services are singletons, so scoped dependencies must be resolved through `IServiceScopeFactory`, using a new scope for each job.

### Cancellation

HTTP request cancellation must not cancel an accepted background notification. The worker uses the host stopping token so the application can shut down gracefully.

### Scheduling

The orphaned-file cleanup runs hourly. The restaurant digest runs once per day at 21:00 in the `Africa/Addis_Ababa` time zone.

A multi-instance production deployment will require distributed coordination to prevent duplicate scheduled jobs.

## Performance Measurement

Record actual HTTP response times before and after moving notification delivery out of the request path.

| Measurement | Average response time |
|---|---|
| Before background processing | Pending measurement |
| After background processing | Pending measurement |

Do not use estimated values. Replace these entries with measured results after implementation.

## Reliability Notes

- The in-memory notification queue is bounded but not durable.
- Critical email and SMS delivery should use persistent storage in production.
- At-least-once delivery requires idempotency protection to avoid duplicate notifications.
- Scheduled jobs must handle cancellation and application restarts safely.
