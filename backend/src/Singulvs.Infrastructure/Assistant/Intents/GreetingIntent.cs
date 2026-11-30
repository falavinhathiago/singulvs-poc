using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.Intents;

public sealed class GreetingIntent : IIntentHandler
{
    public int Order => 10;

    public bool CanHandle(IntentContext context) =>
        TextNormalizer.ContainsWord(context.NormalizedQuestion, "ola", "oi", "bom dia", "boa tarde", "boa noite");

    public AssistantReply Handle(IntentContext context) => AssistantReply.TextOnly(
        "Olá! Sou o Singulvs, seu assistente. Posso consultar vendas, estoque e produção e gerar tabelas e planilhas Excel. Como posso ajudar?",
        SuggestionCatalog.Defaults);
}
