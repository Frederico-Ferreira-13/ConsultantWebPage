using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Notifications.Commands.MarkNotificationAsRead;

/// <summary>
/// Handler responsável por marcar
/// uma notificação como lida.
///
/// Identifico o utilizador autenticado,
/// verifico se a notificação lhe pertence
/// e atualizo o estado através do Domain.
///
/// A persistência é coordenada
/// pelo TransactionalHandlerBase.
/// </summary>
public sealed class MarkNotificationAsReadCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<MarkNotificationAsReadCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public MarkNotificationAsReadCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        MarkNotificationAsReadCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Valido o identificador da notificação.
        if (command.NotificationId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da notificação é inválido."));
        }

        // Identifico o utilizador autenticado.
        var userResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!userResult.IsSuccessful ||
            userResult.Value <= 0)
        {
            return Result.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Obtenho a notificação através do repositório.
        var notificationResult =
            await _unitOfWork.Notifications
                .GetByIdAsync(command.NotificationId);

        if (!notificationResult.IsSuccessful)
        {
            return Result.Failure(
                notificationResult.Error);
        }

        var notification = notificationResult.Value!;

        // Apenas o destinatário pode
        // marcar a notificação como lida.
        if (notification.RecipientUserId != userResult.Value)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para alterar esta notificação."));
        }

        // Se já estiver lida, não é necessário
        // executar uma nova transação.
        if (notification.IsRead)
        {
            return Result.Success(
                "A notificação já se encontra lida.");
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // A alteração do estado é realizada
                // através da entidade do Domain.
                var readResult = notification.MarkAsRead();

                if (!readResult.IsSuccessful)
                {
                    return Result.Failure(
                        readResult.Error);
                }

                // Preparo a atualização.
                var updateResult =
                    await _unitOfWork.Notifications
                        .UpdateAsync(notification);

                if (!updateResult.IsSuccessful)
                {
                    return Result.Failure(
                        updateResult.Error);
                }

                return Result.Success(
                    "Notificação marcada como lida.");
            },
            "Erro ao atualizar o estado da notificação.");
    }
}