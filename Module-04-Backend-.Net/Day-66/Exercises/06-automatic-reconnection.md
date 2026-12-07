# Exercise 06 - Automatic Reconnection

## Objective
Understand how a SignalR client recovers from temporary connection interruptions.

## Key concepts
- Connections can drop because of network interruptions.
- Automatic reconnection can retry after delays.
- Reconnection does not guarantee that the client receives missed events.
- Applications must handle reconnect failures.

## Addis Eats implementation
The React guide uses `withAutomaticReconnect([0, 2000, 5000, 10000])`.

## Check your understanding
1. What can cause a WebSocket connection to drop?
2. What does automatic reconnection solve?
3. Does automatic reconnection guarantee delivery of every event?
