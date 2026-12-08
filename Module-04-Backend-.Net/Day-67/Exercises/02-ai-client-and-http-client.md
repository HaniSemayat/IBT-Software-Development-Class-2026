# Exercise 02 - AI Client and Typed HttpClient

## Objective
Separate AI provider communication from the complaint application logic.

## Implementation
- Added IAiClient and ClassifyComplaintAsync.
- Added HostedAiClient as the hosted provider adapter.
- Added FakeAiClient for disabled or offline operation.
- Registered the hosted client through IHttpClientFactory.
- Configured a 10-second HTTP timeout.
- Provider configuration is read from application configuration.

## Security
Provider credentials must be stored in .NET User Secrets or secure environment variables. Never commit API keys.

## Limitation
The provider URL, model name, and request contract are illustrative placeholders. No live provider request has been verified.
