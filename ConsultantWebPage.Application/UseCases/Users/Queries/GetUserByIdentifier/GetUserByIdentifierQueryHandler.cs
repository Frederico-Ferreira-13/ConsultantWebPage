using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Application.UseCases.Users.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using UserEntity = ConsultantWebPage.Domain.Entities.Users;

namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetUserByIdentifier;

/// <summary>
/// Criei este handler para pesquisar uma conta
/// através do email ou username.
///
/// Reservo a consulta à administração,
/// porque a resposta contém dados pessoais.
/// </summary>
public sealed class GetUserByIdentifierQueryHandler
    : IQueryHandler<
        GetUserByIdentifierQuery,
        Result<UserResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUserByIdentifierQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserResponseDto>> HandleAsync(
        GetUserByIdentifierQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query.Identifier))
        {
            return Result<UserResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O identificador é obrigatório."));
        }

        var accessResult = await UserAccess.RequireAdministratorAsync(
            _unitOfWork,
            _currentUserService);

        if (!accessResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(accessResult.Error);

        string identifier = query.Identifier.Trim();

        Result<UserEntity> userResult =
            await _unitOfWork.Users.GetByEmailAsync(identifier);

        // Só procuro pelo username quando o email
        // não corresponde a uma conta.
        if (!userResult.IsSuccessful &&
            userResult.Error.Type == ErrorType.NotFound)
        {
            userResult = await _unitOfWork.Users
                .GetByUserNameAsync(identifier);
        }

        if (!userResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(userResult.Error);

        return Result<UserResponseDto>.Success(
            userResult.Value!.ToResponseDto());
    }
}
