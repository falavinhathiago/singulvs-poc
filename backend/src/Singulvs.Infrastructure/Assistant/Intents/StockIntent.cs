using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Assistant.SampleData;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.Intents;

public sealed class StockIntent : IIntentHandler
{
    public int Order => 110;

    public bool CanHandle(IntentContext context) =>
        TextNormalizer.ContainsAny(context.NormalizedQuestion, "estoque", "ruptura", "reposicao");

    public AssistantReply Handle(IntentContext context) => AssistantReply.WithTable(
        "Encontrei 5 itens com estoque abaixo do mínimo. Recomendo priorizar a reposição do Vestido Midi Floral.",
        SampleDataCatalog.CriticalStock(),
        SuggestionCatalog.ProductionOrders, SuggestionCatalog.ExportExcel, SuggestionCatalog.SortTable);
}
