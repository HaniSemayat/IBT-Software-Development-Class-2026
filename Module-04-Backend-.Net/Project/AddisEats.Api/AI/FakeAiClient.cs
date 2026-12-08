using AddisEats.Api.Common;

namespace AddisEats.Api.AI;

public sealed class FakeAiClient : IAiClient
{
    public Task<Result<Classification>> ClassifyComplaintAsync(
        string text,
        CancellationToken ct)
    {
        // AI is disabled. Keep the complaint in the general support queue.
        return Task.FromResult(
            Result<Classification>.Ok(
                new Classification(ComplaintCategory.Other, 0.0)));
    }
}
