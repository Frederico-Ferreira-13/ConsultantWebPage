using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Application.UseCases.RealEstateType.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateType.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateType.Commands.UpdateRealEstateType;

public sealed class UpdateRealEstateTypeCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          UpdateRealEstateTypeCommand,
          Result<RealEstateTypeResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateRealEstateTypeCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<RealEstateTypeResponseDto>> HandleAsync(
        UpdateRealEstateTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.RealEstateTypeId <= 0)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do tipo é inválido."));
        }

        var actorResult = await RealEstateAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                actorResult.Error);
        }

        if (!actorResult.Value!.IsAdministrator)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Apenas administradores podem editar tipos de imóveis."));
        }

        var typeResult = await _unitOfWork.RealEstatesTypes
            .GetByIdAsync(command.RealEstateTypeId);

        if (!typeResult.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                typeResult.Error);
        }

        var type = typeResult.Value!;

        // Valido o nome antes de procurar duplicados.
        var validationResult =
            ConsultantWebPage.Domain.Entities.RealEstateType.Create(
                command.TypeName);

        if (!validationResult.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                validationResult.Error);
        }

        string normalizedName =
            validationResult.Value!.TypeName;

        if (type.TypeName == normalizedName)
        {
            return Result<RealEstateTypeResponseDto>.Success(
                type.ToResponseDto());
        }

        var duplicateResult = await _unitOfWork.RealEstatesTypes
            .GetByNameAsync(normalizedName);

        if (duplicateResult.IsSuccessful &&
            duplicateResult.Value!.RealEstateTypeId != type.RealEstateTypeId)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe outro tipo de imóvel com este nome."));
        }

        if (!duplicateResult.IsSuccessful &&
            duplicateResult.Error.Type != ErrorType.NotFound)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                duplicateResult.Error);
        }

        var updateResult = await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // A entidade obtida por GetByIdAsync
                // é acompanhada pelo DbContext.
                Result result = type.Update(normalizedName);

                return Task.FromResult(result);
            },
            "Erro ao atualizar o tipo de imóvel.");

        if (!updateResult.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                updateResult.Error);
        }

        return Result<RealEstateTypeResponseDto>.Success(
            type.ToResponseDto());
    }
}
