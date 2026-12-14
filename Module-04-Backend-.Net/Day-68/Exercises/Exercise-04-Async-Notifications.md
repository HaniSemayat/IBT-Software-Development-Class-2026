# Exercise 04 - Move Notifications Off the Request Path

Order creation publishes an OrderPlaced event to the bounded queue.

The HTTP request does not wait for email or SMS delivery. NotificationWorker consumes the event and processes it in the background.

The order endpoint can return its response while the notification is still being processed.

## Response-time measurement

Record actual measurements after running the API.

| Measurement | Average response time |
|---|---|
| Before background processing | Pending measurement |
| After background processing | Pending measurement |

No response-time values have been invented.
