# Exercise 4 – Build Regression Test Scenarios

## Objective

Create automated regression scenarios that verify the main AddisEats API workflows, expected HTTP responses, and important business rules.

## Implementation

The Postman collection contains regression requests organized into functional folders:

- `01 Restaurants` – Retrieve restaurants and verify restaurant-related responses.
- `02 Orders` – Test order creation, retrieval, and relevant order operations.
- `03 Security` – Verify authentication, authorization, and invalid requests.
- `99 Teardown` – Keep cleanup operations separate from the main test flow.

## Automated Assertions

The collection checks:

- Expected HTTP status codes.
- Response body structure and required properties.
- Data types and important field values.
- Authentication and authorization behavior.
- Invalid input handling.
- Pagination behavior.
- Rate-limiting responses.

## Important Test Cases

The regression suite includes checks for successful requests, unauthorized access, invalid credentials, and requests that exceed the configured rate limit.

The rate-limit scenario verifies that the API returns `429 Too Many Requests` and includes a `Retry-After` response header.

## Execution Results

Newman successfully executed the complete collection twice consecutively.

| Metric | Result |
|---|---:|
| Requests | 20 |
| Test scripts | 20 |
| Pre-request scripts | 2 |
| Assertions | 25 |
| Failures | 0 |

## Result

The regression collection verifies the main API workflows and security behavior automatically, helping detect unexpected changes before deployment.