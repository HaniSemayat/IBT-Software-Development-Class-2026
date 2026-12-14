# Exercise 02 - Bounded Notification Queue

The Addis Eats notification queue uses a bounded Channel with a capacity of 1,000 jobs.

The queue supports asynchronous consumption and prevents unlimited memory growth. The API publishes an order event without waiting for notification delivery.

If the queue is full, enqueueing fails and the application logs the failure. A durable queue is recommended for production-critical notifications.
