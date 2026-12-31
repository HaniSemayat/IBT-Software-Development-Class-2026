# Addis Eats API — Data Contract Standard

## 1. Purpose

This document defines how the Addis Eats API represents, validates, normalizes, and exchanges data.

The goal is to ensure that the frontend, backend, and database use consistent data formats.

## 2. API Data Format

- API: Addis Eats
- Backend: ASP.NET Core Web API
- Runtime: .NET 8
- Request and response format: JSON
- Character encoding: UTF-8
- Content type: application/json

## 3. Canonical Data Representations

| Data | Standard representation | Example |
|---|---|---|
| Money | Integer in santim | 125500 |
| Currency | ISO 4217 code | ETB |
| Timestamp | ISO 8601 UTC | 2026-03-14T08:22:41Z |
| Local timezone | IANA timezone | Africa/Addis_Ababa |
| Phone number | International format | +251911234567 |
| Identifier | Stable string ID | ord_4192 |

### Money

Money is represented as an integer in santim rather than a floating-point number.

For example, 1,255 ETB is represented as 125500 santim.

This avoids floating-point precision problems during calculations.

### Currency

The API uses the ISO 4217 currency code ETB for Ethiopian Birr.

### Timestamps

Timestamps are exchanged in ISO 8601 format using UTC and the Z suffix.

Example: 2026-03-14T08:22:41Z

Local scheduling and display should use the Africa/Addis_Ababa timezone.

### Phone numbers

Phone numbers should use a consistent international format.

Example: +251911234567

### Identifiers

Resources use stable string identifiers.

Example: ord_4192

## 4. Request Validation

Incoming requests must be validated before business logic is executed.

The JSON Schema is stored at:

../schemas/order.schema.json

The schema defines:

- Required properties
- Accepted data types
- Allowed delivery areas
- Phone number patterns
- Minimum and maximum quantities
- Array size limits
- Rejection of unexpected properties

Invalid requests must not be processed.

## 5. Validation Error Response

Invalid requests return HTTP 422 Unprocessable Content.

Example response:

{
  "code": "VALIDATION_ERROR",
  "message": "The request contains invalid fields.",
  "fieldErrors": [
    {
      "pointer": "/items/0/qty",
      "rule": "minimum",
      "message": "Quantity must be at least 1."
    }
  ]
}

The pointer identifies the invalid field using a JSON Pointer path.

## 6. Validation Fixtures

The fixtures directory contains example requests.

| File | Expected result | Reason |
|---|---|---|
| valid-order.json | PASS | All values satisfy the schema |
| invalid-qty.json | FAIL | Quantity is below the minimum |
| invalid-phone.json | FAIL | Phone number does not match the pattern |
| invalid-extra-property.json | FAIL | Contains an unexpected property |

These fixtures provide repeatable examples for testing the API contract.

## 7. Menu Item in Different Formats

The same menu item can be represented in JSON, XML, or CSV.

### JSON

{
  "sku": "doro-wat",
  "name": "Doro Wat",
  "unitSantim": 32000,
  "currency": "ETB",
  "area": "Bole"
}

### XML

<MenuItem>
  <Sku>doro-wat</Sku>
  <Name>Doro Wat</Name>
  <UnitSantim currency="ETB">32000</UnitSantim>
  <Area>Bole</Area>
</MenuItem>

### CSV

sku,name,unitSantim,currency,area
doro-wat,Doro Wat,32000,ETB,Bole

All three formats represent the same logical menu item.

## 8. Request Processing Pipeline

The API follows this general sequence:

1. Receive the incoming request as raw bytes.
2. Deserialize the JSON into a .NET request object.
3. Validate the request against the data contract.
4. Normalize values into canonical representations.
5. Map named fields into the appropriate application model.
6. Execute the business logic.
7. Persist the data using database constraints.
8. Serialize the response into JSON.

Validation must happen before business operations or database persistence.

## 9. Database Integrity

The database must enforce important integrity rules.

Examples:

- NOT NULL: required values cannot be missing.
- CHECK: quantities must be within allowed limits.
- UNIQUE: identifiers or other unique values cannot be duplicated.
- FOREIGN KEY: related records must reference existing records.

Application validation and database constraints work together to protect data quality.

## 10. References

- JSON: RFC 8259
- JSON Schema: Draft 2020-12
- CSV: RFC 4180
- Date and time: ISO 8601
- Currency codes: ISO 4217