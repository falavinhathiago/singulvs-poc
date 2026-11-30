using Microsoft.Extensions.DependencyInjection;
using Singulvs.Application.Abstractions;
using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Assistant;
using Singulvs.Infrastructure.Assistant.Intents;
using Singulvs.Infrastructure.Common;
using Singulvs.Infrastructure.Export;
using Singulvs.Infrastructure.Persistence;

namespace Singulvs.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IConversationRepository, InMemoryConversationRepository>();
        services.AddSingleton<ISpreadsheetExporter, ClosedXmlSpreadsheetExporter>();

        services.AddSingleton<IIntentHandler, GreetingIntent>();
        services.AddSingleton<IIntentHandler, HelpIntent>();
        services.AddSingleton<IIntentHandler, SortPreviousTableIntent>();
        services.AddSingleton<IIntentHandler, ExportIntent>();
        services.AddSingleton<IIntentHandler, SalesIntent>();
        services.AddSingleton<IIntentHandler, StockIntent>();
        services.AddSingleton<IIntentHandler, ProductionOrdersIntent>();
        services.AddSingleton<IIntentHandler, FallbackIntent>();
        services.AddSingleton<IAssistantEngine, MockSingulvsAssistantEngine>();

        return services;
    }
}
