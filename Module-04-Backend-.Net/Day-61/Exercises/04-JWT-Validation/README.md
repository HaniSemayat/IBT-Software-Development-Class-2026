# Exercise 4 – JWT Validation and Middleware

## Objective

Validate incoming bearer tokens before allowing protected requests.

## Tasks

- Configure JWT bearer authentication.
- Validate the issuer, audience, signing key, and token lifetime.
- Configure a 30-second clock skew.
- Keep inbound claim mapping disabled and configure name and role claim types.
- Place `UseAuthentication()` before `UseAuthorization()`.

## Expected result

A valid, correctly signed token is accepted. Missing, invalid, expired, or incorrectly signed tokens are rejected.

## Project implementation

The corresponding implementation is in the Addis Eats API project under the relevant Models, DTOs, Controllers, Services, and Program configuration.

## Verification note

The exercise is documented here. Runtime verification results are recorded separately in the Day 61 smoke-test report.
