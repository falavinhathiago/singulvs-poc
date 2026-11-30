using Microsoft.Extensions.DependencyInjection;
using Singulvs.Application.Common;
using Singulvs.Application.Conversations.Dtos;
using Singulvs.Application.Conversations.UseCases;
using Singulvs.Application.Abstractions;

namespace Singulvs.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUseCase<Unit, ConversationDto>, StartConversation>();
        services.AddScoped<IUseCase<Unit, IReadOnlyList<ConversationSummaryDto>>, ListConversations>();
        services.AddScoped<IUseCase<Guid, ConversationDto>, GetConversation>();
        services.AddScoped<IUseCase<SendMessageInput, SendMessageResultDto>, SendMessage>();
        services.AddScoped<IUseCase<ExportTableInput, ExportedFile>, ExportTableToExcel>();
        services.AddScoped<IUseCase<Guid, Unit>, ArchiveConversation>();
        return services;
    }
}
