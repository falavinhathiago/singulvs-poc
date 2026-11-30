using Singulvs.Application.Abstractions;
using Singulvs.Domain.Conversations;

namespace Singulvs.Api.Infrastructure;

/// <summary>
/// Na POC o usuário e a plataforma são informados por cabeçalhos HTTP.
/// Em produção devem vir do token (SSO/OIDC) emitido para a plataforma hospedeira.
/// </summary>
public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public const string UserHeader = "X-User-Id";
    public const string PlatformHeader = "X-Platform";
    private const string DefaultUser = "usuario.demo";

    public string UserId => Header(UserHeader) ?? DefaultUser;

    public Platform Platform =>
        Enum.TryParse<Platform>(Header(PlatformHeader), ignoreCase: true, out var platform) && Enum.IsDefined(platform)
            ? platform
            : Platform.MinhasOperacoes;

    private string? Header(string name)
    {
        var value = accessor.HttpContext?.Request.Headers[name].ToString();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
