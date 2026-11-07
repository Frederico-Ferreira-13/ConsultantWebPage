using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.ChangeUserPassword;

/// <summary>
/// Criei este handler para alterar passwords.
///
/// Verifico a password atual através do BCrypt,
/// gero um novo hash e atualizo as credenciais
/// sem guardar a password original.
/// </summary>
public sealed class ChangeUserPasswordCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<ChangeUserPasswordCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IPasswordHasherService _passwordHasher;

    public ChangeUserPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IPasswordHasherService passwordHasher)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result> HandleAsync(
        ChangeUserPasswordCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(command.OldPassword) ||
            string.IsNullOrWhiteSpace(command.NewPassword) ||
            command.NewPassword.Length < 8)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "As passwords são obrigatórias " +
                    "e a nova deve ter pelo menos 8 caracteres."));
        }

        var actorResult = await UserAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        var userResult = await _unitOfWork.Users
            .GetByIdAsync(actorResult.Value!.UserId);

        if (!userResult.IsSuccessful)
            return Result.Failure(userResult.Error);

        var user = userResult.Value!;

        if (!_passwordHasher.VerifyPassword(
            user.PasswordHash,
            command.OldPassword))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A password atual está incorreta."));
        }

        // Evito voltar a guardar a mesma password.
        if (_passwordHasher.VerifyPassword(
            user.PasswordHash,
            command.NewPassword))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A nova password deve ser diferente da atual."));
        }

        string salt = _passwordHasher.GenerateSalt();

        var hashResult = _passwordHasher.HashPassword(
            command.NewPassword,
            salt);

        if (!hashResult.IsSuccessful)
            return Result.Failure(hashResult.Error);

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                Result updateResult = user.SetPassword(
                    hashResult.Value!.Hash,
                    salt);

                if (!updateResult.IsSuccessful)
                    return Task.FromResult(updateResult);

                return Task.FromResult(
                    Result.Success("Password alterada com sucesso."));
            },
            "Erro ao alterar a password.");
    }
}
