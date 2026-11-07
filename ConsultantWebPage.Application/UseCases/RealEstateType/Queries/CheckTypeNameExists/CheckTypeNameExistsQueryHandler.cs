using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateType.Queries.CheckTypeNameExists;

public sealed class CheckTypeNameExistsQueryHandler
    : IQueryHandler<CheckTypeNameExistsQuery, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CheckTypeNameExistsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<bool>> HandleAsync(
        CheckTypeNameExistsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        // Preservo o comportamento antigo:
        // um nome vazio não corresponde
        // a qualquer tipo existente.
        if (string.IsNullOrWhiteSpace(query.TypeName))
            return Result<bool>.Success(false);

        var result = await _unitOfWork.RealEstatesTypes
            .GetByNameAsync(query.TypeName.Trim());

        if (result.IsSuccessful)
            return Result<bool>.Success(true);

        if (result.Error.Type == ErrorType.NotFound)
            return Result<bool>.Success(false);

        return Result<bool>.Failure(result.Error);
    }
}
