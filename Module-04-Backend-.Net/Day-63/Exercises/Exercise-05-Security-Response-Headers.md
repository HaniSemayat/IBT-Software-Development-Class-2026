# Day 63 – Exercise 5: Security Response Headers

## Objective
Add security-related HTTP response headers.

## Required headers
- X-Content-Type-Options: nosniff
- X-Frame-Options: DENY
- Referrer-Policy: no-referrer
- Content-Security-Policy: default-src 'none'

The Server response header should also be removed where possible.

## Expected result
API responses contain the required security headers.

## Evidence
Capture a screenshot from the browser Developer Tools Network tab showing the response headers.

Save the screenshot as:

`Day-63/Exercises/security-headers.png`

## Security principle
Response headers help reduce browser-based attack surfaces and information disclosure.