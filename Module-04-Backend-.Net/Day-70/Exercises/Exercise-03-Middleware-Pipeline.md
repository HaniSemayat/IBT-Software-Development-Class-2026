# Day 70 — Exercise 3: Middleware Pipeline Experiment

## Objective

Temporarily move CORS after authentication, run the regression suite, record the outcome, and restore the original middleware ordering.

## Original Pipeline

The original `Program.cs` middleware order was:

1. Routing
2. CORS
3. Query parameter validation
4. Authentication
5. Rate limiting
6. Authorization

## Experiment

Temporarily moved:

`app.UseCors("frontend");`

to after:

`app.UseAuthentication();`

Restarted the API and ran the CORS preflight request and Day 69 Newman regression suite.

## Experiment Results

**CORS preflight**

- Status: `204 No Content`
- Allow-Origin: `http://localhost:5173`
- Allow-Methods: `GET,POST,PUT,PATCH,DELETE`
- Allow-Headers: `Authorization,Content-Type`

**Newman regression suite**

- Requests: 20
- Failed requests: 0
- Test scripts: 20
- Failed test scripts: 0
- Assertions: 25
- Failed assertions: 0
- Duration: 3.3 seconds (approximately)

**Finding:** The temporary middleware ordering did not cause a failure in the tested preflight request or regression collection. This does not prove that both configurations behave identically for every browser request or authentication/authorization failure.

## Restoration Results

Restored the original ordering:

```csharp
app.UseRouting();

app.UseCors("frontend");

app.UseMiddleware<QueryParameterValidationMiddleware>();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
```

After restoration:

- CORS preflight returned `204`.
- Expected CORS headers were present.
- Newman executed 20 requests and 25 assertions.
- Failed requests: 0.
- Failed assertions: 0.
- Final regression run duration: 3.2 seconds.

## Conclusion

The experiment did not expose a regression in the tested scenarios. The original pipeline was restored, keeping CORS after routing and before authentication and authorization.

The original ordering is retained as the intended configuration so that CORS processing can handle cross-origin requests before authentication and authorization responses are produced.