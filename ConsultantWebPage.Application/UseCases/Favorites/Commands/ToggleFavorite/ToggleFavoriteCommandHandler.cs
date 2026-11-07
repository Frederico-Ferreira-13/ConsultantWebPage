using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using FavoriteEntity = ConsultantWebPage.Domain.Entities.Favorite;

namespace ConsultantWebPage.Application.UseCases.Favorites.Commands.ToggleFavorite;

/// <summary>
/// Criei este handler para alternar
/// o estado de favorito de um imóvel.
///
/// Identifico o utilizador através
/// de ICurrentUserService.
///
/// Quando a associação já existe,
/// removo o favorito.
///
/// Quando ainda não existe,
/// verifico se o imóvel está disponível
/// e crio a nova associação.
///
/// Devolvo true quando o imóvel fica
/// nos favoritos e false quando é removido.
/// </summary>
public class ToggleFavoriteCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<ToggleFavoriteCommand, Result<bool>>
{
    private readonly ICurrentUserService _currentUserService;

    public ToggleFavoriteCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para identificar
    /// o estado atual da associação
    /// entre o utilizador e o imóvel.
///
/// Utilizo o resultado da consulta
/// para determinar se devo adicionar
/// ou remover o favorito.
/// </summary>
    public async Task<Result<bool>> HandleAsync(
        ToggleFavoriteCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.RealEstateId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        var currentUserResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!currentUserResult.IsSuccessful ||
            currentUserResult.Value <= 0)
        {
            return Result<bool>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        int userId = currentUserResult.Value;

        // Verifico primeiro se a associação existe.
        var favoriteResult =
            await _unitOfWork.Favorites
                .GetByUserIdAndRealEstateIdAsync(
                    userId,
                    command.RealEstateId);

        if (favoriteResult.IsSuccessful)
        {
            // O favorito existe.
            // Posso removê-lo mesmo que o imóvel
            // já não esteja disponível.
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
                        return Result<bool>.Failure(
                            removeResult.Error);
                    }

                    return Result<bool>.Success(
                        false,
                        "Favorito removido com sucesso.");
                },
                "Erro ao remover o favorito.");
        }

        // Uma falha técnica não significa
        // que o favorito não exista.
        if (favoriteResult.Error.Type != ErrorType.NotFound)
        {
            return Result<bool>.Failure(
                favoriteResult.Error);
        }

        // Só verifico se o imóvel está ativo
        // quando pretendo criar um novo favorito.
        var propertyResult =
            await _unitOfWork.RealEstates.GetByIdAsync(
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<bool>.Failure(
                propertyResult.Error);
        }

        if (!propertyResult.Value!.GetIsActive())
        {
            return Result<bool>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel não está disponível."));
        }

        var createResult = FavoriteEntity.Create(
            userId,
            command.RealEstateId);

        if (!createResult.IsSuccessful)
        {
            return Result<bool>.Failure(
                createResult.Error);
        }

        FavoriteEntity favorite = createResult.Value!;

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult =
                    await _unitOfWork.Favorites.AddAsync(
                        favorite);

                if (!addResult.IsSuccessful)
                {
                    return Result<bool>.Failure(
                        addResult.Error);
                }

                return Result<bool>.Success(
                    true,
                    "Favorito adicionado com sucesso.");
            },
            "Erro ao adicionar o favorito.");
    }
}
