using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;
using AddisEats.Api.Common;

namespace AddisEats.Api.AI;

public sealed class ComplaintClassificationService
{
    private static readonly Regex EthiopianPhonePattern = new(
        @"(?<!\d)(?:\+251|251|0)?[79]\d{8}(?!\d)",
        RegexOptions.Compiled);

    private readonly IAiClient _client;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ComplaintClassificationService> _logger;

    public ComplaintClassificationService(
        IAiClient client,
        IMemoryCache cache,
        ILogger<ComplaintClassificationService> logger)
    {
        _client = client;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<Classification>> ClassifyAsync(
        string complaint,
        CancellationToken ct)
    {
        var sanitized = EthiopianPhonePattern.Replace(
            complaint, "[PHONE REDACTED]");

        var normalized = Regex.Replace(
            sanitized.Trim(), @"\s+", " ").ToLowerInvariant();

        var hash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));

        var cacheKey = $"complaint-classification:{hash}";

        var correlationId =
            System.Diagnostics.Activity.Current?.TraceId.ToString()
            ?? "unavailable";

        // Lengths only. Never log complaint content.
        _logger.LogInformation(
            "Complaint prepared for classification. OriginalLength: {OriginalLength}; " +
            "SanitizedLength: {SanitizedLength}; CorrelationId: {CorrelationId}",
            complaint.Length,
            sanitized.Length,
            correlationId);

        if (_cache.TryGetValue(
            cacheKey, out Classification? cached) &&
            cached is not null)
        {
            return Result<Classification>.Ok(cached);
        }

        var result = await _client.ClassifyComplaintAsync(
            sanitized, ct);

        // Only successful classifications are cached.
        if (result.IsSuccess && result.Value is not null)
        {
            _cache.Set(
                cacheKey,
                result.Value,
                TimeSpan.FromHours(24));
        }

        return result;
    }
}
