# Exercise 03 – Extension and Content-Type Validation

## Goal
Accept only JPG, JPEG, PNG, and WEBP images.

## Rules
The extension and declared content type must agree:
- `.jpg` / `.jpeg` → `image/jpeg`
- `.png` → `image/png`
- `.webp` → `image/webp`

The extension comparison is case-insensitive.

## Security note
`FileName` and `ContentType` are client-supplied values. They are not proof that the file is a genuine image.

## Verification
Try a permitted extension with an incorrect content type and an unsupported extension. Both should be rejected.
