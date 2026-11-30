using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Application.Conversations.Dtos;
using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.UseCases;

public sealed class ListConversations(IConversationRepository repository, ICurrentUser currentUser)
    : IUseCase<Unit, IReadOnlyList<ConversationSummaryDto>>
{
    public async Task<Result<IReadOnlyList<ConversationSummaryDto>>> ExecuteAsync(Unit input, CancellationToken cancellationToken = default)
    {
        var conversations = await repository.ListByUserAsync(currentUser.UserId, currentUser.Platform, cancellationToken);

        IReadOnlyList<ConversationSummaryDto> summaries = conversations
            .Where(c => c.Status == ConversationStatus.Active)
            .OrderByDescending(c => c.UpdatedAt)
            .Select(c => c.ToSummaryDto())
            .ToList();

        return Result<IReadOnlyList<ConversationSummaryDto>>.Success(summaries);
    }
}
