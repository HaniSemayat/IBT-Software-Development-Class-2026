# Exercise 03 — JSON Failure Cases

**Module:** 05 — Databases  
**Day:** 76 — Data Foundations  
**Project Context:** Addis Eats

## Objective

Create five intentionally invalid JSON payloads and predict the error each one should produce.

## Case 1 — Trailing Comma

### Invalid payload

\`\`\`json
{
  "customerPhone": "+251911234567",
  "area": "Bole",
  "items": [],
}
\`\`\`

**Expected error:** JSON parsing error because of the trailing comma after the final property.

**Actual stage:** JSON parser.

**Reason:** JSON does not allow a comma after the last property.

## Case 2 — Single Quotes

### Invalid payload

\`\`\`json
{
  'customerPhone': '+251911234567',
  "area": "Bole",
  "items": []
}
\`\`\`

**Expected error:** JSON parsing error.

**Actual stage:** JSON parser.

**Reason:** JSON property names and string values must use double quotes.

## Case 3 — Money as a Float

### Invalid payload

\`\`\`json
{
  "customerPhone": "+251911234567",
  "area": "Bole",
  "totalSantim": 1255.50,
  "items": [
    {
      "sku": "doro-wat",
      "qty": 2
    }
  ]
}
\`\`\`

**Expected error:** The `totalSantim` field must be an integer, not a decimal number.

**Actual stage:** Schema validation, if `totalSantim` is defined with `"type": "integer"`.

**Reason:** Monetary values are represented as integer santim to avoid floating-point precision problems.

## Case 4 — Out-of-Range Quantity

### Invalid payload

\`\`\`json
{
  "customerPhone": "+251911234567",
  "area": "Bole",
  "items": [
    {
      "sku": "doro-wat",
      "qty": 15
    }
  ]
}
\`\`\`

**Expected error:** Quantity exceeds the maximum allowed value of 10.

**Rejecting keyword:** `maximum`.

**Actual stage:** JSON Schema validation.

## Case 5 — Unexpected Property

### Invalid payload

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
  "role": "admin"
}
\`\`\`

**Expected error:** Unexpected property `role` is not allowed.

**Rejecting keyword:** `additionalProperties: false`.

**Actual stage:** JSON Schema validation.

## Summary

| Case | Problem | Detection Stage |
|---|---|---|
| 1 | Trailing comma | JSON parsing |
| 2 | Single quotes | JSON parsing |
| 3 | Money represented as decimal | Schema validation |
| 4 | Quantity exceeds maximum | Schema validation |
| 5 | Unexpected property | Schema validation |

## Conclusion

JSON parsing checks whether the document follows JSON syntax.

JSON Schema validation checks whether a correctly parsed document follows the expected structure and rules.

These are separate operations and both are necessary.