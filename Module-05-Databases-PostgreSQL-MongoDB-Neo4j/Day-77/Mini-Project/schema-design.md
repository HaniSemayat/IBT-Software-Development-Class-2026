# Addis Eats — Database Schema Design

**Module:** 05 — Databases  
**Day:** 77 — Database Theory  
**Project:** Addis Eats API  
**Database:** PostgreSQL  
**Design Standard:** Third Normal Form (3NF)

---

## 1. Project Overview

Addis Eats is a food ordering and delivery application connecting customers, restaurants, menu items, couriers, and payments.

This document defines the relational database structure for the Addis Eats API. It serves as the blueprint for the PostgreSQL implementation in Day 78.

The design prioritizes:
- Data integrity and consistency.
- Reduced unnecessary duplication.
- Reliable order and payment records.
- Clear relationships between entities.
- Historical accuracy of financial information.

## 2. Entities and Relationships

The database contains eight main entities:

1. Customers
2. Restaurants
3. Menu Items
4. Orders
5. Order Items
6. Payments
7. Couriers
8. Courier Assignments

## 3. Entity Relationship Diagram

```mermaid
erDiagram
    CUSTOMERS ||--o{ ORDERS : places
    RESTAURANTS ||--o{ ORDERS : receives
    RESTAURANTS ||--o{ MENU_ITEMS : offers
    ORDERS ||--|{ ORDER_ITEMS : contains
    MENU_ITEMS ||--o{ ORDER_ITEMS : appears_in
    ORDERS ||--o{ PAYMENTS : has
    COURIERS ||--o{ COURIER_ASSIGNMENTS : receives
    ORDERS ||--o{ COURIER_ASSIGNMENTS : assigned_to

    CUSTOMERS {
        string id PK
        string name
        string phone UK
        string area
    }

    RESTAURANTS {
        string id PK
        string name
        string phone
        string licence_no UK
    }

    MENU_ITEMS {
        string id PK
        string restaurant_id FK
        string sku
        string name
        int unit_santim
    }

    ORDERS {
        string id PK
        string customer_id FK
        string restaurant_id FK
        string placed_at
        string status
        int total_santim
    }

    ORDER_ITEMS {
        string order_id PK, FK
        string menu_item_id PK, FK
        int qty
        int unit_santim
    }

    PAYMENTS {
        string id PK
        string order_id FK
        string telebirr_ref UK
        int amount_santim
        string currency
        string status
    }

    COURIERS {
        string id PK
        string name
        string phone UK
    }

    COURIER_ASSIGNMENTS {
        string id PK
        string courier_id FK
        string order_id FK
        string assigned_at
        string unassigned_at
        string assignment_status
    }
```

## 4. Relations in Third Normal Form

### 4.1 Customers

`customers(id PK, name, phone UNIQUE, area)`

- `id`: Stable customer identifier.
- `name`: Customer's name.
- `phone`: Normalized Ethiopian phone number.
- `area`: Customer's delivery area.

### 4.2 Restaurants

`restaurants(id PK, name, phone, licence_no UNIQUE)`

- `id`: Stable restaurant identifier.
- `name`: Restaurant name.
- `phone`: Restaurant contact number.
- `licence_no`: Unique business licence number.

### 4.3 Menu Items

`menu_items(id PK, restaurant_id FK, sku, name, unit_santim)`

- `id`: Menu item identifier.
- `restaurant_id`: Restaurant offering the item.
- `sku`: Restaurant-specific item code.
- `name`: Menu item name.
- `unit_santim`: Current menu price in ETB santim.

**Unique constraint:** `(restaurant_id, sku)`.

### 4.4 Orders

`orders(id PK, customer_id FK, restaurant_id FK, placed_at, status, total_santim)`

- `id`: Unique order identifier.
- `customer_id`: Customer who placed the order.
- `restaurant_id`: Restaurant receiving the order.
- `placed_at`: Order creation timestamp.
- `status`: Current order status.
- `total_santim`: Total order amount in santim.

### 4.5 Order Items

`order_items(order_id PK, FK, menu_item_id PK, FK, qty, unit_santim)`

- `order_id`: Related order.
- `menu_item_id`: Ordered menu item.
- `qty`: Quantity ordered.
- `unit_santim`: Historical unit price at purchase time.

The composite primary key is `(order_id, menu_item_id)`.

### 4.6 Payments

`payments(id PK, order_id FK, telebirr_ref UNIQUE, amount_santim, currency, status)`

- `id`: Payment identifier.
- `order_id`: Related order.
- `telebirr_ref`: Unique payment reference when available.
- `amount_santim`: Payment amount in santim.
- `currency`: ISO 4217 currency code, ETB.
- `status`: Payment status.

An order may have multiple payment attempts.

### 4.7 Couriers

`couriers(id PK, name, phone UNIQUE)`

- `id`: Courier identifier.
- `name`: Courier name.
- `phone`: Normalized Ethiopian phone number.

### 4.8 Courier Assignments

`courier_assignments(id PK, courier_id FK, order_id FK, assigned_at, unassigned_at, assignment_status)`

- `id`: Assignment identifier.
- `courier_id`: Assigned courier.
- `order_id`: Related order.
- `assigned_at`: Assignment timestamp.
- `unassigned_at`: Assignment completion timestamp.
- `assignment_status`: Assignment state.

This table preserves courier reassignment history.

---

## 5. Foreign-Key Delete Rules

| Relationship | Delete Rule | Reason |
|---|---|---|
| Orders → Customers | RESTRICT | Preserve financial records; anonymize customers instead. |
| Orders → Restaurants | RESTRICT | Preserve historical order information. |
| Menu Items → Restaurants | RESTRICT | Prevent deleting restaurants that still own menu items. |
| Order Items → Orders | CASCADE | Order items have no independent meaning without their order. |
| Order Items → Menu Items | RESTRICT | Preserve historical order references. |
| Payments → Orders | RESTRICT | Protect financial transaction records. |
| Courier Assignments → Couriers | RESTRICT | Preserve assignment history. |
| Courier Assignments → Orders | CASCADE | Assignment records belong to their order. |

**Note:** Deleting important business records should generally be avoided. Use archival or soft deletion where appropriate.

---

## 6. Integrity Constraints and Validation

### 6.1 Entity Integrity

Every table has a primary key.

Primary keys must be unique and NOT NULL.

### 6.2 Referential Integrity

Foreign keys must reference existing records.

The database must prevent orphaned orders, payments, menu items, and assignments.

### 6.3 Domain Integrity

The following constraints are required:

| Column | Constraint |
|---|---|
| customers.name | NOT NULL, non-empty |
| customers.phone | NOT NULL, UNIQUE, valid normalized phone |
| customers.area | NOT NULL, one of the approved Addis sub-city values |
| restaurants.name | NOT NULL, non-empty |
| restaurants.licence_no | NOT NULL, UNIQUE |
| menu_items.name | NOT NULL, non-empty |
| menu_items.unit_santim | CHECK >= 0 |
| menu_items.restaurant_id | NOT NULL |
| orders.placed_at | NOT NULL, valid UTC timestamp |
| orders.status | NOT NULL, approved order status |
| orders.total_santim | CHECK >= 0 |
| order_items.qty | CHECK between 1 and 10 |
| order_items.unit_santim | CHECK >= 0 |
| payments.amount_santim | CHECK > 0 |
| payments.currency | CHECK = 'ETB' |
| payments.status | NOT NULL, approved payment status |
| couriers.name | NOT NULL, non-empty |
| couriers.phone | NOT NULL, UNIQUE, valid normalized phone |
| courier_assignments.assigned_at | NOT NULL, valid UTC timestamp |
| courier_assignments.unassigned_at | NULL or >= assigned_at |

Additional rules:
- Foreign keys must be NOT NULL unless the relationship is explicitly optional.
- `telebirr_ref` may be NULL before a payment reference is received.
- `unassigned_at` may be NULL while an assignment is active.
- Text fields must not contain only whitespace.
- Status values must match the API's approved status vocabulary.

---

## 7. Day 76 Canonical Data Standards

The database must follow the canonical data contract established on Day 76.

| Data | Canonical Standard |
|---|---|
| Currency | ETB (ISO 4217) |
| Money | Integer santim, never floating-point money |
| Timestamps | ISO 8601 UTC |
| Local timezone | Africa/Addis_Ababa |
| Phone numbers | Normalized Ethiopian phone format |
| Quantity | Positive integer, maximum 10 |
| Delivery areas | Approved Addis sub-city values |
| JSON validation | JSON Schema Draft 2020-12 |
| Validation errors | HTTP 422 with the agreed error response structure |

The database stores money as integer santim. Currency formatting and timezone presentation are handled at the application boundary.

---

## 8. Intentional Denormalization

### Historical Order Item Price

**Duplicated value:** `order_items.unit_santim`

**Other copy:** `menu_items.unit_santim`

**Reason:** The current menu price and historical purchase price represent different facts.

**Authoritative copies:**
- `menu_items.unit_santim` is authoritative for today's price.
- `order_items.unit_santim` is authoritative for the price charged on a particular order.

**Synchronization mechanism:**

When an order is created, the application copies the current menu price into the order item within the same database transaction.

Historical order prices are never automatically changed when menu prices are updated.

---

## 9. Additional Design Decisions

1. Surrogate primary keys are used for most entities because business identifiers can change.
2. Natural identifiers are protected with UNIQUE constraints where appropriate.
3. `order_items` uses a composite primary key because each menu item appears at most once per order under this design.
4. Payments are separate from orders to preserve payment attempts and transaction history.
5. Courier assignments are separate from couriers and orders to preserve reassignment history.
6. Important financial and business records should be retained rather than casually deleted.
7. The design uses normalized relations and only introduces duplication when it preserves a distinct historical fact.

---

## 10. Conclusion

This schema provides a normalized relational foundation for Addis Eats.

It defines eight entities, their keys, relationships, integrity constraints, delete rules, and intentional denormalization.

The design will guide the PostgreSQL implementation in Day 78. The actual SQL tables, constraints, and indexes must be tested against the application requirements before production use.
