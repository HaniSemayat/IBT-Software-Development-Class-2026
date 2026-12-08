# Day 67 - AI Model Integration

## Addis Eats AI Complaint Classification

This capstone introduces an AI-assisted complaint classification workflow using C# and ASP.NET Core.

### Architecture
- Customers submit complaints through POST /api/v1/orders/{id}/complaints.
- The customer must be authenticated and authorized to access the order.
- Complaints are stored and an event is published before the API returns HTTP 201.
- Classification is processed separately through the development processing endpoint.
- IAiClient separates the application from the hosted AI provider.
- AI is disabled by default and FakeAiClient is used when Ai:Enabled is false.
- The hosted client has a 10-second HTTP timeout.

### Classification safeguards
- Allowed categories: Late, MissingItem, FoodQuality, Payment, Courier, Other.
- Model output is parsed and validated before use.
- Unknown categories become Other.
- Confidence is constrained to the range 0 to 1.
- Unusable output falls back to Other.
- Complaint text is sanitized before being sent to the AI client.
- Successful classifications are cached for 24 hours.
- Failed classifications are not cached.
- Prompts and complaint contents must never be written to application logs.

### Configuration
The hosted provider is not configured for this learning implementation. The model name, URL, and chat request format are provisional. Do not set Ai:Enabled to true until a real compatible provider and credentials have been configured through .NET User Secrets or environment variables.

### Development processing
The development-only endpoint is POST /api/v1/dev/complaints/process. It is available only in the Development environment. It manually processes pending complaint events; a production background worker is outside the scope of Day 67.

### Verification status
- API build succeeded with zero errors.
- One existing obsolete BadHttpRequestException warning may appear depending on the build state.
- Live provider calls and end-to-end AI integration have not been verified.
- The complaint store and event queue are in-memory and are not durable across application restarts.

### Production considerations
Use durable persistence, a durable queue, a distributed cache, provider-specific configuration, monitoring, rate limits, retention policies, and expanded PII detection before production deployment.
