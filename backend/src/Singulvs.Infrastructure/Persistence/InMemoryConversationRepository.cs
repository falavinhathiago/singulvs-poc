using System.Collections.Concurrent;
using Singulvs.Domain.Conversations;

namespace Singulvs.Infrastructure.Persistence;

/// <summary>
/// Repositório em memória para a POC. Em produção pode ser substituído por SQL Server/Redis
/// sem impacto nas camadas de domínio e aplicação (DIP).
/// </summary>
public sealed class InMemoryConversationRepository : IConversationRepository
{
    private readonly ConcurrentDictionary<ConversationId, Conversation> _store = new();

    public Task<Conversation?> GetByIdAsync(ConversationId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_store.GetValueOrDefault(id));

    public Task<IReadOnlyList<Conversation>> ListByUserAsync(string userId, Platform platform, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Conversation> result = _store.Values
            .Where(c => c.BelongsTo(userId) && c.Platform == platform)
            .ToList();

        return Task.FromResult(result);
    }

    public Task SaveAsync(Conversation conversation, CancellationToken cancellationToken = default)
    {
        _store[conversation.Id] = conversation;
        conversation.ClearDomainEvents();
        return Task.CompletedTask;
    }
}
