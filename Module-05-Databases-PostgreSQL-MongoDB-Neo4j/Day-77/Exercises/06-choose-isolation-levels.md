# Exercise 06 — Pick the Isolation Level

**Module:** 05 — Databases  
**Day:** 77 — Database Theory

## 1. Courier Marking an Order Delivered

**Isolation Level:** Read Committed

**Reason:** PostgreSQL's default isolation level is sufficient for a normal status update when combined with a conditional update that checks the current order status. This prevents an invalid status transition.

## 2. Dashboard Summing Yesterday's Totals

**Isolation Level:** Repeatable Read

**Reason:** The dashboard needs a consistent database snapshot while calculating totals. Repeatable Read prevents the report from seeing changing data during the same transaction.

## 3. Decrementing the Last Portion of Doro Wat

**Isolation Level:** Serializable

**Reason:** Two customers may attempt to purchase the final portion simultaneously. Serializable protects against conflicting transactions. If PostgreSQL aborts a transaction, the application must retry it.

An atomic stock update with a condition that stock is greater than zero should also be used.

## 4. Customer Viewing Their Order History

**Isolation Level:** Read Committed

**Reason:** This is a normal read operation. It does not usually require a transaction-wide consistent snapshot, so PostgreSQL's default level is sufficient.

## 5. Conclusion

Isolation levels control how concurrent transactions interact.

Read Committed is suitable for most ordinary operations, Repeatable Read is useful for consistent reports, and Serializable is appropriate for operations requiring the strongest transaction guarantees.

