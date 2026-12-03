# Day 63 – Exercise 4: CORS Configuration

## Objective
Restrict cross-origin access to explicitly approved frontend origins.

## Existing implementation
The API has a named `frontend` CORS policy but currently allows any request header and HTTP method.

## Improvements
- Read allowed origins from application configuration.
- Permit only the required HTTP methods.
- Permit Authorization and Content-Type headers.
- Avoid allowing credentials unless cookie-based authentication is introduced.
- Keep development and production origins separate.

## Expected result
The configured frontend origin can access the API.

An unapproved origin must not receive permission through the CORS policy.

## Security principle
CORS is an origin access policy, not an authentication or authorization replacement.