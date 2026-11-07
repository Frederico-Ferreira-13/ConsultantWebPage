using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.IsPropertyInCategory;

/// <summary>
/// Criei este handler para verificar
/// se existe uma associação entre
/// um imóvel e uma categoria.
///
/// Confirmo primeiro que o imóvel
/// pode ser consultado.
///
/// Depois utilizo ExistsAsync,
/// evitando carregar todas as categorias.
/// </summary>
public sealed class IsPropertyInCategoryQueryHandler
    : IQueryHandler<
        IsPropertyInCategoryQuery,
        Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public IsPropertyInCategoryQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<bool>> HandleAsync(
        IsPropertyInCategoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RealEstateId <= 0 ||
            query.CategoryId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do imóvel " +
                    "e da categoria são inválidos."));
        }

        var propertyResult =
            await RealEstateCategoryAccess.GetVisiblePropertyAsync(
                _unitOfWork,
                _currentUserService,
                query.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<bool>.Failure(
                propertyResult.Error);
        }

        // O repositório já devolve Result<bool>.
        return await _unitOfWork.RealEstatesCategories.ExistsAsync(
            query.RealEstateId,
            query.CategoryId);
    }
}
