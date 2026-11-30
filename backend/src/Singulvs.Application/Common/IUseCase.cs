namespace Singulvs.Application.Common;

/// <summary>Contrato único para casos de uso (SRP: cada caso de uso tem uma única razão para mudar).</summary>
public interface IUseCase<in TInput, TOutput>
{
    Task<Result<TOutput>> ExecuteAsync(TInput input, CancellationToken cancellationToken = default);
}
