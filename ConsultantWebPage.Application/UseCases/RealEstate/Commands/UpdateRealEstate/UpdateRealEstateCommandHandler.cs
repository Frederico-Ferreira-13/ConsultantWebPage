using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Commands.UpdateRealEstate;

/// <summary>
/// Criei este handler para editar
/// os dados de imóveis existentes.
///
/// Valido a autorização, a cidade,
/// o tipo de imóvel e os Value Objects.
///
/// Depois utilizo RealEstate.Update
/// para aplicar as alterações.
/// </summary>
public sealed class UpdateRealEstateCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateRealEstateCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateRealEstateCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        UpdateRealEstateCommand command,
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

        if (command.Address is null)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "A morada é obrigatória."));
        }

        var actorResult = await RealEstateAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        var propertyResult = await _unitOfWork.RealEstates
            .GetByIdAsync(command.RealEstateId);

        if (!propertyResult.IsSuccessful)
            return Result.Failure(propertyResult.Error);

        var property = propertyResult.Value!;

        if (!actorResult.Value!.CanManage(property))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para editar este imóvel."));
        }

        // Confirmo que as referências existem.
        bool typeExists = await _unitOfWork.RealEstatesTypes
            .ExistsAsync(command.RealEstateTypeId);

        bool cityExists = await _unitOfWork.Cities
            .ExistsAsync(command.CityId);

        if (!typeExists || !cityExists)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O tipo de imóvel ou a cidade não existe."));
        }

        // Construo e valido os Value Objects.
        var priceResult = Money.Create(
            command.Price,
            command.Currency);

        if (!priceResult.IsSuccessful)
            return Result.Failure(priceResult.Error);

        var addressResult = Address.Create(
            command.Address.Street,
            command.Address.Number,
            command.Address.City,
            command.Address.PostalCode,
            command.Address.Country,
            command.Address.Complement);

        if (!addressResult.IsSuccessful)
            return Result.Failure(addressResult.Error);

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Preservo o consultor e o estado atual.
                var updateResult = property.Update(
                    command.RealEstateTypeId,
                    property.ConsultantId,
                    command.CityId,
                    command.Title,
                    command.Description,
                    command.ThumbnailUrl,
                    command.ExternalSourceUrl,
                    command.ExternalReferenceId,
                    priceResult.Value!,
                    addressResult.Value!,
                    property.Status,
                    command.IsFeatured);

                if (!updateResult.IsSuccessful)
                    return Result.Failure(updateResult.Error);

                return Result.Success(
                    "Imóvel atualizado com sucesso.");
            },
            "Erro ao atualizar o imóvel.");
    }
}
