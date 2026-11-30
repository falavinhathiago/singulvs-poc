using System.Globalization;

namespace Singulvs.Infrastructure.Common;

public static class PtBrNumber
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("pt-BR");

    public static bool TryParse(string? value, out decimal number) =>
        decimal.TryParse(value, NumberStyles.Number, Culture, out number);

    public static string Format(decimal value, int decimals = 2) =>
        value.ToString(decimals == 0 ? "N0" : $"N{decimals}", Culture);
}
