using System.Threading;

namespace AddisEats.Api.Background;

public sealed class RequestCounter
{
    private long _count;

    public long Increment()
        => Interlocked.Increment(ref _count);

    public long Current
        => Interlocked.Read(ref _count);
}
