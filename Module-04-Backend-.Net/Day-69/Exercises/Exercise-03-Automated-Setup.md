# Exercise 3 – Automate Test Setup and Authentication

## Objective

Automate test-account creation and authentication so the regression collection can run without manually entering customer IDs or access tokens.

## Implementation

The `00 Setup` folder in the Postman collection performs these operations:

1. Register the first customer using a generated unique phone number.
2. Log in as the first customer.
3. Capture the first access token.
4. Register a second customer with a different unique phone number.
5. Log in as the second customer.
6. Capture the second access token.
7. Discover a restaurant and save its ID.
8. Discover a menu item and save its ID.

The captured variables are reused by later requests.

## Verification

Newman successfully executed both customer registrations with HTTP `201 Created` and both login requests with HTTP `200 OK`.

The password is supplied at runtime through `TEST_PASSWORD`.

## Result

The collection automatically prepares its test accounts and required data before running the regression scenarios.
