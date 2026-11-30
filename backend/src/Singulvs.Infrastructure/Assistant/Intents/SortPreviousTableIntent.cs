using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.Intents;

/// <summary>Demonstra manutenção de contexto: atua sobre a última tabela apresentada na conversa.</summary>
public sealed class SortPreviousTableIntent : IIntentHandler
{
    public int Order => 50;

    public bool CanHandle(IntentContext context) =>
        TextNormalizer.ContainsAny(context.NormalizedQuestion, "ordenar", "ordene", "classificar", "maior para o menor", "ranking");

    public AssistantReply Handle(IntentContext context)
    {
        var table = context.LastTable;
        if (table is null)
            return AssistantReply.TextOnly("Ainda não há uma tabela nesta conversa para ordenar. Que tal consultar o faturamento?", SuggestionCatalog.Sales);

        var columnIndex = LastNumericColumn(table);
        if (columnIndex < 0)
            return AssistantReply.TextOnly("A última tabela não possui colunas numéricas para ordenar.");

        var sortedRows = table.Rows.OrderByDescending(row => ParseOrZero(row[columnIndex]));
        var sorted = TabularData.Create($"{table.Title} (ordenado por {table.Columns[columnIndex]})", table.Columns, sortedRows);

        return AssistantReply.WithTable(
            $"Pronto! Ordenei \"{table.Title}\" pela coluna \"{table.Columns[columnIndex]}\", do maior para o menor.",
            sorted,
            SuggestionCatalog.ExportExcel, SuggestionCatalog.Help);
    }

    private static int LastNumericColumn(TabularData table)
    {
        for (var i = table.Columns.Count - 1; i >= 0; i--)
        {
            if (table.Rows.Count > 0 && table.Rows.All(r => PtBrNumber.TryParse(r[i], out _)))
                return i;
        }

        return -1;
    }

    private static decimal ParseOrZero(string value) => PtBrNumber.TryParse(value, out var number) ? number : 0;
}
