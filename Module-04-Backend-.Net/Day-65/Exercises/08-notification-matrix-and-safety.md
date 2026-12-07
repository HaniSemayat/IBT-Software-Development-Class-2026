# Exercise 08 – Notification Matrix and Safety

## Notification matrix

| Event | Customer | Restaurant | Courier |
|---|---|---|---|
| Order placed | Email + SMS | Email | — |
| Order accepted | SMS | — | — |
| Order rejected | Email + SMS | — | — |
| Courier assigned | SMS | — | SMS |
| Out for delivery | SMS | — | — |
| Delivered | Email | Email digest | — |
| Order cancelled | Email | Email | SMS if assigned |
| Payment failed | Email + SMS | — | — |

Only events actually raised by the API should be reported as implemented. The current Day 65 event is `OrderPlaced`.

## SMS safety
- Normalize supported Ethiopian mobile formats before production delivery.
- SMS limits are 160 GSM characters or 70 UCS-2 characters.
- Never include passwords, access tokens, or one-time authentication codes.

## Privacy
- Use example.com addresses for development.
- Keep generated outboxes outside the repository.
- Do not log message bodies or personal recipient information.
- Never send real customer messages from this development implementation.
