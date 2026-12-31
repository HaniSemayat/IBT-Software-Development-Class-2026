# Exercise 05 — Translate Payment Advice from XML to JSON

**Module:** 05 — Databases  
**Day:** 76 — Data Foundations  
**Project Context:** Addis Eats

## Objective

Translate the CBE payment advice XML into JSON while applying the six canonical data forms.

## 1. Original XML

The source payment advice contains:

- Reference: CBE-2026-0314-88214
- Value date: 2026-03-14
- Amount: 1255.00 ETB
- Debtor: Almaz Bekele
- Account: 1000234567890
- Addis Eats order reference: ord_4192
- Payment status: settled
- Narrative: Addis Eats order & delivery

## 2. Converted JSON

\`\`\`json
{
  "paymentReference": "CBE-2026-0314-88214",
  "valueDate": "2026-03-14",
  "amountSantim": 125500,
  "currency": "ETB",
  "debtor": {
    "name": "Almaz Bekele",
    "account": "1000234567890"
  },
  "order": {
    "orderId": "ord_4192",
    "status": "settled"
  },
  "narrative": "Addis Eats order & delivery"
}
\`\`\`

## 3. Applying the Canonical Forms

### Currency attribute

The XML stores the currency as an attribute:

\`\`\`xml
<Amount currency="ETB">1255.00</Amount>
\`\`\`

In JSON, the currency becomes a separate property:

\`\`\`json
"currency": "ETB"
\`\`\`

### Value date

The XML provides:

\`\`\`xml
<ValueDate>2026-03-14</ValueDate>
\`\`\`

The JSON representation remains:

\`\`\`json
"valueDate": "2026-03-14"
\`\`\`

This is a calendar date, not a timestamp. No time or timezone should be invented.

### Amount

The XML amount is 1255.00 ETB.

Since 1 ETB equals 100 santim:

1255.00 × 100 = 125500 santim.

The JSON representation becomes:

\`\`\`json
"amountSantim": 125500
\`\`\`

This stores money as an integer and avoids floating-point arithmetic.

### Identifiers

The payment reference, account number, and order ID are represented as strings.

This prevents loss of leading zeros or numeric precision.

### Narrative

The XML uses `&amp;` to represent an ampersand.

After XML parsing, the JSON string contains the actual `&` character:

\`\`\`json
"narrative": "Addis Eats order & delivery"
\`\`\`

## 4. Canonical Forms Summary

| Concept | Applied Form |
|---|---|
| Money | 125500 integer santim |
| Currency | "ETB" |
| Date | "2026-03-14" |
| Timestamp | Not supplied by the source; do not invent one |
| Local timezone | Africa/Addis_Ababa when displaying local times |
| Phone | Not supplied by the source |
| Identifiers | Strings |

## Conclusion

XML attributes and elements can be translated into JSON properties.

The currency attribute becomes a separate JSON field, the value date remains a date string, and the amount is converted from 1255.00 ETB into 125500 integer santim.

The conversion must preserve the original meaning without inventing information that was not present in the XML.