# Exercise 01 – Multipart Upload Basics

## Goal
Understand how an HTTP client sends a file using `multipart/form-data`.

## Implementation
The API accepts an `ImageUploadForm` containing:
- `File`: the uploaded image (`IFormFile`)
- `Caption`: optional text describing the image

The menu-photo and order-confirmation endpoints use `[FromForm]`.

## Key points
- A file upload is not a normal JSON request.
- `IFormFile` exposes the submitted filename, declared content type, length, and stream.
- The original filename is display metadata only. It must never become the server storage path.

## Verification
Send a multipart request with a caption and a supported image. Confirm that the endpoint returns `201 Created`.
