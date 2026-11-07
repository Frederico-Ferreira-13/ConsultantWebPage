using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Cities.Queries.GetCityByName;

/// <summary>
/// Criei este handler para consultar
/// uma cidade através do nome e distrito.
///
/// Valido os dados recebidos
/// e utilizo o método específico
/// do ICityRepository.
/// </summary>
public class GetCityByNameQueryHandler
    : IQueryHandler<GetCityByNameQuery, Result<City>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCityByNameQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<City>> HandleAsync(
        GetCityByNameQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query.Name) ||
            string.IsNullOrWhiteSpace(query.DistrictName))
        {
            return Result<City>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome da cidade e o distrito são obrigatórios."));
        }

        if (query.Name.Trim().Length > 100 ||
            query.DistrictName.Trim().Length > 100)
        {
            return Result<City>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome da cidade e o distrito " +
                    "não podem exceder 100 caracteres."));
        }

        return await _unitOfWork.Cities
            .GetByNameAndDistrictAsync(
                query.Name.Trim(),
                query.DistrictName.Trim());
    }
}
