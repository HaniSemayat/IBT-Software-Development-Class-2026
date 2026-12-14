# Exercise 08 - Request Cancellation and Background Jobs

An accepted background notification must not use the HTTP request CancellationToken.

The client may disconnect after the order is accepted. That should not cancel the notification job.

The queue therefore accepts the OrderPlaced event without accepting a request cancellation token.

The background worker uses the host stopping token for graceful shutdown.
