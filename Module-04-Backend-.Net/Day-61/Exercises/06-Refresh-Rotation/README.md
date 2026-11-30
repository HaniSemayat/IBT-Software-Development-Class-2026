# Exercise 6 – Refresh Token Rotation

## Objective

Replace refresh tokens safely and detect reuse.

## Tasks

- Hash the submitted refresh token before looking it up.
- Reject unknown, expired, or revoked refresh tokens.
- Issue a new access-token and refresh-token pair.
- Revoke the old refresh token and record its replacement.
- If a previously replaced token is reused, revoke the associated token family.

## Expected result

The old token cannot be reused. Reuse of a replaced token invalidates the associated refresh-token family.

## Project implementation

The corresponding implementation is in the Addis Eats API project under the relevant Models, DTOs, Controllers, Services, and Program configuration.

## Verification note

The exercise is documented here. Runtime verification results are recorded separately in the Day 61 smoke-test report.
