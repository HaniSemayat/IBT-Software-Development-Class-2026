# Exercise 02 - Hub Token Authentication

## Objective
Understand authentication when connecting a browser client to a SignalR hub.

## Key concepts
- Hub connections must be authenticated.
- Browser SignalR clients can use `accessTokenFactory`.
- The API can read the `access_token` query parameter for hub requests.
- Tokens must be protected and never written to logs.

## Addis Eats implementation
JWT bearer authentication accepts the query-string token only for requests under `/hubs`.

## Check your understanding
1. Why does a browser SignalR client sometimes need a query-string token?
2. Why must the token be accepted only on the hub route?
3. Why must production connections use HTTPS?
