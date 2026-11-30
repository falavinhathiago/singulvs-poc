using Singulvs.Domain.Common;

namespace Singulvs.Domain.Conversations;

/// <summary>
/// Aggregate root da conversa. Mantém o histórico e o contexto do diálogo de forma
/// independente da tela/operação que o usuário está executando no sistema hospedeiro.
/// </summary>
public sealed class Conversation : AggregateRoot<ConversationId>
{
    public const int DefaultContextWindow = 10;
    private const int TitleMaxLength = 60;

    private readonly List<Message> _messages = [];

    public string UserId { get; }
    public Platform Platform { get; }
    public string Title { get; private set; }
    public ConversationStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyList<Message> Messages => _messages.AsReadOnly();

    private Conversation(ConversationId id, string userId, Platform platform, DateTimeOffset now) : base(id)
    {
        UserId = userId;
        Platform = platform;
        Title = "Nova conversa";
        Status = ConversationStatus.Active;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public static Conversation Start(string userId, Platform platform, DateTimeOffset now)
    {
        Guard.That(Enum.IsDefined(platform), "Plataforma inválida.");
        var conversation = new Conversation(ConversationId.New(), Guard.NotEmpty(userId, "Usuário obrigatório."), platform, now);
        conversation.Raise(new ConversationStarted(conversation.Id, conversation.UserId, platform, now));
        return conversation;
    }

    public Message AddUserMessage(MessageText text, InputMode inputMode, DateTimeOffset now)
    {
        EnsureIsActive();

        if (!_messages.Any(m => m.Role == MessageRole.User))
            Title = BuildTitle(text.Value);

        return Append(Message.FromUser(text, inputMode, now), now);
    }

    public Message AddAssistantReply(AssistantReply reply, DateTimeOffset now)
    {
        EnsureIsActive();
        Guard.That(_messages.LastOrDefault()?.Role == MessageRole.User, "O assistente só pode responder a uma mensagem do usuário.");
        return Append(Message.FromAssistant(reply, now), now);
    }

    public void Archive(DateTimeOffset now)
    {
        if (Status == ConversationStatus.Archived)
            return;

        Status = ConversationStatus.Archived;
        UpdatedAt = now;
        Raise(new ConversationArchived(Id, now));
    }

    /// <summary>Últimas mensagens usadas como contexto para o motor do assistente.</summary>
    public IReadOnlyList<Message> ContextWindow(int size = DefaultContextWindow) =>
        _messages.TakeLast(Math.Max(size, 1)).ToList().AsReadOnly();

    public Message? FindMessage(MessageId messageId) => _messages.FirstOrDefault(m => m.Id == messageId);

    public bool BelongsTo(string userId) => string.Equals(UserId, userId, StringComparison.OrdinalIgnoreCase);

    private Message Append(Message message, DateTimeOffset now)
    {
        _messages.Add(message);
        UpdatedAt = now;
        Raise(new MessageAdded(Id, message.Id, message.Role, now));
        return message;
    }

    private void EnsureIsActive() =>
        Guard.That(Status == ConversationStatus.Active, "Não é possível interagir com uma conversa arquivada.");

    private static string BuildTitle(string text) =>
        text.Length <= TitleMaxLength ? text : string.Concat(text.AsSpan(0, TitleMaxLength - 3), "...");
}
