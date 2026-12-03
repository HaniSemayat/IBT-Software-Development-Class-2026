# Exercise 04 – Image Signature Validation

## Goal
Inspect the actual bytes of an uploaded file instead of trusting its name or MIME type.

## Signatures
- JPEG begins with `FF D8 FF`.
- PNG begins with `89 50 4E 47 0D 0A 1A 0A`.
- WEBP contains `RIFF` at bytes 0–3 and `WEBP` at bytes 8–11.

A mismatch returns `FILE_SIGNATURE_INVALID`.

## Verification
Rename a text file to `.jpg` and submit it with `image/jpeg`. It should fail signature validation.
