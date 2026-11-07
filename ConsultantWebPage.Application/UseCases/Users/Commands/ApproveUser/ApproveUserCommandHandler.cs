using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.ApproveUser;

/// <summary>
/// Criei este handler para permitir
/// a aprovação administrativa de contas.
///
/// Utilizo Users.Approve para modificar a entidade.
/// </summary>
public sealed class ApproveUserCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<ApproveUserCommand, Result<bool>>
{
    private readonly ICurrentUserService _currentUserService;

    public ApproveUserCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> HandleAsync(
        ApproveUserCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.UserId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        var accessResult = await UserAccess.RequireAdministratorAsync(
            _unitOfWork,
            _currentUserService);

        if (!accessResult.IsSuccessful)
            return Result<bool>.Failure(accessResult.Error);

        var userResult =
            await _unitOfWork.Users.GetByIdAsync(command.UserId);

        if (!userResult.IsSuccessful)
            return Result<bool>.Failure(userResult.Error);

        var user = userResult.Value!;

        if (user.IsApproved)
            return Result<bool>.Success(true);

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var approveResult = user.Approve();

                if (!approveResult.IsSuccessful)
                    return Task.FromResult(
                        Result<bool>.Failure(approveResult.Error));

                return Task.FromResult(Result<bool>.Success(true));
            },
            "Erro ao aprovar o utilizador.");
    }
}
