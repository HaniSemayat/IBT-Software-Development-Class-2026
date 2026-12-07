# Exercise 03 - Order Groups and Status Events

## Objective
Understand how SignalR groups target notifications to clients watching a particular order.

## Key concepts
- A connection can join a group.
- A group can represent an order.
- Group names must be consistently generated.
- Server events can be sent to a group rather than every connected client.

## Addis Eats implementation
Order groups use the naming convention `order-{orderId}`. Status updates use the `OrderStatusChanged` event.

## Check your understanding
1. Why should order updates use groups?
2. What would happen if every order update were broadcast to every user?
3. Why should the server control group naming?
