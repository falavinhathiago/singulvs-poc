namespace Singulvs.Domain.Common;

internal static class Guard
{
    public static string NotEmpty(string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException(message);

        return value.Trim();
    }

    public static void That(bool condition, string message)
    {
        if (!condition)
            throw new DomainException(message);
    }
}
