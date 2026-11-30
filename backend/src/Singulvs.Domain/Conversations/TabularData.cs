using Singulvs.Domain.Common;

namespace Singulvs.Domain.Conversations;

/// <summary>Resposta estruturada em formato de tabela, base para visualização e exportação (Excel/CSV).</summary>
public sealed record TabularData
{
    public string Title { get; }
    public IReadOnlyList<string> Columns { get; }
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; }

    private TabularData(string title, IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        Title = title;
        Columns = columns;
        Rows = rows;
    }

    public static TabularData Create(string title, IEnumerable<string> columns, IEnumerable<IEnumerable<string>> rows)
    {
        var columnList = columns.ToList().AsReadOnly();
        var rowList = rows.Select(r => (IReadOnlyList<string>)r.ToList().AsReadOnly()).ToList().AsReadOnly();

        Guard.That(columnList.Count > 0, "A tabela deve possuir ao menos uma coluna.");
        Guard.That(rowList.All(r => r.Count == columnList.Count), "Todas as linhas devem ter a mesma quantidade de colunas do cabeçalho.");

        return new TabularData(Guard.NotEmpty(title, "A tabela deve possuir um título."), columnList, rowList);
    }
}
