using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Singulvs.Infrastructure.Common;

public static class TextNormalizer
{
    /// <summary>Converte para minúsculas e remove acentos para facilitar a identificação de intenções.</summary>
    public static string Normalize(string text)
    {
        var decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var c in decomposed.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark))
            builder.Append(c);

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Verifica se o texto contém algum termo iniciando uma palavra (ex.: "venda" casa com "vendas").</summary>
    public static bool ContainsAny(string normalizedText, params string[] keywords) =>
        keywords.Any(k => Regex.IsMatch(normalizedText, $@"\b{Regex.Escape(k)}"));

    /// <summary>Verifica se o texto contém algum termo como palavra inteira (ex.: "oi" não casa com "oito").</summary>
    public static bool ContainsWord(string normalizedText, params string[] words) =>
        words.Any(w => Regex.IsMatch(normalizedText, $@"\b{Regex.Escape(w)}\b"));
}
