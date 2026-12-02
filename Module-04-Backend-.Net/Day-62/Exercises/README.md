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
