using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Common;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.GetCategoriesByProperty;

/// <summary>
/// Criei este handler para consultar
/// as categorias de um imóvel.
///
/// Permito a consulta pública
/// quando o imóvel está ativo.
///
/// Para imóveis inativos, verifico
/// as permissões do consultor
/// ou administrador.
///
/// Converto as associações em DTOs.
/// </summary>
public sealed class GetCategoriesByPropertyQueryHandler
    : IQueryHandler<
        GetCategoriesByPropertyQuery,
        Result<IReadOnlyList<PropertyCategoryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCategoriesByPropertyQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<IReadOnlyList<PropertyCategoryDto>>> HandleAsync(
        GetCategoriesByPropertyQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RealEstateId <= 0)
        {
            return Result<IReadOnlyList<PropertyCategoryDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        // Confirmo se o imóvel pode ser consultado.
        var propertyResult =
            await RealEstateCategoryAccess.GetVisiblePropertyAsync(
                _unitOfWork,
                _currentUserService,
                query.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<IReadOnlyList<PropertyCategoryDto>>.Failure(
                propertyResult.Error);
        }

        // Consulto as associações no repositório.
        var result =
            await _unitOfWork.RealEstatesCategories
                .GetByRealEstateIdAsync(
                    query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<PropertyCategoryDto>>.Failure(
                result.Error);
        }

        IReadOnlyList<PropertyCategoryDto> categories =
            result.Value!.ToPropertyCategoryDtos();

        return Result<IReadOnlyList<PropertyCategoryDto>>.Success(
            categories);
    }
}
