# Exercise 2 – User Registration

## Objective

Allow a new customer to register securely.

## Tasks

- Accept full name, Ethiopian phone number, and password.
- Validate required fields and password length.
- Hash the password using `IPasswordHasher<User>`.
- Reject a phone number that is already registered.
- Return a safe user response without the password or password hash.

## Expected result

Registration creates a user and never returns the submitted password or stored password hash.

## Project implementation

The corresponding implementation is in the Addis Eats API project under the relevant Models, DTOs, Controllers, Services, and Program configuration.

## Verification note

The exercise is documented here. Runtime verification results are recorded separately in the Day 61 smoke-test report.
