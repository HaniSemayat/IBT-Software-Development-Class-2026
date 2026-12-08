# Exercise 06 - Classification Cache

## Objective
Avoid repeated provider calls for identical complaint text.

## Implementation
- Uses a SHA-256 content hash as the cache key.
- Uses IMemoryCache.
- Successful classifications are cached for 24 hours.
- Failed classifications are not cached.

## Benefits
- Reduces repeated provider requests.
- Helps control token usage and cost.
- Reduces repeated processing for identical input.

## Limitation
IMemoryCache is process-local. Entries disappear on restart and are not shared across multiple application instances.
