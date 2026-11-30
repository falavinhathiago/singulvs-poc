namespace Singulvs.Domain.Conversations;

/// <summary>Resposta gerada pelo motor do assistente, antes de ser incorporada à conversa.</summary>
public sealed record AssistantReply(MessageText Text, TabularData? Table, IReadOnlyList<string> Suggestions)
{
    public static AssistantReply TextOnly(string text, params string[] suggestions) =>
        new(MessageText.Create(text), null, suggestions);

    public static AssistantReply WithTable(string text, TabularData table, params string[] suggestions) =>
        new(MessageText.Create(text), table, suggestions);
}
