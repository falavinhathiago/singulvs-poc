namespace Singulvs.Domain.Common;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
