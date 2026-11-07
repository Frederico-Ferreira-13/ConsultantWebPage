using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.AboutMe.Queries.HasAboutMeProfile;

public class HasAboutMeProfileQueryHandler : IQueryHandler<HasAboutMeProfileQuery, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    public HasAboutMeProfileQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<bool>> HandleAsync(
        HasAboutMeProfileQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.UserId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        bool exists = await _unitOfWork.AboutMe
            .ExistsByUserIdAsync(query.UserId);

        return Result<bool>.Success(exists);
    }
}
