# Exercise 8 – Generate an HTML Test Report

## Objective

Generate an HTML report that presents the results of the AddisEats API regression tests in a readable format.

## Tools Used

- Postman – API test collection.
- Newman – Command-line collection runner.
- Newman HTML Extra Reporter – Generates the HTML report.

## Report Location

The generated report is saved at:

`docs/api-tests.html`

## Execution Command

```powershell
.\node_modules\.bin\newman.cmd run .\tests\AddisEats.postman_collection.json `
    --environment .\tests\local.postman_environment.json `
    --env-var "customerPassword=$env:TEST_PASSWORD" `
    --reporters cli,htmlextra `
    --reporter-htmlextra-export .\docs\api-tests.html
```

## Report Contents

The HTML report provides a readable overview of:

- Executed requests.
- Test assertions.
- Successful and failed tests.
- Execution results and timing information.

## Verification Results

The regression collection was executed twice successfully.

| Metric | Result |
|---|---:|
| Requests per run | 20 |
| Assertions per run | 25 |
| Failures per run | 0 |

The generated report is available in the project's `docs` directory.

## Result

The HTML report makes API regression results easier to review and share. It provides a visual record of the test execution without requiring someone to inspect the Newman terminal output.