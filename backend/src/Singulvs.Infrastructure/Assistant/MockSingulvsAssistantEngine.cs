using Singulvs.Application.Abstractions;
using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Common;

namespace Singulvs.Infrastructure.Assistant;

/// <summary>
/// Adaptador simulado do Singulvs: identifica a intenção e delega para a estratégia adequada.
/// Substituível por um adaptador HTTP para o serviço real sem alterar a aplicação.
/// </summary>
public sealed class MockSingulvsAssistantEngine(IEnumerable<IIntentHandler> handlers) : IAssistantEngine
{
    private static readonly TimeSpan SimulatedLatency = TimeSpan.FromMilliseconds(400);
    private readonly IReadOnlyList<IIntentHandler> _handlers = handlers.OrderBy(h => h.Order).ToList();

    public async Task<AssistantReply> ReplyAsync(AssistantRequest request, CancellationToken cancellationToken = default)
    {
        await Task.Delay(SimulatedLatency, cancellationToken);

        var context = new IntentContext(request, TextNormalizer.Normalize(request.Question));
        var handler = _handlers.First(h => h.CanHandle(context));
        return handler.Handle(context);
    }
}
