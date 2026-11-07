using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;
using RealEstateEntity = ConsultantWebPage.Domain.Entities.RealEstate;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Commands.CreateRealEstate;

/// <summary>
/// Criei este handler para registar
/// novos imóveis na plataforma.
///
/// Identifico o consultor autenticado,
/// valido o tipo de imóvel e a cidade,
/// crio os Value Objects Money e Address
/// e utilizo RealEstate.Create.
///
/// Coordeno a persistência através
/// do TransactionalHandlerBase.
/// </summary>
public sealed class CreateRealEstateCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          CreateRealEstateCommand,
          Result<RealEstateManagementDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public CreateRealEstateCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<RealEstateManagementDto>> HandleAsync(
        CreateRealEstateCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.Address is null)
        {
            return Result<RealEstateManagementDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "A morada do imóvel é obrigatória."));
        }

        // Confirmo a identidade e a autorização.
        var actorResult = await RealEstateAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<RealEstateManagementDto>.Failure(
                actorResult.Error);
        }

        int consultantId = actorResult.Value!.UserId;

        // Confirmo que o tipo de imóvel existe.
        bool typeExists = await _unitOfWork.RealEstatesTypes
            .ExistsAsync(command.RealEstateTypeId);

        if (!typeExists)
        {
            return Result<RealEstateManagementDto>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O tipo de imóvel indicado não existe."));
        }

        // Confirmo que a cidade está registada.
        bool cityExists = await _unitOfWork.Cities
            .ExistsAsync(command.CityId);

        if (!cityExists)
        {
            return Result<RealEstateManagementDto>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "A cidade indicada não existe."));
        }

        // Crio o Value Object Money.
        var priceResult = Money.Create(
            command.Price,
            command.Currency);

        if (!priceResult.IsSuccessful)
        {
            return Result<RealEstateManagementDto>.Failure(
                priceResult.Error);
        }

        // Crio o Value Object Address.
        var addressResult = Address.Create(
            command.Address.Street,
            command.Address.Number,
            command.Address.City,
            command.Address.PostalCode,
            command.Address.Country,
            command.Address.Complement);

        if (!addressResult.IsSuccessful)
        {
            return Result<RealEstateManagementDto>.Failure(
                addressResult.Error);
        }

        // Crio a entidade através do Domain.
        var createResult = RealEstateEntity.Create(
            realEstateTypeId: command.RealEstateTypeId,
            consultantId: consultantId,
            cityId: command.CityId,
            title: command.Title,
            description: command.Description,
            thumbnailUrl: command.ThumbnailUrl,
            externalSourceUrl: command.ExternalSourceUrl,
            externalReferenceId: command.ExternalReferenceId,
            price: priceResult.Value!,
            address: addressResult.Value!,
            status: "Inactive",
            isFeatured: command.IsFeatured);

        if (!createResult.IsSuccessful)
        {
            return Result<RealEstateManagementDto>.Failure(
                createResult.Error);
        }

        RealEstateEntity property = createResult.Value!;

        // Confirmo a criação antes de construir
        // o DTO com o ID gerado pela base de dados.
        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult = await _unitOfWork.RealEstates
                    .AddAsync(property);

                if (!addResult.IsSuccessful)
                {
                    return Result<RealEstateEntity>.Failure(
                        addResult.Error);
                }

                return Result<RealEstateEntity>.Success(
                    property);
            },
            "Erro ao criar o imóvel.");

        if (!saveResult.IsSuccessful)
        {
            return Result<RealEstateManagementDto>.Failure(
                saveResult.Error);
        }

        return Result<RealEstateManagementDto>.Success(
            saveResult.Value!.ToManagementDto());
    }
}
