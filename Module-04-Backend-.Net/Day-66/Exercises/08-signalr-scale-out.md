# Exercise 08 - SignalR Scale-Out

## Objective
Understand how real-time messaging works when an application runs on multiple server instances.

## Key concepts
- A single server can manage its local connections.
- Multiple server instances need shared message distribution.
- Redis can provide a SignalR backplane.
- Azure SignalR Service is another managed option.

## Addis Eats implementation
The current learning implementation uses the normal SignalR setup. A production multi-instance deployment needs a suitable backplane or managed SignalR service.

## Check your understanding
1. Why is local in-memory group management insufficient across multiple servers?
2. What is a SignalR backplane?
3. When might a managed SignalR service be useful?
