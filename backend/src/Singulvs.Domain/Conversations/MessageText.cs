using Singulvs.Domain.Common;

namespace Singulvs.Domain.Conversations;

public sealed record MessageText
{
    public const int MaxLength = 2000;

    public string Value { get; }

    private MessageText(string value) => Value = value;

    public static MessageText Create(string? value)
    {
        var text = Guard.NotEmpty(value, "A mensagem não pode ser vazia.");
        Guard.That(text.Length <= MaxLength, $"A mensagem deve ter no máximo {MaxLength} caracteres.");
        return new MessageText(text);
    }

    public override string ToString() => Value;
}
