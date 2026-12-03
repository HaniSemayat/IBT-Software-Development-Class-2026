# Exercise 08 – Replacement, Cleanup, and Multiple Uploads

## Goal
Understand safe replacement and verify that multiple uploads are independent.

## Replacement sequence
1. Save the new file using a new generated name.
2. Update the resource metadata.
3. Delete the previous stored file.
4. If deletion of the old file fails, log the failure without losing the new metadata.

## Verification
- Upload a menu photo.
- Upload a replacement photo for the same menu item.
- Confirm the new photo is served and the old file is cleaned up.
- Upload three separate images to three different menu items.
- Confirm that each menu item serves its own image.

## Note
The current project uses in-memory stores. Metadata changes are therefore lost when the API process restarts. Durable metadata requires a persistent database, which is outside this upload implementation.
