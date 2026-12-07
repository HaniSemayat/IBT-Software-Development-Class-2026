# Exercise 04 - React Live Connection

## Objective
Connect a React frontend to the Addis Eats SignalR hub.

## Key concepts
- Install `@microsoft/signalr`.
- Build a connection using `HubConnectionBuilder`.
- Supply the JWT through `accessTokenFactory`.
- Register event handlers before relying on live updates.

## Addis Eats implementation
The React integration guide is available at `Project/AddisEats.Api/docs/day-66/react-live-order-status.md`.

## Check your understanding
1. What does `accessTokenFactory` do?
2. How does the client listen for `OrderStatusChanged`?
3. Why should the initial order still be fetched through HTTP?
