# Exercise 01 - SignalR Hub

## Objective
Understand how a SignalR hub enables real-time communication between a server and connected clients.

## Key concepts
- A hub is the server-side communication endpoint.
- Clients can invoke hub methods.
- The server can send events to connected clients.
- SignalR manages connection and transport details.

## Addis Eats implementation
The `OrderHub` exposes the `/hubs/orders` endpoint. It provides `Watch(orderId)` and `StopWatching(orderId)` methods.

## Check your understanding
1. What is a SignalR hub?
2. How is a hub different from a normal REST controller?
3. Why is SignalR useful for live order tracking?
