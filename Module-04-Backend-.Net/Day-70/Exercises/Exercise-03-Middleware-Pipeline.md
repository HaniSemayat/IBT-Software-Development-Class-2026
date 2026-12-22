# Day 70 — Exercise 3: Middleware Pipeline Experiment

## Objective

Temporarily move CORS after authentication, run the regression suite, record the outcome and restore the correct ordering.

## Existing pipeline finding

The inspected Program.cs currently places:

1. Routing
2. CORS
3. Query parameter validation
4. Authentication
5. Rate limiting
6. Authorization

CORS currently runs before authentication.

## Experiment

Temporarily move:

`app.UseCors("frontend");`

to after:

`app.UseAuthentication();`

Run the API and the Day 69 Newman regression suite.

Record:

- Whether preflight OPTIONS requests succeed.
- Whether browser cross-origin requests receive the expected CORS headers.
- Whether any regression tests fail.
- The actual failing request and response, if any.

## Results

**Status: Pending runtime experiment.**

Do not claim that the experiment caused a specific failure until it is observed.

## Restoration

Restore CORS before authentication.

Expected final relationship:

```csharp
app.UseRouting();
app.UseCors("frontend");
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
```

Verify the restored order in Program.cs and build the API.

## Conclusion

Complete after recording the actual experiment and restoration results.
