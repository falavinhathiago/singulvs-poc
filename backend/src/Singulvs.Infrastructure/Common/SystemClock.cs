using Singulvs.Application.Abstractions;

namespace Singulvs.Infrastructure.Common;

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;
}
