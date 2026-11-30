using Singulvs.Domain.Conversations;

namespace Singulvs.Infrastructure.Assistant;

internal static class PlatformNames
{
    public static string Of(Platform platform) => platform switch
    {
        Platform.MinhasOperacoes => "Minhas Operações",
        Platform.ModaIndustrial => "Moda Industrial",
        Platform.ColetorModa => "Coletor.Moda",
        _ => platform.ToString()
    };
}
