using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetAverageForProperty;

/// <summary>
/// Criei este handler para calcular
/// a média das classificações de um imóvel.
///
/// Utilizo o método específico
/// GetAverageByRealEstateIdAsync
/// do repositório.
///
/// Não implemento o cálculo aqui,
/// porque já existe na Infrastructure.
/// </summary>
public sealed class GetAverageForPropertyQueryHandler
    : IQueryHandler<
        GetAverageForPropertyQuery,
        Result<double>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAverageForPropertyQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public Task<Result<double>> HandleAsync(
        GetAverageForPropertyQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RealEstateId <= 0)
        {
            return Task.FromResult(
                Result<double>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador do imóvel é inválido.")));
        }

        return _unitOfWork.Rating
            .GetAverageByRealEstateIdAsync(query.RealEstateId);
    }
}
