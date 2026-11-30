using Singulvs.Domain.Common;

namespace Singulvs.Domain.Conversations;

public sealed class Message : Entity<MessageId>
{
    private readonly List<string> _suggestions;

    public MessageRole Role { get; }
    public MessageText Text { get; }
    public InputMode InputMode { get; }
    public TabularData? Table { get; }
    public DateTimeOffset CreatedAt { get; }
    public IReadOnlyList<string> Suggestions => _suggestions.AsReadOnly();

    private Message(MessageId id, MessageRole role, MessageText text, InputMode inputMode,
        TabularData? table, IEnumerable<string> suggestions, DateTimeOffset createdAt) : base(id)
    {
        Role = role;
        Text = text;
        InputMode = inputMode;
        Table = table;
        CreatedAt = createdAt;
        _suggestions = suggestions.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
    }

    internal static Message FromUser(MessageText text, InputMode inputMode, DateTimeOffset now) =>
        new(MessageId.New(), MessageRole.User, text, inputMode, null, [], now);

    internal static Message FromAssistant(AssistantReply reply, DateTimeOffset now) =>
        new(MessageId.New(), MessageRole.Assistant, reply.Text, InputMode.Text, reply.Table, reply.Suggestions, now);

    public bool HasTable => Table is not null;
}
