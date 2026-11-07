using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using FavoriteEntity = ConsultantWebPage.Domain.Entities.Favorite;

namespace ConsultantWebPage.Application.UseCases.Favorites.Queries.GetUserFavorites;

/// <summary>
/// Criei este handler para consultar
/// os favoritos de um utilizador.
///
/// Utilizo ICurrentUserService
/// para identificar a sessão autenticada.
///
/// Confirmo que o utilizador apenas
/// consulta os próprios favoritos.
///
/// Delego a pesquisa ao IFavoriteRepository,
/// que devolve os registos
/// ordenados dos mais recentes
/// para os mais antigos.
/// </summary>
public class GetUserFavoritesQueryHandler
    : IQueryHandler<
        GetUserFavoritesQuery,
        Result<IEnumerable<FavoriteEntity>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUserFavoritesQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para consultar
    /// os favoritos do utilizador identificado.
///
/// Valido o identificador e confirmo
/// que corresponde à sessão autenticada.
///
/// Devolvo o resultado do repositório,
/// preservando eventuais erros de consulta.
/// </summary>
    public async Task<Result<IEnumerable<FavoriteEntity>>> HandleAsync(
        GetUserFavoritesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (query.UserId <= 0)
        {
            return Result<IEnumerable<FavoriteEntity>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        var currentUserResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!currentUserResult.IsSuccessful ||
            currentUserResult.Value <= 0)
        {
            return Result<IEnumerable<FavoriteEntity>>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        if (query.UserId != currentUserResult.Value)
        {
            return Result<IEnumerable<FavoriteEntity>>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não podes consultar favoritos " +
                    "de outro utilizador."));
        }

        return await _unitOfWork.Favorites
            .GetByUserIdAsync(query.UserId);
    }
}
