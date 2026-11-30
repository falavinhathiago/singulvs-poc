using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Abstractions;

public sealed record ExportedFile(string FileName, string ContentType, byte[] Content);

public interface ISpreadsheetExporter
{
    ExportedFile Export(TabularData table);
}
