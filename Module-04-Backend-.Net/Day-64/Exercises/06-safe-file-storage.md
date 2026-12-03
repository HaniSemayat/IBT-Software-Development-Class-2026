# Exercise 06 – Safe File Storage

## Goal
Store uploaded images safely outside the web root.

## Implementation
- Local storage defaults to `%LocalAppData%\AddisEats\uploads`.
- The directory can be configured using `Uploads:Directory`.
- Stored filenames are generated GUIDs with validated extensions.
- The client filename is never used as a path.
- Storage validates the stored filename and resolves the final path before file access.

## Verification
Upload an image and inspect the configured storage folder. Confirm that the filename is generated and the file is not placed under `wwwroot`.
