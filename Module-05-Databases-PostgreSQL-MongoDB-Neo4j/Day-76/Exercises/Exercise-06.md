# Exercise 06 — Trace the Data Conversions

**Module:** 05 — Databases  
**Day:** 76 — Data Foundations  
**Project Context:** Addis Eats API (.NET)

## Objective

Trace one endpoint from the Module 4 Addis Eats API through the eight stages of request handling. Identify the formats involved and one possible conversion error at each stage.

## Selected Endpoint

**HTTP Method:** POST

**Endpoint:** `/api/orders`

**Purpose:** Allow an authenticated customer to create an order.

## Example Request

\`\`\`json
{
  "customerPhone": "+251911234567",
  "area": "Bole",
  "items": [
    {
      "sku": "doro-wat",
      "qty": 2
    }
  ],
  "note": null
}
\`\`\`

## The Eight Steps

### 1. Receive Raw Bytes

**Conversion:** HTTP request body → raw bytes.

The server receives the request body as bytes over HTTP.

**Possible problem:** Incorrect character encoding may corrupt Amharic characters or other UTF-8 text.

### 2. Deserialize

**Conversion:** UTF-8 JSON bytes → C# request object.

The .NET API uses JSON deserialization to convert the incoming JSON into a request DTO.

**Possible problem:** Invalid JSON syntax or an incorrect data type can cause deserialization to fail.

### 3. Validate

**Conversion:** Deserialized request object → validated request.

The API checks required fields, phone format, allowed delivery areas, item quantity limits, and unexpected properties.

**Possible problem:** Accepting a quantity of zero or an invalid phone number can allow bad data into the application.

### 4. Normalize

**Conversion:** Validated request → canonical values.

Examples:

- Phone: `0911234567` becomes `+251911234567`.
- Money: ETB values are represented as integer santim.
- Timestamps: Dates and times are represented using ISO-8601 UTC.
- Identifiers: IDs are represented as strings.

**Possible problem:** Storing money as a floating-point number can introduce rounding errors.

### 5. Map to a Domain Type

**Conversion:** Validated request DTO → domain Order model.

The application copies only explicitly allowed fields into its domain model.

The server generates its own order ID, status, and placement timestamp.

**Possible problem:** Spreading or copying the entire request into the domain model could allow a client to manipulate server-controlled properties.

### 6. Execute the Use Case

**Conversion:** Domain Order → application business operation.

The order service checks business rules, calculates the total, and processes the order.

For example, it calculates the item subtotal and delivery fee using integer santim.

**Possible problem:** Trusting a total supplied by the client instead of calculating it on the server could allow incorrect payment amounts.

### 7. Persist

**Conversion:** Domain Order → database representation.

The order and its items are stored. In the Module 5 architecture, PostgreSQL will store the structured order records and their relationships.

**Possible problem:** Missing foreign-key, NOT NULL, or CHECK constraints could allow invalid or inconsistent records.

### 8. Serialize the Response

**Conversion:** Domain result → JSON response bytes.

The API converts the result into JSON and sends it back to the client.

Example response:

\`\`\`json
{
  "orderId": "ord_4192",
  "status": "pending",
  "totalSantim": 69000,
  "currency": "ETB",
  "placedAt": "2026-03-14T08:22:41Z"
}
\`\`\`

**Possible problem:** Serializing timestamps without a clear timezone or returning monetary values as floating-point numbers can cause inconsistent client displays.

## Summary Table

| Step | Input Format | Output Format | Possible Failure |
|---|---|---|---|
| 1. Receive | HTTP request | Raw bytes | Incorrect encoding |
| 2. Deserialize | JSON bytes | C# DTO | Invalid JSON or wrong type |
| 3. Validate | C# DTO | Validated request | Invalid quantity or phone |
| 4. Normalize | Validated values | Canonical values | Money rounding errors |
| 5. Map | Request DTO | Domain Order | Client-controlled properties copied |
| 6. Execute | Domain Order | Business result | Incorrect total calculation |
| 7. Persist | Domain model | Database records | Missing database constraints |
| 8. Serialize | Domain result | JSON response | Ambiguous dates or money formats |

## Conclusion

The request-handling pipeline protects the application from invalid data and unsafe conversions.

Parsing, validation, normalization, mapping, business logic, persistence, and serialization have different responsibilities.

The API should validate untrusted input at its boundary, use canonical representations internally, and rely on database constraints as an independent layer of data protection.