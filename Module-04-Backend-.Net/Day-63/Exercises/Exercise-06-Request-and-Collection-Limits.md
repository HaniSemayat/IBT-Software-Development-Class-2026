# Day 63 – Exercise 6: Request and Collection Limits

## Objective
Protect the API from excessively large request bodies and collections.

## Improvements
- Configure a maximum request body size of 2 MB.
- Limit order item collections to 50 entries.
- Limit restaurant area collections to 20 entries.
- Clamp restaurant pagination limits between 1 and 100.

## Expected result
Oversized requests and collections are rejected.

Pagination cannot request an unlimited number of results.

## Security principle
Every request and collection should have a reasonable resource-consumption limit.