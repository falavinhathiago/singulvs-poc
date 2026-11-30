using Singulvs.Domain.Common;
using Singulvs.Domain.Conversations;

namespace Singulvs.Domain.Tests;

public class ConversationTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 30, 10, 0, 0, TimeSpan.FromHours(-3));

    [Fact]
    public void Start_ShouldCreateActiveConversation_AndRaiseEvent()
    {
        var conversation = Conversation.Start("ana", Platform.MinhasOperacoes, Now);

        Assert.Equal(ConversationStatus.Active, conversation.Status);
        Assert.Equal("Nova conversa", conversation.Title);
        Assert.Single(conversation.DomainEvents.OfType<ConversationStarted>());
    }

    [Fact]
    public void Start_WithoutUser_ShouldThrow()
    {
        Assert.Throws<DomainException>(() => Conversation.Start(" ", Platform.ModaIndustrial, Now));
    }

    [Fact]
    public void AddUserMessage_First_ShouldDefineTitle()
    {
        var conversation = Conversation.Start("ana", Platform.ColetorModa, Now);

        conversation.AddUserMessage(MessageText.Create("Qual o faturamento por mês?"), InputMode.Voice, Now);

        Assert.Equal("Qual o faturamento por mês?", conversation.Title);
        Assert.Equal(InputMode.Voice, conversation.Messages[0].InputMode);
    }

    [Fact]
    public void AddAssistantReply_WithoutUserMessage_ShouldThrow()
    {
        var conversation = Conversation.Start("ana", Platform.MinhasOperacoes, Now);

        Assert.Throws<DomainException>(() => conversation.AddAssistantReply(AssistantReply.TextOnly("Olá"), Now));
    }

    [Fact]
    public void ArchivedConversation_ShouldNotAcceptMessages()
    {
        var conversation = Conversation.Start("ana", Platform.MinhasOperacoes, Now);
        conversation.Archive(Now);

        Assert.Throws<DomainException>(() => conversation.AddUserMessage(MessageText.Create("oi"), InputMode.Text, Now));
    }

    [Fact]
    public void ContextWindow_ShouldReturnOnlyLastMessages()
    {
        var conversation = Conversation.Start("ana", Platform.MinhasOperacoes, Now);
        for (var i = 0; i < 6; i++)
        {
            conversation.AddUserMessage(MessageText.Create($"pergunta {i}"), InputMode.Text, Now);
            conversation.AddAssistantReply(AssistantReply.TextOnly($"resposta {i}"), Now);
        }

        var window = conversation.ContextWindow(4);

        Assert.Equal(4, window.Count);
        Assert.Equal("resposta 5", window[^1].Text.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void MessageText_Empty_ShouldThrow(string text)
    {
        Assert.Throws<DomainException>(() => MessageText.Create(text));
    }

    [Fact]
    public void MessageText_TooLong_ShouldThrow()
    {
        Assert.Throws<DomainException>(() => MessageText.Create(new string('a', MessageText.MaxLength + 1)));
    }

    [Fact]
    public void TabularData_RowsWithDifferentColumnCount_ShouldThrow()
    {
        Assert.Throws<DomainException>(() =>
            TabularData.Create("Teste", ["A", "B"], [new[] { "1" }]));
    }
}
