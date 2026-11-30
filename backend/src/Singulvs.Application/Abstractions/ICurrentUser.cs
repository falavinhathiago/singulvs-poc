using Singulvs.Domain.Conversations;

namespace Singulvs.Application.Abstractions;

/// <summary>Usuário autenticado e plataforma hospedeira (Minhas Operações, Moda Industrial ou Coletor.Moda).</summary>
public interface ICurrentUser
{
    string UserId { get; }
    Platform Platform { get; }
}
