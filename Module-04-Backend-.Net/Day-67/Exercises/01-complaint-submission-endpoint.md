# Exercise 01 - Complaint Submission Endpoint

## Objective
Accept customer complaints without making the customer wait for AI processing.

## Implementation
- Added POST /api/v1/orders/{id}/complaints.
- Requires the Customer role.
- Loads the requested order and checks CreateComplaint authorization.
- Validates the complaint request using data annotations.
- Stores the complaint with Pending status.
- Publishes a ComplaintRaised event.
- Returns HTTP 201 immediately after storage and event publication.

## Important principle
The customer-facing request does not wait for an AI provider. Complaint submission remains independent of AI availability.

## Verification
The API build succeeded. An authenticated end-to-end complaint submission test remains to be performed.
