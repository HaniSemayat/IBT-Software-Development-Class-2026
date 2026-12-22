# Day 70 — Exercise 4: Order Event Fan-Out

## Objective

Place one order and verify the downstream effects of the OrderPlaced event.

The reading sheet describes five listeners:

1. Customer email handler.
2. Customer SMS handler.
3. Restaurant notification handler.
4. SignalR hub notifier.
5. Audit log handler.

## Existing implementation findings

- OrderService publishes an OrderPlaced event after storing the order.
- The notification queue is a bounded in-memory Channel.
- NotificationWorker consumes queued events.
- OrderNotificationProcessor creates customer and restaurant email notifications.
- FileEmailChannel writes local email files.
- FileSmsChannel is registered, but the current order notification processor appears to dispatch email only.
- Order status updates separately trigger SignalR broadcasts.
- A complete five-listener fan-out has not yet been demonstrated.

## Runtime verification

**Status: Pending.**

Place one order and record:

| Expected effect | Actual result |
|---|---|
| Customer email | Pending |
| Customer SMS | Pending |
| Restaurant notification | Pending |
| SignalR push | Pending |
| Audit log | Pending |
| Total independent listeners invoked | Pending |

Do not count a registered service as a successful event delivery.

## Failure isolation

Verify whether one handler failing prevents other handlers from running.

Each independent listener should handle its own failure, log the outcome and allow other listeners to continue.

## Conclusion

Complete after recording actual downstream effects and correcting any confirmed wiring gap.
