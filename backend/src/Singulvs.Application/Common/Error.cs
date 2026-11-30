namespace Singulvs.Application.Common;

public enum ErrorType
{
    Validation,
    NotFound,
    Forbidden
}

public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static Error NotFound(string message) => new("not_found", message, ErrorType.NotFound);
    public static Error Forbidden(string message) => new("forbidden", message, ErrorType.Forbidden);
    public static Error Validation(string message) => new("validation", message, ErrorType.Validation);
}
