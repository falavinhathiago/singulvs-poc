namespace Singulvs.Domain.Conversations;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(ConversationId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Conversation>> ListByUserAsync(string userId, Platform platform, CancellationToken cancellationToken = default);
    Task SaveAsync(Conversation conversation, CancellationToken cancellationToken = default);
}
