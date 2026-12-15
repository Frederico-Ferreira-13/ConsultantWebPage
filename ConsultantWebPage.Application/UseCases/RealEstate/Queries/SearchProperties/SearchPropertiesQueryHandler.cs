using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.SearchProperties;

/// <summary>
/// Criei este handler para executar
/// a pesquisa pública de imóveis.
///
/// Delego os filtros e a paginação
/// ao IRealEstateRepository.
///
/// Converto os imóveis para DTOs públicos
/// e preservo os dados de paginação.
/// </summary>
public sealed class SearchPropertiesQueryHandler
    : IQueryHandler<
        SearchPropertiesQuery,
        Result<PagedResult<RealEstateResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchPropertiesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<PagedResult<RealEstateResponseDto>>>
        HandleAsync(
            SearchPropertiesQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        Console.WriteLine(
            $"[DEBUG PUBLIC SEARCH] " +
            $"ConsultantId={query.ConsultantId}, " +
            $"Page={query.Page}, " +
            $"PageSize={query.PageSize}");        

        if (query.ConsultantId <= 0 ||
            query.Page <= 0 ||
            query.PageSize <= 0 ||
            query.PageSize > 100)
        {
            return Result<
                PagedResult<RealEstateResponseDto>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O consultor ou os parâmetros " +
                        "de paginação são inválidos."));
        }

        var searchResult = await _unitOfWork.RealEstates
            .SearchAsync(
                consultantId: query.ConsultantId,
                searchTerm: query.SearchTerm,
                cityId: query.CityId,
                categoryId: query.CategoryId,
                minPrice: query.MinPrice,
                maxPrice: query.MaxPrice,
                rooms: query.Rooms,
                page: query.Page,
                pageSize: query.PageSize);

        if (!searchResult.IsSuccessful)
        {
            return Result<
                PagedResult<RealEstateResponseDto>>.Failure(
                    searchResult.Error);
        }

        var page = searchResult.Value!;

        // Preservo o total e a página,
        // mas converto os elementos em DTOs.
        var response = new PagedResult<RealEstateResponseDto>(
            page.Items.ToResponseDtos(),
            page.TotalCount,
            page.Page,
            page.PageSize);

        return Result<
            PagedResult<RealEstateResponseDto>>.Success(
                response);
    }
}
