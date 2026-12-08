# Day 67 - AI Complaint Classification

## Request flow
1. A customer submits a complaint against an order.
2. The API loads the order and checks the customer authorization policy.
3. The complaint is stored with Pending status.
4. A ComplaintRaised event is published.
5. The API returns HTTP 201 without waiting for an AI response.
6. The development processor handles pending events separately.
7. The classifier validates the result and updates the complaint, or uses the GeneralSupport fallback.

## API routes
- POST /api/v1/orders/{id}/complaints - authenticated customer complaint submission.
- POST /api/v1/dev/complaints/process - Development-only manual event processing.

## AI client
IAiClient provides the application boundary. HostedAiClient uses HttpClient with a 10-second timeout. FakeAiClient is selected when Ai:Enabled is false.

The hosted request contract is illustrative and must be adapted to the chosen provider. No live provider is configured in this repository.

## Data and reliability limitations
The current complaint store and queue are in-memory. They are suitable for this learning project but do not provide durable storage or guaranteed event delivery. Day 68 covers background processing concepts.
