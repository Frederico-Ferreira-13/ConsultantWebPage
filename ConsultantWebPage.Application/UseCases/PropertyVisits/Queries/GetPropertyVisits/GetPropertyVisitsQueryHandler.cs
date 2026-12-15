using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyVisits.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Queries.GetPropertyVisits;

/// <summary>
/// Consulta solicitações de visita e acrescenta
/// a identificação comercial do imóvel e
/// o nome do cliente.
///
/// A Application utiliza os repositórios
/// através do IUnitOfWork.
/// </summary>
public sealed class GetPropertyVisitsQueryHandler
    : IQueryHandler<
        GetPropertyVisitsQuery,
        Result<PropertyVisitListResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPropertyVisitsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<PropertyVisitListResponseDto>>
        HandleAsync(
            GetPropertyVisitsQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR PAGINAÇÃO
        // ==========================================

        if (query.Page < 1 ||
            query.PageSize < 1 ||
            query.PageSize > 100)
        {
            return Result<PropertyVisitListResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A paginação é inválida."));
        }

        // ==========================================
        // 2. VALIDAR ESTADO
        // ==========================================

        string status =
            query.Status?.Trim() ?? string.Empty;

        if (status != "Pending" &&
            status != "Confirmed" &&
            status != "Rejected" &&
            status != "Cancelled")
        {
            return Result<PropertyVisitListResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O estado da visita é inválido."));
        }

        // ==========================================
        // 3. CONSULTAR VISITAS
        // ==========================================

        var visitsResult = await _unitOfWork.PropertyVisits
            .GetByStatusAsync(
                status,
                query.Page,
                query.PageSize,
                cancellationToken);

        if (!visitsResult.IsSuccessful)
        {
            return Result<PropertyVisitListResponseDto>.Failure(
                visitsResult.Error);
        }

        // ==========================================
        // 4. CONTAR VISITAS
        // ==========================================

        var countResult = await _unitOfWork.PropertyVisits
            .CountByStatusAsync(
                status,
                cancellationToken);

        if (!countResult.IsSuccessful)
        {
            return Result<PropertyVisitListResponseDto>.Failure(
                countResult.Error);
        }

        // ==========================================
        // 5. CONSTRUIR DTOs COM DADOS ASSOCIADOS
        // ==========================================

        var items = new List<PropertyVisitListItemDto>();

        foreach (var visit in visitsResult.Value!)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Procurar o imóvel associado à visita.
            var propertyResult =
                await _unitOfWork.RealEstates
                    .GetByIdAsync(visit.RealEstateId);

            if (!propertyResult.IsSuccessful)
            {
                return Result<PropertyVisitListResponseDto>
                    .Failure(propertyResult.Error);
            }

            var property = propertyResult.Value!;

            // Procurar o cliente que solicitou a visita.
            var userResult =
                await _unitOfWork.Users
                    .GetByIdAsync(visit.UserId);

            if (!userResult.IsSuccessful)
            {
                return Result<PropertyVisitListResponseDto>
                    .Failure(userResult.Error);
            }

            var user = userResult.Value!;

            items.Add(new PropertyVisitListItemDto(
                PropertyVisitId: visit.PropertyVisitId,
                RealEstateId: visit.RealEstateId,
                UserId: visit.UserId,
                PreferredDate: visit.PreferredDate,
                Status: visit.Status,
                CreatedAt: visit.CreatedAt,
                PropertyTitle: property.Title,
                ExternalReferenceId: property.ExternalReferenceId,
                ClientName: user.FullName
            ));
        }

        // ==========================================
        // 6. CONSTRUIR RESPOSTA PAGINADA
        // ==========================================

        var response = new PropertyVisitListResponseDto(
            items,
            countResult.Value,
            query.Page,
            query.PageSize);

        return Result<PropertyVisitListResponseDto>.Success(
            response);
    }
}