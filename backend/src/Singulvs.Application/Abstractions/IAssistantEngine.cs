using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Abstractions;

public sealed record AssistantRequest(string Question, Platform Platform, IReadOnlyList<Message> History);

/// <summary>
/// Porta (Ports &amp; Adapters) para o motor do Singulvs. A POC usa um adaptador simulado;
/// em produção, um adaptador HTTP chamaria o serviço real do assistente.
/// </summary>
public interface IAssistantEngine
{
    Task<AssistantReply> ReplyAsync(AssistantRequest request, CancellationToken cancellationToken = default);
}
