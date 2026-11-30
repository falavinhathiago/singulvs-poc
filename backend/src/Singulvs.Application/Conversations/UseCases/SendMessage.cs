using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Application.Conversations.Dtos;
using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.UseCases;

public sealed record SendMessageInput(Guid ConversationId, string Text, InputMode InputMode = InputMode.Text);

public sealed class SendMessage(
    IConversationRepository repository,
    IAssistantEngine assistantEngine,
    ICurrentUser currentUser,
    IClock clock) : IUseCase<SendMessageInput, SendMessageResultDto>
{
    public async Task<Result<SendMessageResultDto>> ExecuteAsync(SendMessageInput input, CancellationToken cancellationToken = default)
    {
        var loaded = await repository.LoadOwnedAsync(input.ConversationId, currentUser, cancellationToken);
        return await loaded.BindAsync(conversation => ReplyAsync(conversation, input, cancellationToken));
    }

    private async Task<Result<SendMessageResultDto>> ReplyAsync(
        Conversation conversation, SendMessageInput input, CancellationToken cancellationToken)
    {
        var question = MessageText.Create(input.Text);

        // Pergunta e resposta entram juntas no agregado, depois da chamada ao motor,
        // para que envios simultâneos não intercalem mensagens nem deixem perguntas órfãs.
        var request = new AssistantRequest(question.Value, conversation.Platform, conversation.ContextWindow());
        var reply = await assistantEngine.ReplyAsync(request, cancellationToken);

        var userMessage = conversation.AddUserMessage(question, input.InputMode, clock.Now);
        var assistantMessage = conversation.AddAssistantReply(reply, clock.Now);

        await repository.SaveAsync(conversation, cancellationToken);

        return new SendMessageResultDto(userMessage.ToDto(), assistantMessage.ToDto());
    }
}
