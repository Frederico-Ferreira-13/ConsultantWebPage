using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using FavoriteEntity = ConsultantWebPage.Domain.Entities.Favorite;

namespace ConsultantWebPage.Application.UseCases.Favorites.Commands.AddFavorite;

/// <summary>
/// Criei este handler para adicionar
/// imóveis aos favoritos de um utilizador.
///
/// Utilizo ICurrentUserService para obter
/// o identificador do utilizador autenticado.
///
/// Verifico se o imóvel existe, está ativo
/// e ainda não foi adicionado aos favoritos.
///
/// Utilizo o método Create da entidade Favorite
/// e coordeno a persistência através
/// do TransactionalHandlerBase.
/// </summary>
public class AddFavoriteCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<AddFavoriteCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public AddFavoriteCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para validar
    /// e adicionar um imóvel aos favoritos.
///
/// Quando o imóvel já pertence aos favoritos,
/// devolvo sucesso sem criar outro registo.
///
/// Preservo eventuais erros dos repositórios
/// em vez de os tratar como ausência de dados.
/// </summary>
    public async Task<Result> HandleAsync(
        AddFavoriteCommand command,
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

        // Identifico o utilizador autenticado.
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

        // Confirmo que o imóvel existe
        // e está disponível.
        var propertyResult =
            await _unitOfWork.RealEstates.GetByIdAsync(
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result.Failure(propertyResult.Error);
        }

        if (!propertyResult.Value!.GetIsActive())
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel não está disponível."));
        }

        // Verifico se o utilizador
        // já guardou este imóvel.
        var existsResult =
            await _unitOfWork.Favorites.ExistsAsync(
                userId,
                command.RealEstateId);

        if (!existsResult.IsSuccessful)
        {
            return Result.Failure(existsResult.Error);
        }

        if (existsResult.Value is true)
        {
            return Result.Success(
                "O imóvel já se encontra nos favoritos.");
        }

        // Crio a entidade através do Domain.
        var createResult = FavoriteEntity.Create(
            userId,
            command.RealEstateId);

        if (!createResult.IsSuccessful)
        {
            return Result.Failure(createResult.Error);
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
                    return Result.Failure(addResult.Error);
                }

                return Result.Success(
                    "Favorito adicionado com sucesso.");
            },
            "Erro ao adicionar o favorito.");
    }
}
