using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Application.Conversations.Dtos;
using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.UseCases;

public sealed class StartConversation(IConversationRepository repository, ICurrentUser currentUser, IClock clock)
    : IUseCase<Unit, ConversationDto>
{
    public async Task<Result<ConversationDto>> ExecuteAsync(Unit input, CancellationToken cancellationToken = default)
    {
        var conversation = Conversation.Start(currentUser.UserId, currentUser.Platform, clock.Now);
        await repository.SaveAsync(conversation, cancellationToken);
        return conversation.ToDto();
    }
}
