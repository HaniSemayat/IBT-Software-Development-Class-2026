# Day 62 — Authorization & Protected Routes Exercises

.NET / C# Track — Module 4, Week 13

These eight exercises document the authorization work performed against the Addis Eats API capstone. Each exercise is recorded in its own commit, as required by the reading sheet.

## Exercise 1 — Permission matrix

**Task:** Write the permission matrix for the actual Addis Eats endpoints.

| Operation | Anonymous | Customer | Restaurant | Courier |
|---|---|---|---|---|
| Browse restaurants and menus | Yes | Yes | Yes | Yes |
| Place an order | No | Yes | No | No |
| Read an order | No | Own only | Own restaurant | Assigned only |
| Cancel an order | No | Own only | Own restaurant | No |
| Update order status | No | No | Own restaurant | Assigned only |
| Create/edit menu items | No | No | Own restaurant, verified | No |
| View payment details | No | Own only | Own restaurant | No |

The matrix distinguishes role-level access from resource ownership. A role alone cannot prove that a particular customer owns a particular order.

## Exercise 2 — Controller-level authorization

**Task:** Protect controllers by default and explicitly mark public browse endpoints.

- Protected controllers use `[Authorize]`.
- Public restaurant list, restaurant details, and menu browsing actions use `[AllowAnonymous]`.
- Authentication endpoints are explicitly anonymous because users must be able to register and log in before receiving a token.

This makes public access intentional rather than an accidental result of a missing attribute.

## Exercise 3 — Fallback policy

**Task:** Require an authenticated user by default.

The API configures a `FallbackPolicy` using `RequireAuthenticatedUser()`. Explicit `[AllowAnonymous]` actions remain accessible without a token.

The intended anonymous endpoints are registration, login, refresh/logout where applicable, restaurant browsing, and menu browsing. Other endpoints—including diagnostics unless explicitly marked public—remain protected.

**Expected behavior:** anonymous requests to protected routes return 401; explicitly public routes continue to work.

## Exercise 4 — Restaurant role protection

**Task:** Protect menu creation with `[Authorize(Roles = "Restaurant")]`.

Menu write actions require the Restaurant role and also apply the `VerifiedRestaurant` policy and restaurant ownership check.

A valid Courier token is authenticated but does not have the Restaurant role, so the expected result is **403 Forbidden**, not 401.

**Verification:** the courier menu-write request is included in the Day 62 HTTP authorization checks.

## Exercise 5 — OrderOwnerHandler

**Task:** Implement and register `OrderOwnerHandler`, then use `IAuthorizationService` in the order read action.

The handler compares the authenticated user's `sub` claim with `Order.CustomerId`. It grants the customer the applicable order operations only when the customer owns that order.

The controller loads the order first, then calls `AuthorizeAsync`. A customer reading their own order succeeds; a different customer attempting to read it receives **403 Forbidden**.

**Cross-account verification:** the Day 62 smoke tests confirmed that a customer cannot read another customer's order.

## Exercise 6 — Restaurant order handler

**Task:** Add a second handler so a restaurant can read orders placed with it.

`RestaurantOrderAuthorizationHandler` checks the order's `RestaurantId` against the restaurant owned by the authenticated phone claim. It handles the restaurant's permitted order operations independently of customer ownership.

ASP.NET Core evaluates all registered handlers for the requirement. A successful customer-owner handler or restaurant-owner handler can satisfy the read requirement; one handler does not cancel the other's successful result.

**Verification:** the restaurant owner successfully read an order belonging to their restaurant, while customer ownership checks continued to work.

## Exercise 7 — VerifiedRestaurant policy

**Task:** Combine a role and a claim in one named policy.

The `VerifiedRestaurant` policy requires:

- Role: `Restaurant`
- Claim: `verified=true`

Both requirements must succeed. A role attribute alone checks role membership; it cannot express the additional verified claim as an AND condition in one role list. A policy makes the combined rule explicit.

Menu write actions also check that the authenticated restaurant owns the target restaurant resource.

## Exercise 8 — Swagger 401 and 403 responses

**Task:** Document authentication and authorization failures on affected endpoints.

Protected endpoints declare the relevant `ProducesResponseType` values so Swagger documents:

- **401** when the request is unauthenticated.
- **403** when the authenticated caller lacks permission.

The API build succeeds with the authorization response metadata in place. The Swagger document should be checked at `/swagger/v1/swagger.json` and the UI at `/swagger` while the API is running.
