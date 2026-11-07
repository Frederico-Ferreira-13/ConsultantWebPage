using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.ActivateUser;

/// <summary>
/// Criei este handler para permitir
/// a reativação administrativa de contas.
/// </summary>
public sealed class ActivateUserCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<ActivateUserCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public ActivateUserCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result> HandleAsync(
        ActivateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.UserId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        var accessResult = await UserAccess.RequireAdministratorAsync(
            _unitOfWork,
            _currentUserService);

        if (!accessResult.IsSuccessful)
            return Result.Failure(accessResult.Error);

        var userResult =
            await _unitOfWork.Users.GetByIdAsync(command.UserId);

        if (!userResult.IsSuccessful)
            return Result.Failure(userResult.Error);

        var user = userResult.Value!;

        if (user.IsActive && !user.IsDeleted)
            return Result.Success("A conta já está ativa.");

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                user.Activate();

                return Task.FromResult(
                    Result.Success("Conta reativada com sucesso."));
            },
            "Erro ao reativar a conta.");
    }
}
