using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Assistant.SampleData;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.Intents;

public sealed class ProductionOrdersIntent : IIntentHandler
{
    public int Order => 120;

    public bool CanHandle(IntentContext context) =>
        TextNormalizer.ContainsAny(context.NormalizedQuestion, "ordem", "ordens", "producao") ||
        TextNormalizer.ContainsWord(context.NormalizedQuestion, "op", "ops");

    public AssistantReply Handle(IntentContext context) => AssistantReply.WithTable(
        "Estas são as ordens de produção em andamento. A OP-88251 está próxima da conclusão.",
        SampleDataCatalog.ProductionOrders(),
        SuggestionCatalog.CriticalStock, SuggestionCatalog.ExportExcel, SuggestionCatalog.Sales);
}
