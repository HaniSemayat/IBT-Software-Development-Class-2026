# Exercise 07 - Rejoin Groups and Refetch Data

## Objective
Recover the correct order state after a SignalR reconnection.

## Key concepts
- A reconnection can establish a new connection ID.
- Group membership is associated with the connection.
- The client must join its order group again.
- The latest order must be retrieved through the HTTP API.

## Addis Eats implementation
The React guide rejoins the order group in `onreconnected` and then calls the normal HTTP API to refresh order information.

## Check your understanding
1. Why can the old group membership be lost?
2. Why must the client invoke `Watch` again?
3. Why is refetching the order necessary?
