using Singulvs.Application.Abstractions;
using Singulvs.Domain.Conversations;

namespace Singulvs.Infrastructure.Assistant;

/// <summary>
/// Estratégia de tratamento de uma intenção do usuário. Novas intenções são adicionadas
/// criando novas classes, sem alterar o motor (Open/Closed Principle).
/// </summary>
public interface IIntentHandler
{
    int Order { get; }
    bool CanHandle(IntentContext context);
    AssistantReply Handle(IntentContext context);
}

public sealed record IntentContext(AssistantRequest Request, string NormalizedQuestion)
{
    /// <summary>Última tabela apresentada pelo assistente (memória de contexto da conversa).</summary>
    public TabularData? LastTable => Request.History
        .Where(m => m.Role == MessageRole.Assistant && m.Table is not null)
        .Select(m => m.Table)
        .LastOrDefault();
}
