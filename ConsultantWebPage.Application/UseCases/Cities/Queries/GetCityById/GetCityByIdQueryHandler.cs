using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Cities.Queries.GetCityById;

/// <summary>
/// Criei este handler para consultar
/// uma cidade através do respetivo ID.
///
/// Valido o identificador recebido
/// e delego a operação ao repositório.
/// </summary>
public class GetCityByIdQueryHandler
    : IQueryHandler<GetCityByIdQuery, Result<City>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCityByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<City>> HandleAsync(
        GetCityByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (query.CityId <= 0)
        {
            return Result<City>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da cidade é inválido."));
        }

        return await _unitOfWork.Cities.GetByIdAsync(
            query.CityId);
    }
}
