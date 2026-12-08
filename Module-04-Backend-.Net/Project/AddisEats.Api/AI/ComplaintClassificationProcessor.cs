namespace AddisEats.Api.AI;

public sealed class ComplaintClassificationProcessor
{
    private readonly IComplaintEventQueue _queue;
    private readonly ComplaintClassificationService _classificationService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ComplaintClassificationProcessor> _logger;

    public ComplaintClassificationProcessor(
        IComplaintEventQueue queue,
        ComplaintClassificationService classificationService,
        IConfiguration configuration,
        ILogger<ComplaintClassificationProcessor> logger)
    {
        _queue = queue;
        _classificationService = classificationService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<int> ProcessPendingAsync(
        CancellationToken ct = default)
    {
        var processed = 0;

        while (_queue.TryDequeue(out var raised) && raised is not null)
        {
            ct.ThrowIfCancellationRequested();

            var complaint = ComplaintStore.GetById(raised.ComplaintId);

            if (complaint is null)
                continue;

            // The feature flag prevents every AI call when disabled.
            if (!_configuration.GetValue<bool>("Ai:Enabled"))
            {
                ComplaintStore.Update(complaint with
                {
                    Category = ComplaintCategory.Other,
                    Confidence = 0.0,
                    ProcessingStatus = ComplaintProcessingStatus.Fallback,
                    SupportQueue = "GeneralSupport"
                });

                processed++;
                continue;
            }

            try
            {
                var result = await _classificationService.ClassifyAsync(
                    complaint.Text, ct);

                if (result.IsSuccess && result.Value is not null)
                {
                    ComplaintStore.Update(complaint with
                    {
                        Category = result.Value.Category,
                        Confidence = result.Value.Confidence,
                        ProcessingStatus = ComplaintProcessingStatus.Classified,
                        SupportQueue = result.Value.Category.ToString()
                    });
                }
                else
                {
                    _logger.LogWarning(
                        "Complaint classification fell back. ComplaintId: {ComplaintId}; ErrorCode: {ErrorCode}",
                        complaint.Id,
                        result.Error?.Code ?? "UNKNOWN");

                    ComplaintStore.Update(complaint with
                    {
                        Category = ComplaintCategory.Other,
                        Confidence = 0.0,
                        ProcessingStatus = ComplaintProcessingStatus.Fallback,
                        SupportQueue = "GeneralSupport"
                    });
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                _queue.Publish(raised);
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Complaint classification failed. ComplaintId: {ComplaintId}",
                    complaint.Id);

                ComplaintStore.Update(complaint with
                {
                    Category = ComplaintCategory.Other,
                    Confidence = 0.0,
                    ProcessingStatus = ComplaintProcessingStatus.Fallback,
                    SupportQueue = "GeneralSupport"
                });
            }

            processed++;
        }

        return processed;
    }
}
