using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.Dtos;

public sealed record TableDto(string Title, IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<string>> Rows);

public sealed record MessageDto(
    Guid Id,
    MessageRole Role,
    string Text,
    InputMode InputMode,
    TableDto? Table,
    IReadOnlyList<string> Suggestions,
    DateTimeOffset CreatedAt);

public sealed record ConversationDto(
    Guid Id,
    string Title,
    Platform Platform,
    ConversationStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<MessageDto> Messages);

public sealed record ConversationSummaryDto(Guid Id, string Title, DateTimeOffset UpdatedAt, int MessageCount);

public sealed record SendMessageResultDto(MessageDto UserMessage, MessageDto AssistantMessage);
