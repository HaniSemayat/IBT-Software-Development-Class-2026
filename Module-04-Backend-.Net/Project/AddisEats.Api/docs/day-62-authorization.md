# Day 62 – Authorization and Access Control

## Overview

Implemented role-based and resource-based authorization for the Addis Eats API.

## Authorization rules

| Operation | Anonymous | Customer | Restaurant | Courier |
|---|---|---|---|---|
| Browse restaurants and menus | Allowed | Allowed | Allowed | Allowed |
| Place an order | Denied | Allowed | Denied | Denied |
| Read an order | Denied | Own only | Own restaurant | Assigned only |
| Cancel an order | Denied | Own only | Own restaurant | Denied |
| Update order status | Denied | Denied | Own restaurant | Assigned only |
| Create/edit menu items | Denied | Denied | Own restaurant, verified | Denied |
| View payment details | Denied | Own only | Own restaurant | Denied |

## Implementation

- Added a fallback authorization policy requiring authenticated users.
- Kept restaurant browsing and authentication endpoints explicitly anonymous.
- Added role-based authorization for customer order creation.
- Added a `VerifiedRestaurant` policy requiring the Restaurant role and `verified=true` claim.
- Added resource-based order authorization for reading, cancelling, updating status, and viewing payment details.
- Added resource-based restaurant ownership checks for menu creation and editing.
- Added customer and courier ownership identifiers to orders.
- Added authenticated phone and verified claims to JWT access tokens.

## HTTP status behavior

- **401 Unauthorized:** The request has no valid authenticated identity.
- **403 Forbidden:** The user is authenticated but does not have permission.
- **404 Not Found:** The requested order or restaurant does not exist. Order lookup occurs before resource authorization, so unauthorized users cannot use a forbidden response to distinguish a missing order from an existing one.

## Protected endpoints

| Method | Endpoint | Authorization |
|---|---|---|
| GET | `/api/v1/orders/{id}` | Order Read permission |
| POST | `/api/v1/orders` | Customer role |
| PATCH | `/api/v1/orders/{id}/status` | Order UpdateStatus permission |
| POST | `/api/v1/orders/{id}/cancel` | Order Cancel permission |
| GET | `/api/v1/orders/{id}/payment` | Order ViewPaymentDetails permission |
| POST | `/api/v1/restaurants/{id}/menu` | Verified restaurant owner |
| PUT | `/api/v1/restaurants/{id}/menu/{menuItemId}` | Verified restaurant owner |

Restaurant browsing endpoints remain public:
- `GET /api/v1/restaurants`
- `GET /api/v1/restaurants/{id}`
- `GET /api/v1/restaurants/{id}/menu`

## Verification results

Build:
- 0 warnings
- 0 errors

Authorization smoke tests:
- 23 passed
- 0 failed

Verified scenarios included anonymous access, customer ownership, cross-customer access denial, restaurant ownership, verified menu management, courier assignment, and payment-detail access.

## Demo limitations

The API currently uses in-memory data stores. The payment endpoint returns demonstration information only; no payment provider is integrated.

## OAuth 2.0 and JWT

JWT is used to authenticate users of this API. OAuth 2.0 is an authorization framework commonly used when an application needs delegated access to resources hosted by another service. OAuth is not implemented as part of this exercise.