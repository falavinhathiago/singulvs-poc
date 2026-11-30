using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant.SampleData;

/// <summary>Dados fictícios do segmento de moda usados para simular respostas do Singulvs.</summary>
public static class SampleDataCatalog
{
    public static TabularData SalesByMonth() => TabularData.Create(
        "Faturamento por mês",
        ["Mês", "Pedidos", "Peças", "Faturamento (R$)"],
        new (string Month, int Orders, int Pieces, decimal Revenue)[]
        {
            ("Junho", 412, 9_870, 487_320.50m),
            ("Julho", 455, 10_420, 521_990.10m),
            ("Agosto", 398, 8_950, 455_102.75m),
            ("Setembro", 503, 12_115, 611_480.00m),
            ("Outubro", 547, 13_002, 659_870.40m),
            ("Novembro", 489, 11_340, 575_215.90m)
        }.Select(r => new[] { r.Month, PtBrNumber.Format(r.Orders, 0), PtBrNumber.Format(r.Pieces, 0), PtBrNumber.Format(r.Revenue) }));

    public static TabularData CriticalStock() => TabularData.Create(
        "Itens com estoque abaixo do mínimo",
        ["Referência", "Produto", "Cor", "Tamanho", "Estoque", "Mínimo"],
        new[]
        {
            new[] { "CAM-1020", "Camiseta Básica Algodão", "Branco", "M", "35", "120" },
            new[] { "CAL-2045", "Calça Jeans Skinny", "Azul Escuro", "40", "18", "60" },
            new[] { "VES-3301", "Vestido Midi Floral", "Estampado", "P", "9", "40" },
            new[] { "JAQ-4410", "Jaqueta Corta-Vento", "Preto", "G", "12", "30" },
            new[] { "BER-5120", "Bermuda Sarja", "Cáqui", "42", "22", "50" }
        });

    public static TabularData ProductionOrders() => TabularData.Create(
        "Ordens de produção em andamento",
        ["OP", "Referência", "Etapa", "Quantidade", "Concluído (%)", "Previsão"],
        new[]
        {
            new[] { "OP-88213", "CAM-1020", "Costura", "1.500", "65", "05/12/2026" },
            new[] { "OP-88227", "CAL-2045", "Lavanderia", "800", "40", "09/12/2026" },
            new[] { "OP-88240", "VES-3301", "Corte", "600", "15", "15/12/2026" },
            new[] { "OP-88251", "JAQ-4410", "Acabamento", "450", "90", "02/12/2026" }
        });
}
