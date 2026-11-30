using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Singulvs.Application.Abstractions;
using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Export;

/// <summary>Gera planilhas .xlsx no servidor (sem dependência do Excel instalado) usando ClosedXML.</summary>
public sealed partial class ClosedXmlSpreadsheetExporter(IClock clock) : ISpreadsheetExporter
{
    private const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const int SheetNameMaxLength = 31;

    public ExportedFile Export(TabularData table)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(SheetName(table.Title));

        WriteHeader(sheet, table.Columns);
        WriteRows(sheet, table.Rows);

        var range = sheet.Range(1, 1, table.Rows.Count + 1, table.Columns.Count);
        range.CreateTable().Theme = XLTableTheme.TableStyleMedium2;
        sheet.SheetView.FreezeRows(1);
        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return new ExportedFile(FileName(table.Title), XlsxContentType, stream.ToArray());
    }

    private static void WriteHeader(IXLWorksheet sheet, IReadOnlyList<string> columns)
    {
        for (var c = 0; c < columns.Count; c++)
            sheet.Cell(1, c + 1).Value = columns[c];
    }

    private static void WriteRows(IXLWorksheet sheet, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        for (var r = 0; r < rows.Count; r++)
        for (var c = 0; c < rows[r].Count; c++)
        {
            var cell = sheet.Cell(r + 2, c + 1);
            var raw = rows[r][c];

            if (PtBrNumber.TryParse(raw, out var number))
            {
                cell.Value = number;
                cell.Style.NumberFormat.Format = raw.Contains(',') ? "#,##0.00" : "#,##0";
            }
            else
            {
                cell.Value = raw;
            }
        }
    }

    private static string SheetName(string title)
    {
        var name = InvalidSheetChars().Replace(title, " ").Trim();
        return name.Length <= SheetNameMaxLength ? name : name[..SheetNameMaxLength];
    }

    private string FileName(string title)
    {
        var slug = NonAlphanumeric().Replace(TextNormalizer.Normalize(title), "-").Trim('-');
        return $"singulvs-{slug}-{clock.Now:yyyyMMdd-HHmm}.xlsx";
    }

    [GeneratedRegex(@"[\[\]\*\?/\\:]")]
    private static partial Regex InvalidSheetChars();

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumeric();
}
