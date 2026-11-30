using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations;

internal static class ConversationAccess
{
    /// <summary>Carrega a conversa garantindo que pertence ao usuário corrente.</summary>
    public static async Task<Result<Conversation>> LoadOwnedAsync(
        this IConversationRepository repository, Guid conversationId, ICurrentUser currentUser, CancellationToken cancellationToken)
    {
        var conversation = await repository.GetByIdAsync(new ConversationId(conversationId), cancellationToken);

        if (conversation is null)
            return Error.NotFound("Conversa não encontrada.");

        if (!conversation.BelongsTo(currentUser.UserId))
            return Error.Forbidden("A conversa não pertence ao usuário autenticado.");

        return conversation;
    }
}
