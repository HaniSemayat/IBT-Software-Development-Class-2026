# Exercise 02 — Extend the Order Schema

**Module:** 05 — Databases  
**Day:** 76 — Data Foundations  
**Project Context:** Addis Eats

## Objective

Extend the existing order schema with a `deliveryWindow` object containing:

- `startsAt`: Required ISO-8601 UTC timestamp.
- `endsAt`: Required ISO-8601 UTC timestamp.
- `instructions`: Optional string with a maximum length of 140 characters.

## 1. Schema Extension

The following property can be added inside the existing root-level `properties` object:

\`\`\`json
"deliveryWindow": {
  "type": "object",
  "required": ["startsAt", "endsAt"],
  "additionalProperties": false,
  "properties": {
    "startsAt": {
      "type": "string",
      "format": "date-time"
    },
    "endsAt": {
      "type": "string",
      "format": "date-time"
    },
    "instructions": {
      "type": "string",
      "maxLength": 140
    }
  }
}
\`\`\`

The `format` keyword describes the expected date-time format. A validator must support format assertion to enforce it.

## 2. Valid Payload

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
  "deliveryWindow": {
    "startsAt": "2026-03-14T08:00:00Z",
    "endsAt": "2026-03-14T10:00:00Z",
    "instructions": "Please call when you arrive."
  }
}
\`\`\`

**Expected result:** PASS.

Reason: Both required timestamps are present, use ISO-8601 UTC notation, and the optional instructions are within 140 characters.

## 3. Invalid Payload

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
  "deliveryWindow": {
    "startsAt": "2026-03-14T08:00:00Z",
    "instructions": "Please call when you arrive."
  }
}
\`\`\`

**Expected result:** FAIL.

**Reason:** The `endsAt` property is missing.

**Rejecting keyword:** `required`.

## Conclusion

The `required` keyword ensures both delivery timestamps exist whenever the deliveryWindow object is provided.

The `format` keyword describes the expected timestamp format, while `maxLength` limits the instructions to 140 characters.

The `additionalProperties: false` keyword prevents unexpected fields inside the delivery window.