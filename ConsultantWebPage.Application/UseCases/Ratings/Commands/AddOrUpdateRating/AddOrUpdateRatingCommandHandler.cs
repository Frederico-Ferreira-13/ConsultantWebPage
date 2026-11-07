using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Ratings.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;
using RatingEntity = ConsultantWebPage.Domain.Entities.Rating;

namespace ConsultantWebPage.Application.UseCases.Ratings.Commands.AddOrUpdateRating;

/// <summary>
/// Criei este handler para permitir
/// que os utilizadores classifiquem imóveis.
///
/// Verifico a identidade autenticada
/// e confirmo que o imóvel está disponível.
///
/// Quando já existe uma classificação
/// do utilizador para o imóvel,
/// atualizo o número de estrelas.
///
/// Caso contrário, crio uma nova entidade
/// através do factory method Rating.Create.
///
/// Coordeno a persistência através
/// do TransactionalHandlerBase.
/// </summary>
public sealed class AddOrUpdateRatingCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<AddOrUpdateRatingCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public AddOrUpdateRatingCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para registar
    /// uma classificação entre 1 e 5 estrelas.
///
/// Utilizo os métodos do Domain
/// para validar e modificar a classificação.
///
/// Preservo os erros dos repositórios
/// e evito duplicar classificações.
/// </summary>
    public async Task<Result> HandleAsync(
        AddOrUpdateRatingCommand command,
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

        // Utilizo o Value Object para validar
        // a quantidade de estrelas.
        var starsResult = StarRating.Create(command.Stars);

        if (!starsResult.IsSuccessful)
        {
            return Result.Failure(starsResult.Error);
        }

        var actorResult = await RatingAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result.Failure(actorResult.Error);
        }

        int userId = actorResult.Value!.UserId;

        // Confirmo que o imóvel existe e está ativo.
        var realEstateResult = await _unitOfWork.RealEstates
            .GetByIdAsync(command.RealEstateId);

        if (!realEstateResult.IsSuccessful)
        {
            return Result.Failure(realEstateResult.Error);
        }

        if (!realEstateResult.Value!.GetIsActive())
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel não está disponível para classificação."));
        }

        // Procuro uma classificação anterior
        // do utilizador para este imóvel.
        //
        // A ordem dos argumentos é UserId,
        // seguido de RealEstateId.
        var existingResult = await _unitOfWork.Rating
            .GetByUserAndRealEstateAsync(
                userId,
                command.RealEstateId);

        if (existingResult.IsSuccessful)
        {
            RatingEntity existingRating = existingResult.Value!;

            // Se as estrelas não mudaram,
            // não preciso de guardar alterações.
            if (existingRating.RatingValue.Value == command.Stars)
            {
                return Result.Success(
                    "O imóvel já tem esta classificação.");
            }

            // Atualizo a entidade acompanhada
            // pelo Entity Framework.
            return await ExecuteInTransactionAsync(
                async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var updateResult = existingRating.UpdateRating(
                        command.Stars);

                    if (!updateResult.IsSuccessful)
                    {
                        return Result.Failure(updateResult.Error);
                    }

                    // O repositório devolveu a entidade
                    // acompanhada pelo DbContext.
                    // CommitAsync irá persistir a alteração.
                    return await Task.FromResult(
                        Result.Success(
                            "Classificação atualizada com sucesso."));
                },
                "Erro ao atualizar a classificação.");
        }

        // Só considero que não existe classificação
        // quando recebo efetivamente NotFound.
        if (existingResult.Error.Type != ErrorType.NotFound)
        {
            return Result.Failure(existingResult.Error);
        }

        // Crio a classificação através do Domain.
        var createResult = RatingEntity.Create(
            command.RealEstateId,
            userId,
            command.Stars);

        if (!createResult.IsSuccessful)
        {
            return Result.Failure(createResult.Error);
        }

        RatingEntity newRating = createResult.Value!;

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult = await _unitOfWork.Rating
                    .AddAsync(newRating);

                if (!addResult.IsSuccessful)
                {
                    return Result.Failure(addResult.Error);
                }

                return Result.Success(
                    "Classificação registada com sucesso.");
            },
            "Erro ao registar a classificação.");
    }
}
