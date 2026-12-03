# Day 63 – Exercise 3: Order Overposting

## Objective
Prevent clients from manipulating order ownership, totals, and payment information.

## Existing implementation
CreateOrderRequest is a dedicated DTO.

The OrdersController obtains the customer ID and phone number from authenticated JWT claims.

Order prices and totals are calculated by the server.

The JSON serializer rejects unmapped properties.

## Security scenario
A malicious client attempts to submit:

```json
{
  "restaurantId": 1,
  "area": "Bole",
  "phone": "0911234567",
  "items": [
    { "menuItemId": 1, "qty": 2 }
  ],
  "customerId": 999,
  "totalEtb": 1,
  "isPaid": true
}
```

## Expected result
HTTP 400 Bad Request because the additional properties are not part of the request DTO.

The server continues to derive customer identity from the authenticated user and calculate the total independently.

## Security principle
The client may request an order, but it must not control ownership, calculated prices, or payment state.