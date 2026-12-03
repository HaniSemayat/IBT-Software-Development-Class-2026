# Exercise 02 – File Size Validation

## Goal
Reject empty files and files larger than 5 MB.

## Rules
- Empty file: `FILE_EMPTY`, HTTP 400.
- File larger than 5 MB: `FILE_TOO_LARGE`, HTTP 400.
- Request-level body overflow may be rejected with HTTP 413 by Kestrel and the existing exception middleware.

## Implementation
The file validation layer checks `IFormFile.Length`.
The upload endpoints allow a small multipart overhead above 5 MB while retaining the existing 2 MB global Kestrel limit for other endpoints.

## Verification
Test an empty file, a file below 5 MB, and a file above 5 MB.
