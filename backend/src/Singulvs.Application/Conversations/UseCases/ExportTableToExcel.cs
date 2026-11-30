using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Conversations.UseCases;

public sealed record ExportTableInput(Guid ConversationId, Guid MessageId);

public sealed class ExportTableToExcel(
    IConversationRepository repository,
    ISpreadsheetExporter exporter,
    ICurrentUser currentUser) : IUseCase<ExportTableInput, ExportedFile>
{
    public async Task<Result<ExportedFile>> ExecuteAsync(ExportTableInput input, CancellationToken cancellationToken = default)
    {
        var loaded = await repository.LoadOwnedAsync(input.ConversationId, currentUser, cancellationToken);
        if (!loaded.IsSuccess)
            return loaded.Error!;

        var message = loaded.Value.FindMessage(new MessageId(input.MessageId));
        if (message?.Table is null)
            return Error.NotFound("A mensagem não possui tabela para exportação.");

        return exporter.Export(message.Table);
    }
}
