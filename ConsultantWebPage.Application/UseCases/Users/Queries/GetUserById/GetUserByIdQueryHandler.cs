using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Application.UseCases.Users.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetUserById;

/// <summary>
/// Criei este handler para permitir a consulta
/// ao próprio utilizador ou a um administrador.
/// </summary>
public sealed class GetUserByIdQueryHandler
    : IQueryHandler<GetUserByIdQuery, Result<UserResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUserByIdQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserResponseDto>> HandleAsync(
        GetUserByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.UserId <= 0)
        {
            return Result<UserResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        var actorResult = await UserAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(actorResult.Error);

        if (!actorResult.Value!.CanAccess(query.UserId))
        {
            return Result<UserResponseDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para consultar esta conta."));
        }

        var userResult =
            await _unitOfWork.Users.GetByIdAsync(query.UserId);

        if (!userResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(userResult.Error);

        return Result<UserResponseDto>.Success(
            userResult.Value!.ToResponseDto());
    }
}
