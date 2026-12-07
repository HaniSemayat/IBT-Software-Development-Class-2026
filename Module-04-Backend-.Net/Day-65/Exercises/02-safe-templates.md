# Exercise 02 – Safe Email Templates

## Goal
Use separate HTML and plain-text templates.

## Implementation
The order-confirmation templates use placeholders for the order reference, total, and local time.

HTML substitutions use `WebUtility.HtmlEncode`. Subject values must have control characters and CR/LF removed to prevent header injection.

The generated email includes both HTML and text content.
