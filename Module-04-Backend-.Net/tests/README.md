# Addis Eats API – Day 69 Regression Tests

## Requirements

- .NET 8 SDK
- Node.js and Newman
- Addis Eats API running at `http://localhost:5059`

## Run the API

```powershell
dotnet run --project .\Project\AddisEats.Api\AddisEats.Api.csproj --urls http://localhost:5059
```

## Set the Test Password

The password is supplied at runtime and is not stored in the collection or environment file.

```powershell
$secure = Read-Host "Test customer password" -AsSecureString
$env:TEST_PASSWORD = [Net.NetworkCredential]::new("", $secure).Password
```

## Run the Regression Collection

```powershell
.\node_modules\.bin\newman.cmd run .\tests\AddisEats.postman_collection.json `
    --environment .\tests\local.postman_environment.json `
    --env-var "customerPassword=$env:TEST_PASSWORD" `
    --reporters cli,htmlextra `
    --reporter-htmlextra-export .\docs\api-tests.html
```

## Test Coverage

The collection includes:

- Customer registration and login
- Public restaurant discovery
- Restaurant details and pagination
- Missing and invalid restaurant IDs
- Order creation
- Required-field validation
- Client-supplied total rejection
- Cross-account authorization
- Protected endpoint without authentication
- Login rate limiting
- Order cancellation

## Known Limitation

The renamed-executable upload validation scenario is not yet automated. The upload endpoints require an appropriately authorized Restaurant or Courier account, which is not currently provisioned by this test setup.

## Latest Verification

- Requests: 20
- Assertions: 25
- Failures: 0
- Consecutive successful runs: 2

## HTML Report

The generated HTML test report is available at:

`docs/api-tests.html`
