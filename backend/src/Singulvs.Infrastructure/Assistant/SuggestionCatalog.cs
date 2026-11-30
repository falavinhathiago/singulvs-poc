namespace Singulvs.Infrastructure.Assistant;

internal static class SuggestionCatalog
{
    public const string Sales = "Qual o faturamento por mês?";
    public const string CriticalStock = "Mostrar estoque crítico";
    public const string ProductionOrders = "Ordens de produção em andamento";
    public const string SortTable = "Ordenar do maior para o menor";
    public const string ExportExcel = "Exportar para Excel";
    public const string Help = "Ajuda";

    public static readonly string[] Defaults = [Sales, CriticalStock, ProductionOrders];
}
