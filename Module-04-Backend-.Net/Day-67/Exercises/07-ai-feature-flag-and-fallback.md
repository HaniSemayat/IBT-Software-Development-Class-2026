# Exercise 07 - AI Feature Flag and Fallback

## Objective
Keep the complaint workflow available when AI is disabled or unavailable.

## Implementation
- Ai:Enabled controls hosted AI selection.
- When false or missing, FakeAiClient is selected.
- HostedAiClient is selected only when explicitly enabled.
- Unusable or failed classification falls back to Other and GeneralSupport.
- Complaint submission does not depend on successful classification.

## Safe configuration
AI remains disabled until a real provider endpoint and credentials are configured.

## Verification status
The API compiled successfully. Live provider behavior has not been tested.
