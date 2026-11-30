using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.Dtos;

internal static class ConversationMapper
{
    public static ConversationDto ToDto(this Conversation conversation) =>
        new(conversation.Id.Value,
            conversation.Title,
            conversation.Platform,
            conversation.Status,
            conversation.CreatedAt,
            conversation.UpdatedAt,
            conversation.Messages.Select(ToDto).ToList());

    public static ConversationSummaryDto ToSummaryDto(this Conversation conversation) =>
        new(conversation.Id.Value, conversation.Title, conversation.UpdatedAt, conversation.Messages.Count);

    public static MessageDto ToDto(this Message message) =>
        new(message.Id.Value,
            message.Role,
            message.Text.Value,
            message.InputMode,
            message.Table?.ToDto(),
            message.Suggestions,
            message.CreatedAt);

    private static TableDto ToDto(this TabularData table) => new(table.Title, table.Columns, table.Rows);
}
