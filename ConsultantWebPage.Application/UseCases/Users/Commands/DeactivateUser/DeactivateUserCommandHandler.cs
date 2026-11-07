using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.DeactivateUser;

/// <summary>
/// Criei este handler para permitir a desativação
/// pelo próprio utilizador ou pela administração.
/// </summary>
public sealed class DeactivateUserCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeactivateUserCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeactivateUserCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result> HandleAsync(
        DeactivateUserCommand command,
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

        var actorResult = await UserAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        if (!actorResult.Value!.CanAccess(command.UserId))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não pode desativar esta conta."));
        }

        var userResult =
            await _unitOfWork.Users.GetByIdAsync(command.UserId);

        if (!userResult.IsSuccessful)
            return Result.Failure(userResult.Error);

        var user = userResult.Value!;

        if (!user.IsActive)
            return Result.Success("A conta já está desativada.");

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                user.Deactivate();

                return Task.FromResult(
                    Result.Success("Conta desativada com sucesso."));
            },
            "Erro ao desativar a conta.");
    }
}
