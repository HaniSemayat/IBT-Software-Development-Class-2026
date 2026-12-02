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
