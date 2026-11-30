# Exercise 5 – Protecting Order Endpoints

## Objective

Require authentication to access order resources.

## Tasks

- Apply `[Authorize]` to the order controller.
- Document HTTP 401 Unauthorized responses.
- Send a request without a bearer token.
- Send the same request with a valid access token.
- Keep public endpoints accessible according to their intended access policy.

## Expected result

An unauthenticated order request returns 401. A valid authenticated request passes the authentication check.

## Project implementation

The corresponding implementation is in the Addis Eats API project under the relevant Models, DTOs, Controllers, Services, and Program configuration.

## Verification note

The exercise is documented here. Runtime verification results are recorded separately in the Day 61 smoke-test report.
