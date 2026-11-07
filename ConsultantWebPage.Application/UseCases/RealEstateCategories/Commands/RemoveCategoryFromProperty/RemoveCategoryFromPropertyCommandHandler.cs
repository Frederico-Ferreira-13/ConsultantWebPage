using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.RemoveCategoryFromProperty;

/// <summary>
/// Criei este handler para remover
/// categorias dos imóveis.
///
/// Confirmo a autorização
/// antes de consultar ou modificar
/// a associação pretendida.
///
/// Mantenho a remoção idempotente,
/// devolvendo sucesso quando a associação
/// já não existe.
/// </summary>
public sealed class RemoveCategoryFromPropertyCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<RemoveCategoryFromPropertyCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public RemoveCategoryFromPropertyCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        RemoveCategoryFromPropertyCommand command,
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
                    "e da categoria são inválidos."));
        }

        // Confirmo as permissões sobre o imóvel.
        var propertyResult =
            await RealEstateCategoryAccess.GetManageablePropertyAsync(
                _unitOfWork,
                _currentUserService,
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result.Failure(propertyResult.Error);
        }

        // Verifico a existência da associação.
        var existsResult =
            await _unitOfWork.RealEstatesCategories.ExistsAsync(
                command.RealEstateId,
                command.CategoryId);

        if (!existsResult.IsSuccessful)
        {
            return Result.Failure(existsResult.Error);
        }

        if (existsResult.Value is false)
        {
            return Result.Success(
                "A categoria já não está associada ao imóvel.");
        }

        // Removo a associação através
        // dos dois identificadores.
        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult =
                    await _unitOfWork.RealEstatesCategories.RemoveAsync(
                        command.RealEstateId,
                        command.CategoryId);

                if (!removeResult.IsSuccessful)
                {
                    return Result.Failure(removeResult.Error);
                }

                return Result.Success(
                    "Categoria removida do imóvel com sucesso.");
            },
            "Erro ao remover a categoria do imóvel.");
    }
}
