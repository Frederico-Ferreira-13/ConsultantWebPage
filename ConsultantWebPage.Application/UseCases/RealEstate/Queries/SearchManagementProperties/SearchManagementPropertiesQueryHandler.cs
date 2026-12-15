using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.SearchManagementProperties;

/// <summary>
/// Executa a pesquisa administrativa de imóveis.
///
/// Responsabilidades:
/// - Identificar e autorizar o utilizador;
/// - Validar os parâmetros da pesquisa;
/// - Consultar imóveis ativos e inativos;
/// - Converter as entidades em DTOs de gestão;
/// - Preservar os dados de paginação.
///
/// A persistência continua delegada
/// ao IRealEstateRepository.
/// </summary>
public sealed class SearchManagementPropertiesQueryHandler
    : IQueryHandler<
        SearchManagementPropertiesQuery,
        Result<PagedResult<RealEstateManagementDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public SearchManagementPropertiesQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<PagedResult<RealEstateManagementDto>>>
        HandleAsync(
            SearchManagementPropertiesQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR PARÂMETROS
        // ==========================================

        if (query.Page <= 0 ||
            query.PageSize <= 0 ||
            query.PageSize > 100)
        {
            return Result<
                PagedResult<RealEstateManagementDto>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "Os parâmetros de paginação são inválidos."));
        }

        if (query.CityId.HasValue &&
            query.CityId.Value <= 0)
        {
            return Result<
                PagedResult<RealEstateManagementDto>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador da cidade é inválido."));
        }

        // ==========================================
        // 2. IDENTIFICAR E AUTORIZAR UTILIZADOR
        // ==========================================

        var actorResult = await RealEstateAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<
                PagedResult<RealEstateManagementDto>>.Failure(
                    actorResult.Error);
        }

        // Nesta fase, a consulta fica limitada
        // aos imóveis associados ao utilizador.
        //
        // A pesquisa global de administradores
        // será implementada separadamente.
        int consultantId = actorResult.Value!.UserId;

        // ==========================================
        // 3. PESQUISAR IMÓVEIS
        // ==========================================

        var searchResult = await _unitOfWork.RealEstates
            .SearchForManagementAsync(
                consultantId: consultantId,
                searchTerm: query.SearchTerm,
                cityId: query.CityId,
                status: query.Status,
                page: query.Page,
                pageSize: query.PageSize);

        if (!searchResult.IsSuccessful)
        {
            return Result<
                PagedResult<RealEstateManagementDto>>.Failure(
                    searchResult.Error);
        }

        // ==========================================
        // 4. CONVERTER PARA DTOs DE GESTÃO
        // ==========================================

        var resultPage = searchResult.Value!;

        var response = new PagedResult<RealEstateManagementDto>(
            resultPage.Items
                .Select(property => property.ToManagementDto())
                .ToList(),
            resultPage.TotalCount,
            resultPage.Page,
            resultPage.PageSize);

        // ==========================================
        // 5. DEVOLVER RESULTADO
        // ==========================================

        return Result<
            PagedResult<RealEstateManagementDto>>.Success(
                response);
    }
}