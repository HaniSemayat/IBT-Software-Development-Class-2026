# Exercise 01 — Data Classification

**Module:** 05 — Databases  
**Day:** 76 — Data Foundations  
**Project Context:** Addis Eats

## Objective

Classify ten datasets as structured, semi-structured, or unstructured, identify the appropriate storage technology, and justify each decision.

## Solutions

| # | Dataset | Data Shape | Module 5 Storage | Justification |
|---|---|---|---|---|
| 1 | Order totals | Structured | PostgreSQL | Order totals have predictable fields and numeric values that require accurate storage and validation. |
| 2 | A dish photograph | Unstructured | Object/File Storage | An image contains binary data without a fixed database field structure; the database can store its file path and metadata. |
| 3 | A courier GPS trail | Semi-structured | MongoDB | GPS events contain timestamps, coordinates, and potentially varying metadata for each location update. |
| 4 | Restaurant opening hours | Structured | PostgreSQL | Opening hours follow predictable days and time fields that can be stored and queried consistently. |
| 5 | A support-call recording | Unstructured | Object/File Storage | Audio recordings are binary media files without a fixed relational structure. |
| 6 | A TeleBirr settlement report | Structured | PostgreSQL | Settlement records contain consistent transaction references, amounts, dates, and statuses that require reliable financial queries. |
| 7 | Customer addresses | Structured | PostgreSQL | Customer address information can be represented using defined fields such as street, area, city, and phone number. |
| 8 | A scanned CBE slip | Unstructured | Object/File Storage | A scanned slip is an image or document; its file can be stored separately while PostgreSQL stores its reference and metadata. |
| 9 | Delivery status events | Semi-structured | MongoDB | Events may have different properties depending on the event type, making a flexible document structure useful. |
| 10 | Menu prices | Structured | PostgreSQL | Menu prices have predictable values and should use integer santim amounts to avoid floating-point errors. |

## Conclusion

Structured data belongs naturally in PostgreSQL because it has predictable fields and benefits from relationships and constraints.

Semi-structured data can be stored in MongoDB because documents support flexible fields and nested information.

Unstructured files such as photographs, audio recordings, and scanned documents belong in object or file storage. Their paths and metadata can be recorded in a database.

**Key principle:** Choose storage based on the shape and requirements of the data, not simply its file extension.