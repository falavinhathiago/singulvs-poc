namespace Singulvs.Application.Abstractions;

public interface IClock
{
    DateTimeOffset Now { get; }
}
