using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Queries.SearchProperties;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetAllActivePropertyDetails;

/// <summary>
/// Criei este handler para reutilizar
/// a pesquisa pública de imóveis.
///
/// Construo uma SearchPropertiesQuery
/// sem filtros adicionais, preservando
/// a paginação e o isolamento por consultor.
/// </summary>
public sealed class GetAllActivePropertyDetailsQueryHandler
    : IQueryHandler<
        GetAllActivePropertyDetailsQuery,
        Result<PagedResult<RealEstateResponseDto>>>
{
    private readonly IQueryHandler<
        SearchPropertiesQuery,
        Result<PagedResult<RealEstateResponseDto>>> _searchHandler;

    public GetAllActivePropertyDetailsQueryHandler(
        IQueryHandler<
            SearchPropertiesQuery,
            Result<PagedResult<RealEstateResponseDto>>> searchHandler)
    {
        _searchHandler = searchHandler
            ?? throw new ArgumentNullException(
                nameof(searchHandler));
    }

    public Task<Result<PagedResult<RealEstateResponseDto>>> HandleAsync(
        GetAllActivePropertyDetailsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        return _searchHandler.HandleAsync(
            new SearchPropertiesQuery(
                ConsultantId: query.ConsultantId,
                Page: query.Page,
                PageSize: query.PageSize),
            cancellationToken);
    }
}
