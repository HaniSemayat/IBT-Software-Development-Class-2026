# Day 63 – Exercise 2: Registration Overposting

## Objective
Protect user registration from overposting and mass assignment.

## Existing implementation
The API accepts a RegisterRequest DTO containing only FullName, PhoneNumber, and Password.

The AuthService assigns the Role property to Customer on the server.

The JSON serializer rejects unmapped properties.

## Security scenario
A malicious registration request attempts to include:

```json
{
  "fullName": "Test User",
  "phoneNumber": "0911234570",
  "password": "TestUser@123",
  "role": "Restaurant"
}
```

## Expected result
HTTP 400 Bad Request because `role` is not a recognized registration property.

A newly registered account must receive the Customer role from the server.

## Security principle
Never trust clients to assign their own roles or privileged properties.