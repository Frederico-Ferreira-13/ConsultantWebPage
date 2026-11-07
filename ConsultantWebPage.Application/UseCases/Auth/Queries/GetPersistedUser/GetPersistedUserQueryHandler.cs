using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Auth.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using UserEntity = ConsultantWebPage.Domain.Entities.Users;

namespace ConsultantWebPage.Application.UseCases.Auth.Queries.GetPersistedUser;

/// <summary>
/// Criei este handler para consultar
/// os dados do utilizador autenticado.
///
/// Utilizo ICurrentUserService para obter
/// o identificador associado ao token.
///
/// Depois consulto o repositório Users
/// para obter os dados atuais da conta.
///
/// Devolvo CurrentUserDto para evitar
/// expor diretamente a entidade do Domain.
/// </summary>
public sealed class GetPersistedUserQueryHandler
    : IQueryHandler<
        GetPersistedUserQuery,
        Result<CurrentUserDto>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public GetPersistedUserQueryHandler(
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));

        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para consultar
    /// os dados do utilizador da sessão atual.
///
/// Primeiro identifico o utilizador,
/// depois verifico se a conta ainda existe,
/// está ativa e continua aprovada.
///
/// Finalmente converto os dados
/// num DTO de resposta.
/// </summary>
    public async Task<Result<CurrentUserDto>> HandleAsync(
        GetPersistedUserQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        Result<int> userIdResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!userIdResult.IsSuccessful ||
            userIdResult.Value <= 0)
        {
            return Result<CurrentUserDto>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "Não autenticado ou token inválido."));
        }

        Result<UserEntity> userResult =
            await _unitOfWork.Users.GetByIdAsync(
                userIdResult.Value);

        if (!userResult.IsSuccessful)
        {
            return Result<CurrentUserDto>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.InvalidToken,
                    "A conta associada ao token já não está disponível."));
        }

        UserEntity user = userResult.Value!;

        if (!user.IsActive || user.IsDeleted)
        {
            return Result<CurrentUserDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta encontra-se inativa ou bloqueada."));
        }

        if (!user.IsApproved)
        {
            return Result<CurrentUserDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta ainda não está aprovada."));
        }

        var dto = new CurrentUserDto(
            user.UserId,
            user.FullName,
            user.UserName,
            user.Contact.Email,
            user.UsersRoleId,
            user.IsApproved,
            user.ProfilePicture);

        return Result<CurrentUserDto>.Success(dto);
    }
}
