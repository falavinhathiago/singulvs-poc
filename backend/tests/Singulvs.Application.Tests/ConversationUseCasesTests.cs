using NSubstitute;
using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Application.Conversations.UseCases;
using Singulvs.Domain.Conversations;
using Singulvs.Infrastructure.Assistant;
using Singulvs.Infrastructure.Assistant.Intents;
using Singulvs.Infrastructure.Export;
using Singulvs.Infrastructure.Persistence;

namespace Singulvs.Application.Tests;

public class ConversationUseCasesTests
{
    private readonly InMemoryConversationRepository _repository = new();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly ICurrentUser _user = Substitute.For<ICurrentUser>();
    private readonly IAssistantEngine _engine = new MockSingulvsAssistantEngine(
    [
        new GreetingIntent(), new HelpIntent(), new SortPreviousTableIntent(), new ExportIntent(),
        new SalesIntent(), new StockIntent(), new ProductionOrdersIntent(), new FallbackIntent()
    ]);

    public ConversationUseCasesTests()
    {
        _clock.Now.Returns(new DateTimeOffset(2026, 11, 30, 10, 0, 0, TimeSpan.Zero));
        _user.UserId.Returns("ana");
        _user.Platform.Returns(Platform.MinhasOperacoes);
    }

    private async Task<Guid> StartAsync() =>
        (await new StartConversation(_repository, _user, _clock).ExecuteAsync(Unit.Value)).Value.Id;

    private SendMessage SendMessage() => new(_repository, _engine, _user, _clock);

    [Fact]
    public async Task SendMessage_AskingSales_ShouldReturnTableAndSuggestions()
    {
        var id = await StartAsync();

        var result = await SendMessage().ExecuteAsync(new SendMessageInput(id, "Qual o faturamento por mês?"));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value.AssistantMessage.Table);
        Assert.NotEmpty(result.Value.AssistantMessage.Suggestions);
    }

    [Fact]
    public async Task SendMessage_SortRequest_ShouldUsePreviousTableFromContext()
    {
        var id = await StartAsync();
        await SendMessage().ExecuteAsync(new SendMessageInput(id, "faturamento"));

        var result = await SendMessage().ExecuteAsync(new SendMessageInput(id, "ordenar do maior para o menor"));

        var table = result.Value.AssistantMessage.Table!;
        Assert.Equal("Outubro", table.Rows[0][0]);
    }

    [Fact]
    public async Task SendMessage_UnknownConversation_ShouldReturnNotFound()
    {
        var result = await SendMessage().ExecuteAsync(new SendMessageInput(Guid.NewGuid(), "oi"));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task GetConversation_FromAnotherUser_ShouldReturnForbidden()
    {
        var id = await StartAsync();
        var otherUser = Substitute.For<ICurrentUser>();
        otherUser.UserId.Returns("bruno");

        var result = await new GetConversation(_repository, otherUser).ExecuteAsync(id);

        Assert.Equal(ErrorType.Forbidden, result.Error!.Type);
    }

    [Fact]
    public async Task ExportTableToExcel_ShouldGenerateXlsxFile()
    {
        var id = await StartAsync();
        var sent = await SendMessage().ExecuteAsync(new SendMessageInput(id, "estoque crítico"));
        var exporter = new ClosedXmlSpreadsheetExporter(_clock);

        var result = await new ExportTableToExcel(_repository, exporter, _user)
            .ExecuteAsync(new ExportTableInput(id, sent.Value.AssistantMessage.Id));

        Assert.True(result.IsSuccess);
        Assert.EndsWith(".xlsx", result.Value.FileName);
        Assert.Equal((byte)'P', result.Value.Content[0]);
        Assert.Equal((byte)'K', result.Value.Content[1]);
    }

    [Fact]
    public async Task ExportTableToExcel_MessageWithoutTable_ShouldReturnNotFound()
    {
        var id = await StartAsync();
        var sent = await SendMessage().ExecuteAsync(new SendMessageInput(id, "olá"));

        var result = await new ExportTableToExcel(_repository, new ClosedXmlSpreadsheetExporter(_clock), _user)
            .ExecuteAsync(new ExportTableInput(id, sent.Value.AssistantMessage.Id));

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }
}
