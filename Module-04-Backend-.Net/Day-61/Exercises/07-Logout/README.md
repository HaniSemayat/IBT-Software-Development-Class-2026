# Exercise 7 – Logout and Revocation

## Objective

Revoke the refresh token when a user logs out.

## Tasks

- Accept the refresh token in the logout request.
- Revoke the matching refresh token.
- Reject attempts to refresh using the revoked token.
- Understand that logout does not automatically invalidate an already-issued stateless JWT access token.

## Expected result

The refresh token cannot be used after logout. The access token remains usable until expiry in this implementation.

## Project implementation

The corresponding implementation is in the Addis Eats API project under the relevant Models, DTOs, Controllers, Services, and Program configuration.

## Verification note

The exercise is documented here. Runtime verification results are recorded separately in the Day 61 smoke-test report.
