namespace AddisEats.Api.AI;

public enum ComplaintCategory
{
    Late,
    MissingItem,
    FoodQuality,
    Payment,
    Courier,
    Other
}

public sealed record Classification(
    ComplaintCategory Category,
    double Confidence);

public interface IAiClient
{
    Task<AddisEats.Api.Common.Result<Classification>>
        ClassifyComplaintAsync(string text, CancellationToken ct);
}
