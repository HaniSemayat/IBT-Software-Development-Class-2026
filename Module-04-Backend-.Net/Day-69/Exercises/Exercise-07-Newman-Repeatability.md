# Exercise 7 – Repeatable Newman Execution

## Objective

Verify that the AddisEats API regression collection can run repeatedly and produce consistent results without requiring manual database cleanup.

## Test Approach

The Postman collection uses automated setup requests to prepare the required test accounts and data.

Newman executes the collection from the command line using the local Postman environment.

The API was restarted between the two verification runs to reset its in-memory login rate limiter.

## Execution Command

```powershell
.\node_modules\.bin\newman.cmd run .\tests\AddisEats.postman_collection.json `
    --environment .\tests\local.postman_environment.json `
    --env-var "customerPassword=$env:TEST_PASSWORD" `
    --reporters cli,htmlextra `
    --reporter-htmlextra-export .\docs\api-tests.html
```

## Verification Results

The collection was executed twice consecutively.

| Metric | Run 1 | Run 2 |
|---|---:|---:|
| Requests | 20 | 20 |
| Assertions | 25 | 25 |
| Failures | 0 | 0 |

Both executions completed successfully.

## Repeatability Considerations

- Test accounts are prepared through automated requests.
- Dynamic IDs and access tokens are captured during execution.
- The test password is supplied through an environment variable.
- Local environment secrets are not committed to Git.
- The API was restarted between runs to reset the in-memory rate limiter.

## Result

Two consecutive successful Newman executions demonstrate that the regression collection can be run repeatedly with consistent results.