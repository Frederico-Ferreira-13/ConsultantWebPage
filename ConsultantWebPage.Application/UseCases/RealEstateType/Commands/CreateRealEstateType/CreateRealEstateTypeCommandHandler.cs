using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Application.UseCases.RealEstateType.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateType.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using TypeEntity = ConsultantWebPage.Domain.Entities.RealEstateType;

namespace ConsultantWebPage.Application.UseCases.RealEstateType.Commands.CreateRealEstateType;

public sealed class CreateRealEstateTypeCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          CreateRealEstateTypeCommand,
          Result<RealEstateTypeResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public CreateRealEstateTypeCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<RealEstateTypeResponseDto>> HandleAsync(
        CreateRealEstateTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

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
                    "Apenas administradores podem criar tipos de imóveis."));
        }

        // O Domain valida e normaliza o nome.
        var createResult = TypeEntity.Create(command.TypeName);

        if (!createResult.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                createResult.Error);
        }

        TypeEntity type = createResult.Value!;

        // Verifico a existência de outro tipo com o mesmo nome.
        var existingResult = await _unitOfWork.RealEstatesTypes
            .GetByNameAsync(type.TypeName);

        if (existingResult.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe um tipo de imóvel com este nome."));
        }

        if (existingResult.Error.Type != ErrorType.NotFound)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                existingResult.Error);
        }

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult =
                    await _unitOfWork.RealEstatesTypes.AddAsync(type);

                if (!addResult.IsSuccessful)
                {
                    return Result<TypeEntity>.Failure(addResult.Error);
                }

                return Result<TypeEntity>.Success(type);
            },
            "Erro ao criar o tipo de imóvel.");

        if (!saveResult.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                saveResult.Error);
        }

        return Result<RealEstateTypeResponseDto>.Success(
            type.ToResponseDto());
    }
}
