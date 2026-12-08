using System.Collections.Concurrent;

namespace AddisEats.Api.AI;

public sealed record ComplaintRaised(int ComplaintId);

public interface IComplaintEventQueue
{
    void Publish(ComplaintRaised complaintRaised);

    bool TryDequeue(out ComplaintRaised? complaintRaised);
}

public sealed class ComplaintEventQueue : IComplaintEventQueue
{
    private readonly ConcurrentQueue<ComplaintRaised> _queue = new();

    public void Publish(ComplaintRaised complaintRaised)
        => _queue.Enqueue(complaintRaised);

    public bool TryDequeue(out ComplaintRaised? complaintRaised)
        => _queue.TryDequeue(out complaintRaised);
}
