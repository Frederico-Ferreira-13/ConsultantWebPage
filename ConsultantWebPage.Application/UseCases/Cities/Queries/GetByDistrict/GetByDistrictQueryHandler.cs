using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Cities.Queries.GetByDistrict;

/// <summary>
/// Criei este handler para consultar
/// as cidades de um determinado distrito.
///
/// Utilizo GetByDistrictNameAsync
/// para filtrar os registos diretamente
/// na base de dados.
/// </summary>
public class GetByDistrictQueryHandler
    : IQueryHandler<
        GetByDistrictQuery,
        Result<IEnumerable<City>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetByDistrictQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IEnumerable<City>>> HandleAsync(
        GetByDistrictQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query.District))
        {
            return Result<IEnumerable<City>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do distrito é obrigatório."));
        }

        return await _unitOfWork.Cities
            .GetByDistrictNameAsync(query.District.Trim());
    }
}
