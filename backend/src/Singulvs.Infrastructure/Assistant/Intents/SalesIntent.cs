using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Assistant.SampleData;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.Intents;

public sealed class SalesIntent : IIntentHandler
{
    public int Order => 100;

    public bool CanHandle(IntentContext context) =>
        TextNormalizer.ContainsAny(context.NormalizedQuestion, "venda", "faturamento", "pedidos");

    public AssistantReply Handle(IntentContext context) => AssistantReply.WithTable(
        "Aqui está o faturamento dos últimos 6 meses. Outubro foi o melhor mês do período.",
        SampleDataCatalog.SalesByMonth(),
        SuggestionCatalog.SortTable, SuggestionCatalog.ExportExcel, SuggestionCatalog.CriticalStock);
}
