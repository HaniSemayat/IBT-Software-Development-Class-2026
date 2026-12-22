# Day 70 — Exercise 5: Startup Validation

## Objective

Make invalid configuration and dependency-injection registrations fail early and clearly.

## Existing findings

- JwtOptions is bound from configuration.
- Custom validation checks issuer, audience, signing-key length and token lifetimes.
- JwtOptions uses ValidateOnStart().
- DataAnnotations validation is not currently used.
- ValidateOnBuild and ValidateScopes were not identified in the inspected Program.cs.
- Other options classes must be discovered before adding validation for them.

## Required work

1. Inspect all configuration options classes.
2. Add DataAnnotations where appropriate.
3. Apply ValidateDataAnnotations().
4. Apply ValidateOnStart().
5. Configure dependency injection validation in Development:
   - ValidateOnBuild = true
   - ValidateScopes = true
6. Run the application and record any validation failures.

Example configuration:

```csharp
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateOnBuild = true;
    options.ValidateScopes = true;
});
```

Only use this after checking the existing host configuration and avoiding duplicate or conflicting setup.

Example options registration:

```csharp
builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

Preserve the existing custom JWT validation rules when integrating the new validation.

## Results

**Status: Pending implementation and runtime verification.**

Record actual startup errors and successful startup behavior after the changes.

Never paste signing keys or other secret values into this document.
