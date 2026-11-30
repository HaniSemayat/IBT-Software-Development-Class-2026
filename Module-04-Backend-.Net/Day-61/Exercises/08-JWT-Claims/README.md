# Exercise 8 – Inspecting JWT Claims

## Objective

Understand the information carried inside a JWT.

## Tasks

Inspect the JWT payload and identify:

- `iss`: issuer.
- `sub`: subject or user identifier.
- `aud`: intended audience.
- `exp`: expiration time.
- `nbf`: not-before time.
- `iat`: issued-at time.
- `jti`: unique token identifier.
- `name`: user name.
- `role`: authorization role.

The payload is encoded, not encrypted. Do not include passwords, password hashes, refresh tokens, or unnecessary personal information in claims. Use only a development token when inspecting it with an online decoder.

## Expected result

The developer can explain the purpose of the standard claims and distinguish signing from encryption.

## Project implementation

The corresponding implementation is in the Addis Eats API project under the relevant Models, DTOs, Controllers, Services, and Program configuration.

## Verification note

The exercise is documented here. Runtime verification results are recorded separately in the Day 61 smoke-test report.
