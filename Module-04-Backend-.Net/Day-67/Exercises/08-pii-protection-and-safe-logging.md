# Exercise 08 - PII Protection and Safe Logging

## Objective
Reduce exposure of personal information when complaint text is sent for classification.

## Implementation
- The classification service sanitizes common Ethiopian mobile phone number formats.
- Original and sanitized text lengths can be logged for diagnostics.
- Complaint text and prompts must not be written to logs.
- Correlation identifiers can be used to trace processing.

## Important limitation
The current regular expression is not a complete PII detector. Names, addresses, email addresses, international phone formats, and other identifiers may remain. Expand sanitization before production use.

## Security principle
Only send the minimum information required for classification. Never send credentials, tokens, payment details, or entire database records.
