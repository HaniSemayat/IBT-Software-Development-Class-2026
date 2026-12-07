# Exercise 05 – Order Events

## Goal
Keep notification responsibilities outside the order service.

## Flow
1. The order service validates and stores the order.
2. It publishes an `OrderPlaced` fact to the event queue.
3. The API returns `201 Created` without waiting for delivery.
4. A separate development-only processor handles pending events.

The order service does not depend on email or SMS services. Background jobs are deferred to Day 68.
