using Singulvs.Domain.Common;

namespace Singulvs.Domain.Conversations;

public sealed record ConversationStarted(ConversationId ConversationId, string UserId, Platform Platform, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record MessageAdded(ConversationId ConversationId, MessageId MessageId, MessageRole Role, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record ConversationArchived(ConversationId ConversationId, DateTimeOffset OccurredAt) : IDomainEvent;
