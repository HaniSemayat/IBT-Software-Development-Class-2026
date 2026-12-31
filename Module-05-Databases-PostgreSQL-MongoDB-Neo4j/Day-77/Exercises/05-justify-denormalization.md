# Exercise 05 — Justify One Denormalization

**Module:** 05 — Databases  
**Day:** 77 — Database Theory

## 1. Chosen Denormalization

`order_items.unit_santim`

The order item stores its own unit price even though the current menu price is available in `menu_items.unit_santim`.

## 2. Read Path

This value is used when:
- Displaying historical order receipts.
- Calculating the amount paid for an order.
- Reviewing previous transactions and financial records.

## 3. Authoritative Copy

- `menu_items.unit_santim` is authoritative for the current menu price.
- `order_items.unit_santim` is authoritative for the price charged when the order was placed.

These values represent different facts and must not overwrite each other.

## 4. Synchronization Mechanism

When an order is created, the application copies the current menu price into `order_items.unit_santim` within the order-creation database transaction.

After that, changing the menu price does not modify historical order items.

## 5. Conclusion

This denormalization is intentional because it preserves historical financial accuracy. It avoids changing old receipts whenever a restaurant updates its menu prices.
