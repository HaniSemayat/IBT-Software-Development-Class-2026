# Exercise 6 – Cross-Account Authorization

## Objective

Verify that customers cannot access another customer's private order information.

## Test Scenario

The regression collection uses two separate customer accounts:

- Customer 1 creates an order.
- Customer 2 authenticates and receives a separate access token.
- Customer 2 attempts to retrieve Customer 1's order using the order ID.
- The API must reject the request.

## Expected Result

The API returns:

`403 Forbidden`

This confirms that an authenticated customer cannot access an order owned by another customer.

## Security Importance

Authentication confirms who the user is. Authorization determines what that user is allowed to access.

An authenticated user must not automatically gain access to another customer's private resources.

## Implementation

The Postman collection captures separate access tokens for the two customer accounts and uses the second customer's token when requesting the first customer's order.

## Result

The cross-account authorization test is included in the automated regression collection and verifies that unauthorized access to another customer's order is rejected.