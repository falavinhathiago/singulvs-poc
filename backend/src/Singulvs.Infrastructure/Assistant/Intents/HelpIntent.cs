using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.Intents;

public sealed class HelpIntent : IIntentHandler
{
    public int Order => 20;

    public bool CanHandle(IntentContext context) =>
        TextNormalizer.ContainsAny(context.NormalizedQuestion, "ajuda", "o que voce faz", "como funciona", "comandos");

    public AssistantReply Handle(IntentContext context) => AssistantReply.TextOnly(
        $"Você está usando o Singulvs em {PlatformNames.Of(context.Request.Platform)}. " +
        "Exemplos: \"faturamento por mês\", \"estoque crítico\", \"ordens de produção\". " +
        "Depois de uma tabela, peça \"ordenar do maior para o menor\" ou exporte para Excel. " +
        "Também é possível falar usando o microfone.",
        SuggestionCatalog.Defaults);
}
