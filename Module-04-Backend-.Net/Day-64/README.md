# Day 64 – Secure Image Uploads

This day extends the existing AddisEats API with secure image upload and retrieval.

## Implemented features
- Multipart form uploads.
- 5 MB file limit and empty-file rejection.
- Extension, content-type, and file-signature validation.
- Generated GUID storage filenames.
- Local storage outside `wwwroot`.
- Public restaurant menu-photo reads.
- Owner-authorized restaurant menu-photo uploads.
- Assigned-courier confirmation-photo uploads.
- Authorized private order-confirmation photo reads.
- Safe replacement ordering and cleanup logging.

## Exercises
See the `Exercises` directory for exercises 01–08.

## Storage location
Default: `%LocalAppData%\AddisEats\uploads`

Optional configuration:
`Uploads:Directory`

## Important project limitation
The existing API uses in-memory menu and order stores. Photo metadata is held in those models and is not durable across API restarts. Persistent database storage is a separate future task.
