# Exercise 02 — Diagnose the Delivery-Tracking Table

**Module:** 05 — Databases  
**Day:** 77 — Database Theory

## 1. Original Relation

`tracking(order_id, courier_name, courier_phone, event_at, status, area_name, area_code)`

Assume each row represents one tracking event, identified by `(order_id, event_at)`.

## 2. Normalization Violations

### First Normal Form (1NF)
The table satisfies 1NF only if every column contains one atomic value and each row represents one event. Repeating groups or multiple values in a cell would violate 1NF.

### Second Normal Form (2NF)
With the composite key `(order_id, event_at)`, courier and area information may depend on only part of the key. These partial dependencies should be separated.

### Third Normal Form (3NF)
There are transitive dependencies:

- `courier_name → courier_phone`
- `area_name → area_code`

Courier phone belongs with courier information, while area code belongs with area information.

## 3. Normalized Relations (3NF)

### Couriers
`couriers(id PK, name, phone UNIQUE)`

### Areas
`areas(id PK, name UNIQUE, area_code UNIQUE)`

### Orders
`orders(id PK, ...)`

### Tracking Events
`tracking_events(id PK, order_id FK, courier_id FK, area_id FK, event_at, status)`

## 4. Relationships

- One order can have many tracking events.
- Each tracking event belongs to one order.
- One courier can be associated with many tracking events.
- Each tracking event references one courier.
- One area can appear in many tracking events.
- Each tracking event references one area.

## 5. Conclusion

The original table mixes tracking events, courier details, and area details. Separating these facts into four relations reduces duplication and prevents update, insertion, and deletion anomalies.

**Note:** The exact candidate key and normal-form analysis depend on the business rules. This exercise assumes `(order_id, event_at)` uniquely identifies an event and that each event has one courier and one area.
