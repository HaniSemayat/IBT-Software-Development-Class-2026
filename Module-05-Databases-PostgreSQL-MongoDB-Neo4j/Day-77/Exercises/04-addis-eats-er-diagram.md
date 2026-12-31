# Exercise 04 — Addis Eats ER Diagram

**Module:** 05 — Databases  
**Day:** 77 — Database Theory

## 1. ER Diagram

The following diagram represents the six core Addis Eats tables plus couriers and their assignment relationship.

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
        string sku PK
        string restaurant_id FK
        string name
        int unit_santim
    }
    ORDERS {
        string id PK
        string customer_id FK
        string restaurant_id FK
        string status
        int total_santim
    }
    ORDER_ITEMS {
        string order_id PK, FK
        string sku PK, FK
        int qty
        int unit_santim
    }
    PAYMENTS {
        string id PK
        string order_id FK
        string telebirr_ref UK
        int amount_santim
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
        datetime assigned_at
        datetime unassigned_at
    }
```

## 2. Relationship Sentence Pairs

1. **Customer — Order**
   - A customer may place zero or many orders.
   - Each order belongs to exactly one customer.

2. **Restaurant — Order**
   - A restaurant may receive zero or many orders.
   - Each order belongs to exactly one restaurant.

3. **Restaurant — Menu Item**
   - A restaurant may offer zero or many menu items.
   - Each menu item belongs to exactly one restaurant.

4. **Order — Order Item**
   - An order contains one or more order items.
   - Each order item belongs to exactly one order.

5. **Menu Item — Order Item**
   - A menu item may appear in zero or many order items.
   - Each order item references exactly one menu item.

6. **Order — Payment**
   - An order may have zero or many payment records.
   - Each payment belongs to exactly one order.

7. **Courier — Courier Assignment**
   - A courier may have zero or many assignments.
   - Each assignment belongs to exactly one courier.

8. **Order — Courier Assignment**
   - An order may have zero or many courier assignments over time.
   - Each assignment belongs to exactly one order.

## 3. Conclusion

The ER diagram uses primary keys, foreign keys, and crow's-foot notation to represent relationships, cardinality, and optionality. Junction tables resolve many-to-many relationships.

