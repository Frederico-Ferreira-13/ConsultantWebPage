using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Cities.Queries.GetAllCities;

/// <summary>
/// Criei este handler para obter
/// todas as cidades disponíveis.
///
/// Utilizo o repositório Cities
/// através do IUnitOfWork.
///
/// Como esta operação é apenas de leitura,
/// não utilizo uma transação de escrita.
/// </summary>
public class GetAllCitiesQueryHandler
    : IQueryHandler<
        GetAllCitiesQuery,
        Result<IEnumerable<City>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllCitiesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public Task<Result<IEnumerable<City>>> HandleAsync(
        GetAllCitiesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        return _unitOfWork.Cities.GetAllAsync();
    }
}
