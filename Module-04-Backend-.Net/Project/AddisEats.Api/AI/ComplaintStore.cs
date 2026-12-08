using System.Collections.Concurrent;

namespace AddisEats.Api.AI;

public enum ComplaintProcessingStatus
{
    Pending,
    Classified,
    Fallback
}

public sealed record CustomerComplaint(
    int Id,
    int OrderId,
    int CustomerId,
    string Text,
    DateTime CreatedAtUtc,
    ComplaintCategory Category,
    double Confidence,
    ComplaintProcessingStatus ProcessingStatus,
    string SupportQueue
);

public static class ComplaintStore
{
    private static readonly ConcurrentDictionary<int, CustomerComplaint> Complaints = new();
    private static int _nextId;

    public static CustomerComplaint Add(int orderId, int customerId, string text)
    {
        var id = Interlocked.Increment(ref _nextId);

        var complaint = new CustomerComplaint(
            id,
            orderId,
            customerId,
            text,
            DateTime.UtcNow,
            ComplaintCategory.Other,
            0.0,
            ComplaintProcessingStatus.Pending,
            "Unclassified"
        );

        Complaints[id] = complaint;
        return complaint;
    }

    public static CustomerComplaint? GetById(int id)
    {
        return Complaints.TryGetValue(id, out var complaint)
            ? complaint
            : null;
    }

    public static bool Update(CustomerComplaint complaint)
    {
        if (!Complaints.TryGetValue(complaint.Id, out var existing))
            return false;

        return Complaints.TryUpdate(complaint.Id, complaint, existing);
    }

    public static IReadOnlyCollection<CustomerComplaint> GetAll()
    {
        return Complaints.Values.ToArray();
    }
}
