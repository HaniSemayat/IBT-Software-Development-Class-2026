# Day 63 – Exercise 7: Secure Configuration with User Secrets

## Objective
Keep sensitive JWT signing material outside tracked application configuration.

## Existing project
The project already has a UserSecretsId in its project file.

## Improvements
- Store the JWT signing key in .NET User Secrets during development.
- Remove any signing key from tracked appsettings files.
- Use environment variables for production secrets.
- Rotate any signing key that was previously exposed in Git history.

## Expected result
The application loads the JWT signing key from secure configuration without committing the value to the repository.

## Security principle
Secrets must not be stored in source control.