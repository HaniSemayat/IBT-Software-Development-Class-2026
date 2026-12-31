# Exercise 03 — Resolve Many-to-Many Relationships

**Module:** 05 — Databases  
**Day:** 77 — Database Theory

## 1. Courier and Order Relationship

A courier can be assigned to many orders, and an order can be reassigned to different couriers over time.

### Junction Table

`courier_assignments(id PK, courier_id FK, order_id FK, assigned_at, unassigned_at, assignment_status)`

**Attributes belonging to the relationship:**
- `assigned_at` — when the courier received the assignment.
- `unassigned_at` — when the assignment ended.
- `assignment_status` — the current state of that assignment.

These attributes describe the assignment, not the courier or order independently.

## 2. Restaurant and Promotion Relationship

A restaurant can participate in many promotions, and a promotion can apply to many restaurants.

### Junction Table

`restaurant_promotions(restaurant_id PK, FK, promotion_id PK, FK, starts_at, ends_at, restaurant_discount)`

**Attributes belonging to the relationship:**
- `starts_at` — when the promotion begins at that restaurant.
- `ends_at` — when the promotion ends at that restaurant.
- `restaurant_discount` — the restaurant-specific discount.

The composite primary key `(restaurant_id, promotion_id)` identifies each restaurant-promotion pairing.

## 3. Relationships

- One courier can have zero or many assignments.
- Each assignment belongs to exactly one courier.
- One order can have zero or many courier assignments over time.
- Each assignment belongs to exactly one order.
- One restaurant can participate in zero or many promotions.
- One promotion can apply to zero or many restaurants.

## 4. Conclusion

Many-to-many relationships are resolved using junction tables. These tables contain foreign keys referencing both related entities and can store additional attributes describing their relationship.
