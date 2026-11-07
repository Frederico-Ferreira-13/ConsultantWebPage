using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Application.UseCases.Users.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetCurrentUser;

/// <summary>
/// Criei este handler para devolver
/// os dados da conta autenticada.
/// </summary>
public sealed class GetCurrentUserQueryHandler
    : IQueryHandler<GetCurrentUserQuery, Result<UserResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCurrentUserQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserResponseDto>> HandleAsync(
        GetCurrentUserQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var actorResult = await UserAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(actorResult.Error);

        var result = await _unitOfWork.Users
            .GetByIdAsync(actorResult.Value!.UserId);

        if (!result.IsSuccessful)
            return Result<UserResponseDto>.Failure(result.Error);

        return Result<UserResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
