# Day 61 – JWT Authentication

## Capstone: Addis Eats API Authentication

This day implements authentication and authorization for the Addis Eats REST API using ASP.NET Core and JSON Web Tokens (JWT).

### Implemented features

- User model with full name, Ethiopian phone number, password hash, and role.
- Seeded Customer, Restaurant, and Courier accounts.
- User registration with ASP.NET Core `PasswordHasher<User>`.
- Login with a generic invalid-credentials response.
- JWT access tokens signed using HMAC SHA-256.
- Fifteen-minute access-token lifetime.
- Fourteen-day opaque refresh tokens.
- SHA-256 hashes stored for refresh tokens instead of storing raw tokens.
- Refresh-token rotation and token-family revocation when a replaced token is reused.
- Logout by revoking a refresh token.
- Revocation of all refresh tokens for a user through the authentication service.
- JWT issuer, audience, signature, and lifetime validation.
- Protected order endpoints using `[Authorize]`.
- Authentication middleware before authorization middleware.

### Seeded development accounts

| Role | Phone | Password |
|---|---|---|
| Customer | 0911234567 | Customer@123 |
| Restaurant | 0911234568 | Restaurant@123 |
| Courier | 0911234569 | Courier@123 |

These are development-only credentials. Do not use them in production.

### Authentication endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/v1/auth/register` | Register a customer |
| POST | `/api/v1/auth/login` | Obtain access and refresh tokens |
| POST | `/api/v1/auth/refresh` | Rotate the refresh token |
| POST | `/api/v1/auth/logout` | Revoke a refresh token |

### Security decisions

- Passwords are hashed using the framework password hasher. Plain-text passwords are never stored.
- Access tokens contain identity and authorization claims, not passwords, password hashes, or private contact details.
- Refresh tokens are generated using cryptographically secure random bytes. Only their SHA-256 hashes are stored.
- A replaced refresh token cannot be used again. Reuse revokes the associated token family.
- Logging must never include passwords, password hashes, access tokens, or refresh tokens.
- Logging out revokes the refresh token. An already-issued access token remains valid until it expires unless additional access-token revocation is implemented.

### JWT claims

The token includes standard claims such as `iss`, `aud`, `sub`, `exp`, `nbf`, `iat`, and `jti`, together with the user's name and role.

A JWT is Base64URL-encoded and signed; its payload is not encrypted. Do not put secrets in its claims.

### Configuration warning

The signing key in local application configuration is temporary for this learning exercise. It must be moved to a secure configuration provider, such as .NET User Secrets or environment variables, before deployment. This is planned for the later secrets-management lesson.

### Current storage limitation

The user and refresh-token stores in this learning implementation are in memory. Data is reset when the application restarts. A production application should persist users and refresh tokens in a database and use appropriate transaction and concurrency controls.

### Verification

Build the project:

```powershell
dotnet build
```

Run the API:

```powershell
dotnet run --urls http://localhost:5059
```

Use `AddisEats.Api.http` to test registration, login, protected requests, refresh, logout, and unauthorized requests.

See the `Exercises` folder for the eight Day 61 exercise notes.
