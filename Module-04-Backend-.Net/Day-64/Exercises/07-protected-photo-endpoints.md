# Exercise 07 – Public and Private Photo Endpoints

## Menu photos
- A restaurant owner must be authenticated, verified, and authorized to manage that restaurant's menu before uploading.
- Menu-photo reads are public.
- Public menu photos use `Cache-Control: public, max-age=604800`.

## Order confirmation photos
- Upload requires the Courier role.
- The courier must be assigned to the requested order.
- Reading uses the existing order resource authorization requirement.
- Confirmation photos use `Cache-Control: private, no-store`.

## Verification
Test a menu-photo read without a token, an upload as an unauthorized user, and an order-photo read using different user roles.
