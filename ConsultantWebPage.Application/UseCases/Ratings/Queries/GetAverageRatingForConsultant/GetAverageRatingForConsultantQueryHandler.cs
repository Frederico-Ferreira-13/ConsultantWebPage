using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetAverageRatingForConsultant;

/// <summary>
/// Criei este handler para consultar
/// a média global das classificações
/// dos imóveis de um consultor.
///
/// Utilizo GetAverageByConsultantIdAsync,
/// que relaciona as classificações
/// com os imóveis do consultor.
///
/// Desta forma, não confundo
/// ConsultantId com RealEstateId.
/// </summary>
public sealed class GetAverageRatingForConsultantQueryHandler
    : IQueryHandler<
        GetAverageRatingForConsultantQuery,
        Result<double>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAverageRatingForConsultantQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public Task<Result<double>> HandleAsync(
        GetAverageRatingForConsultantQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.ConsultantId <= 0)
        {
            return Task.FromResult(
                Result<double>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador do consultor é inválido.")));
        }

        return _unitOfWork.Rating
            .GetAverageByConsultantIdAsync(query.ConsultantId);
    }
}
