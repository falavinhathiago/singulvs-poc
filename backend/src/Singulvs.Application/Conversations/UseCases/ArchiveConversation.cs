using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.UseCases;

public sealed class ArchiveConversation(IConversationRepository repository, ICurrentUser currentUser, IClock clock)
    : IUseCase<Guid, Unit>
{
    public async Task<Result<Unit>> ExecuteAsync(Guid conversationId, CancellationToken cancellationToken = default)
    {
        var loaded = await repository.LoadOwnedAsync(conversationId, currentUser, cancellationToken);
        if (!loaded.IsSuccess)
            return loaded.Error!;

        loaded.Value.Archive(clock.Now);
        await repository.SaveAsync(loaded.Value, cancellationToken);
        return Unit.Value;
    }
}
