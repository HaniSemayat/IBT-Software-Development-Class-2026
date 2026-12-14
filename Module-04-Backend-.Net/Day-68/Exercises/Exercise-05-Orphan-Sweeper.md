# Exercise 05 - Orphaned Image Cleanup

The maintenance worker runs an orphaned-file cleanup once per hour.

It compares stored image files with references in MenuStore and OrderStore.

Only unreferenced image files older than 24 hours are eligible for deletion. This grace period protects newly uploaded files.

The worker passes the host stopping token to delays and cleanup operations so the application can shut down gracefully.
