using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Application.Conversations.Dtos;
using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.UseCases;

public sealed class GetConversation(IConversationRepository repository, ICurrentUser currentUser)
    : IUseCase<Guid, ConversationDto>
{
    public async Task<Result<ConversationDto>> ExecuteAsync(Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await repository.LoadOwnedAsync(conversationId, currentUser, cancellationToken);
        return conversation.Map(c => c.ToDto());
    }
}
