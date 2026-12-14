# Exercise 2 – Configure the Postman Environment

## Objective

Create a reusable Postman environment for local API testing while keeping credentials and tokens out of committed files.

## Implementation

Environment file: `tests/local.postman_environment.json`

The environment contains variables for:

- `baseUrl`
- `customerPhone`
- `customerPassword`
- `secondCustomerPhone`
- `accessToken`
- `secondAccessToken`
- `restaurantId`
- `menuItemId`
- `orderId`
- `pageOneIds`

## Password Security

The test password is supplied through the `TEST_PASSWORD` process environment variable rather than being stored in the committed environment file.

Set it in PowerShell:

```powershell
$secure = Read-Host "Test customer password" -AsSecureString
$env:TEST_PASSWORD = [Net.NetworkCredential]::new("", $secure).Password
```

Newman receives it at runtime:

```powershell
--env-var "customerPassword=$env:TEST_PASSWORD"
```

## Result

The committed environment is a safe template. Password and token values are empty, and `.gitignore` excludes local secrets and Node dependencies.