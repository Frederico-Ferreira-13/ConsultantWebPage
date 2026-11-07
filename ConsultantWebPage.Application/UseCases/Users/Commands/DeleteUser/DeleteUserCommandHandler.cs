using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.DeleteUser;

/// <summary>
/// Criei este Handler para executar a eliminação
/// lógica de uma conta de utilizador.
///
/// Verifico a identidade do utilizador autenticado
/// e confirmo se pode eliminar a conta solicitada.
///
/// Utilizo a entidade Users para aplicar
/// a eliminação lógica, preservando o registo
/// e as suas relações na base de dados.
///
/// Delego a persistência à classe
/// TransactionalHandlerBase.
/// </summary>
public sealed class DeleteUserCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteUserCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeleteUserCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Executa a eliminação lógica do utilizador.
    ///
    /// Apenas o próprio utilizador ou
    /// um administrador podem solicitar
    /// esta operação.
    /// </summary>
    public async Task<Result> HandleAsync(
        DeleteUserCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Valido o identificador recebido.
        if (command.UserId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        // Identifico o utilizador autenticado
        // e verifico se a sua conta está autorizada.
        var actorResult = await UserAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        // Apenas o proprietário da conta
        // ou um administrador pode eliminá-la.
        if (!actorResult.Value!.CanAccess(command.UserId))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para eliminar esta conta."));
        }

        // Consulto a conta que será eliminada.
        var userResult = await _unitOfWork.Users
            .GetByIdAsync(command.UserId);

        if (!userResult.IsSuccessful)
            return Result.Failure(userResult.Error);

        var user = userResult.Value!;

        // Evito repetir alterações caso a conta
        // já tenha sido eliminada logicamente.
        if (user.IsDeleted)
        {
            return Result.Success(
                "A conta já se encontra eliminada.");
        }

        // Aplico a alteração através da entidade
        // e confirmo-a numa transação.
        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                user.Delete();

                return Task.FromResult(
                    Result.Success(
                        "Conta eliminada com sucesso."));
            },
            "Erro ao eliminar a conta do utilizador.");
    }
}
