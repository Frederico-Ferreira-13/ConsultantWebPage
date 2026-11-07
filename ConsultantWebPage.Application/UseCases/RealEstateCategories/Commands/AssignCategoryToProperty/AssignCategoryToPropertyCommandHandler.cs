using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.AssignCategoryToProperty;

/// <summary>
/// Criei este handler para associar
/// categorias aos imóveis.
///
/// Verifico as permissões de gestão,
/// confirmo que a categoria existe
/// e impeço associações duplicadas.
///
/// Utilizo RealEstateCategory.Create
/// para construir a associação.
///
/// Confirmo a persistência através
/// do TransactionalHandlerBase.
/// </summary>
public sealed class AssignCategoryToPropertyCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<AssignCategoryToPropertyCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public AssignCategoryToPropertyCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        AssignCategoryToPropertyCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.RealEstateId <= 0 ||
            command.CategoryId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do imóvel " +
                    "e da categoria devem ser positivos."));
        }

        // Confirmo que o utilizador
        // pode gerir o imóvel.
        var propertyResult =
            await RealEstateCategoryAccess.GetManageablePropertyAsync(
                _unitOfWork,
                _currentUserService,
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result.Failure(propertyResult.Error);
        }

        // Confirmo que a categoria existe.
        bool categoryExists =
            await _unitOfWork.Categories.ExistsAsync(
                command.CategoryId);

        if (!categoryExists)
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "A categoria indicada não existe."));
        }

        // Verifico se a associação já existe.
        var existsResult =
            await _unitOfWork.RealEstatesCategories.ExistsAsync(
                command.RealEstateId,
                command.CategoryId);

        if (!existsResult.IsSuccessful)
        {
            return Result.Failure(existsResult.Error);
        }

        if (existsResult.Value)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Esta categoria já está associada ao imóvel."));
        }

        // Utilizo o factory method do Domain.
        var createResult = RealEstateCategory.Create(
            command.RealEstateId,
            command.CategoryId);

        if (!createResult.IsSuccessful)
        {
            return Result.Failure(createResult.Error);
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult =
                    await _unitOfWork.RealEstatesCategories.AddAsync(
                        createResult.Value!);

                if (!addResult.IsSuccessful)
                {
                    return Result.Failure(addResult.Error);
                }

                return Result.Success(
                    "Categoria associada ao imóvel com sucesso.");
            },
            "Erro ao associar a categoria ao imóvel.");
    }
}
