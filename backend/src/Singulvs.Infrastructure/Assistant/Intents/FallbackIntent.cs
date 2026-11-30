using Singulvs.Domain.Conversations;

namespace Singulvs.Infrastructure.Assistant.Intents;

public sealed class FallbackIntent : IIntentHandler
{
    public int Order => int.MaxValue;

    public bool CanHandle(IntentContext context) => true;

    public AssistantReply Handle(IntentContext context) => AssistantReply.TextOnly(
        "Não entendi sua solicitação nesta simulação. Experimente uma das sugestões abaixo.",
        SuggestionCatalog.Defaults);
}
