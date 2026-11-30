# Exercise 3 – Login and Token Creation

## Objective

Authenticate a user and issue an access-token and refresh-token pair.

## Tasks

- Find the account using its phone number.
- Verify the submitted password with `VerifyHashedPassword`.
- Return the same generic error for an unknown phone number or incorrect password.
- Issue a signed JWT access token with a 15-minute lifetime.
- Issue a cryptographically random opaque refresh token with a 14-day lifetime.

## Expected result

Valid credentials return both tokens. Invalid credentials return Invalid phone or password without revealing which field was incorrect.

## Project implementation

The corresponding implementation is in the Addis Eats API project under the relevant Models, DTOs, Controllers, Services, and Program configuration.

## Verification note

The exercise is documented here. Runtime verification results are recorded separately in the Day 61 smoke-test report.
