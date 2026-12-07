# Exercise 05 - Group Authorization

## Objective
Prevent users from subscribing to order updates they are not allowed to read.

## Key concepts
- Authentication identifies the caller.
- Authorization determines what the caller may access.
- Resource-based authorization evaluates a specific order.
- Group membership must be granted only after authorization succeeds.

## Addis Eats implementation
`Watch(orderId)` loads the order and calls `IAuthorizationService.AuthorizeAsync` with `OrderOperations.Read` before adding the connection to the group.

## Security test
Attempt to watch another customer's order. The request must be denied and the connection must not join that order group.

## Check your understanding
1. Why is checking only whether a user is logged in insufficient?
2. What is BOLA?
3. Why must authorization happen before `AddToGroupAsync`?
