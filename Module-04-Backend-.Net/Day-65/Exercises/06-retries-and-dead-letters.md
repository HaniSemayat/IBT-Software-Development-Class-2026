# Exercise 06 – Retries and Dead Letters

## Goal
Distinguish temporary delivery failures from permanent failures.

## Rules
- Retry transient timeout, HTTP 429, and HTTP 503 failures.
- Do not retry permanent 400, 401, or hard-bounce failures.
- Use exponential delays: 1, 2, 4, and 8 seconds.
- Stop after five attempts.
- Record permanent and exhausted failures in the dead-letter store.
- Use a stable idempotency key for each logical notification.

The current file-based channels are local development adapters, not production providers.
