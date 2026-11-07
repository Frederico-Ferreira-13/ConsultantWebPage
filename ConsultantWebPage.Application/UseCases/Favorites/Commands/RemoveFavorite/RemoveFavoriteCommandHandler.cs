using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Favorites.Commands.RemoveFavorite;

/// <summary>
/// Criei este handler para remover
/// um imóvel dos favoritos de um utilizador.
///
/// Utilizo a identidade autenticada
/// para garantir que cada utilizador
/// apenas remove os seus favoritos.
///
/// Mantenho a operação idempotente:
/// quando a associação já não existe,
/// devolvo sucesso sem executar alterações.
///
/// Preservo os restantes erros
/// devolvidos pelo repositório.
/// </summary>
public class RemoveFavoriteCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<RemoveFavoriteCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public RemoveFavoriteCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para remover
    /// a associação entre o utilizador
    /// e o imóvel identificado.
///
/// Não exijo que o imóvel esteja ativo,
/// porque o utilizador deve conseguir
/// remover favoritos de imóveis inativos.
/// </summary>
    public async Task<Result> HandleAsync(
        RemoveFavoriteCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.RealEstateId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        var currentUserResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!currentUserResult.IsSuccessful ||
            currentUserResult.Value <= 0)
        {
            return Result.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        int userId = currentUserResult.Value;

        // Procuro apenas a associação
        // do utilizador autenticado.
        var favoriteResult =
            await _unitOfWork.Favorites
                .GetByUserIdAndRealEstateIdAsync(
                    userId,
                    command.RealEstateId);

        if (!favoriteResult.IsSuccessful)
        {
            // A ausência do favorito não é um erro
            // para uma operação de remoção idempotente.
            if (favoriteResult.Error.Type == ErrorType.NotFound)
            {
                return Result.Success(
                    "O imóvel já não se encontra nos favoritos.");
            }

            return Result.Failure(favoriteResult.Error);
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult =
                    await _unitOfWork.Favorites.RemoveAsync(
                        userId,
                        command.RealEstateId);

                if (!removeResult.IsSuccessful)
                {
                    return Result.Failure(removeResult.Error);
                }

                return Result.Success(
                    "Favorito removido com sucesso.");
            },
            "Erro ao remover o favorito.");
    }
}
