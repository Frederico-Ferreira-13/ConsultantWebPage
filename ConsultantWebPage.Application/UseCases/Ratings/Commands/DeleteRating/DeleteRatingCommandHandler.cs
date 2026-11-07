using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Ratings.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using RatingEntity = ConsultantWebPage.Domain.Entities.Rating;

namespace ConsultantWebPage.Application.UseCases.Ratings.Commands.DeleteRating;

/// <summary>
/// Criei este handler para eliminar
/// classificações atribuídas a imóveis.
///
/// Verifico a identidade do utilizador
/// e confirmo que é o autor da avaliação
/// ou um administrador da plataforma.
///
/// Utilizo RemoveAsync do repositório
/// para executar a eliminação física.
/// </summary>
public sealed class DeleteRatingCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteRatingCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeleteRatingCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para eliminar
    /// uma classificação existente.
///
/// Valido o identificador, a identidade
/// e a autorização antes de remover o registo.
/// </summary>
    public async Task<Result> HandleAsync(
        DeleteRatingCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.RatingId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da classificação é inválido."));
        }

        var actorResult = await RatingAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result.Failure(actorResult.Error);
        }

        var ratingResult = await _unitOfWork.Rating
            .GetByIdAsync(command.RatingId);

        if (!ratingResult.IsSuccessful)
        {
            return Result.Failure(ratingResult.Error);
        }

        RatingEntity rating = ratingResult.Value!;

        if (!actorResult.Value!.CanDelete(rating))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para eliminar esta classificação."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult = await _unitOfWork.Rating
                    .RemoveAsync(rating);

                if (!removeResult.IsSuccessful)
                {
                    return Result.Failure(removeResult.Error);
                }

                return Result.Success(
                    "Classificação eliminada com sucesso.");
            },
            "Erro ao eliminar a classificação.");
    }
}
