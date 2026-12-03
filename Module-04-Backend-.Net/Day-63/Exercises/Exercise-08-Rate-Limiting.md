# Day 63 – Exercise 8: Rate Limiting

## Objective
Reduce brute-force attempts and excessive API requests.

## Policies
- Authentication endpoints: 5 requests per minute per client IP.
- Order endpoints: 10 requests per minute per authenticated user.

For unauthenticated requests, use the client IP as the partition key.

## Expected result
Requests exceeding the configured limit receive HTTP 429 Too Many Requests.

A Retry-After response header indicates when the client may retry.

## Security principle
Rate limiting helps protect authentication and business endpoints from automated abuse.