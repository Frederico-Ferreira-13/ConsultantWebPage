using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Cities.Queries.GetAllDistricts;

/// <summary>
/// Criei este handler para consultar
/// os nomes dos distritos existentes.
///
/// Utilizo as cidades registadas
/// para construir a lista de distritos.
///
/// Removo duplicados e ordeno os resultados
/// para facilitar a apresentação no frontend.
/// </summary>
public class GetAllDistrictsQueryHandler
    : IQueryHandler<
        GetAllDistrictsQuery,
        Result<IEnumerable<string>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllDistrictsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IEnumerable<string>>> HandleAsync(
        GetAllDistrictsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        var result = await _unitOfWork.Cities.GetAllAsync();

        if (!result.IsSuccessful)
        {
            return Result<IEnumerable<string>>.Failure(
                result.Error);
        }

        var districts = result.Value!
            .Select(city => city.DistrictName?.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        return Result<IEnumerable<string>>.Success(districts);
    }
}
