using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.Common.Services;

/// <summary>
/// Criei este serviço para disponibilizar
/// a identificação do utilizador autenticado
/// aos casos de utilização da Application.
///
/// Implementei ICurrentUserService para que
/// os CommandHandlers e QueryHandlers possam
/// obter o ID do utilizador atual sem dependerem
/// diretamente do ITokenService.
///
/// Utilizo ITokenService para delegar
/// a obtenção da identidade autenticada,
/// mantendo a lógica de acesso ao HttpContext
/// na implementação da Infrastructure.
///
/// Desta forma, separo a responsabilidade
/// de consultar a identidade atual
/// das restantes operações de autenticação.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly ITokenService _tokenService;

    public CurrentUserService(ITokenService tokenService)
    {
        _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
    }

    public Task<Result<int>> GetCurrentUserIdAsync()
    {
        // Delega para o ITokenService, que já sabe ler o utilizador autenticado
        // a partir do HttpContext (via TokenService.GetUserIdFromContextAsync).
        // Esta classe existe só para que os handlers de UseCases não precisem
        // de depender de ITokenService diretamente (que tem também GenerateToken,
        // InvalidateTokenAsync — responsabilidades que não interessam a quem só
        // quer saber "quem está autenticado agora").
        return _tokenService.GetUserIdFromContextAsync();
    }
}
