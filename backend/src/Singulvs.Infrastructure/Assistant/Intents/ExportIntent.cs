using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.Intents;

public sealed class ExportIntent : IIntentHandler
{
    public int Order => 60;

    public bool CanHandle(IntentContext context) =>
        TextNormalizer.ContainsAny(context.NormalizedQuestion, "exportar", "excel", "planilha", "baixar");

    public AssistantReply Handle(IntentContext context)
    {
        var table = context.LastTable;
        if (table is null)
            return AssistantReply.TextOnly("Não há tabela para exportar ainda. Faça uma consulta primeiro.", SuggestionCatalog.Defaults);

        return AssistantReply.WithTable(
            $"A tabela \"{table.Title}\" está pronta. Use o botão \"Excel\" abaixo para baixar a planilha.",
            table,
            SuggestionCatalog.Help);
    }
}
