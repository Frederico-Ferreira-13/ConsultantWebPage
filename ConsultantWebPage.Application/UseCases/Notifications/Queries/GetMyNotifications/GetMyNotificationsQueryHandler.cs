using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Notifications.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases
    .Notifications.Queries.GetMyNotifications;

/// <summary>
/// Consulta as notificações destinadas
/// ao utilizador autenticado.
///
/// Utilizo ICurrentUserService para
/// identificar o destinatário.
///
/// Converto as entidades do Domain
/// em DTOs antes de devolver os resultados.
/// </summary>
public sealed class GetMyNotificationsQueryHandler
    : IQueryHandler<
        GetMyNotificationsQuery,
        Result<IEnumerable<NotificationDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly ICurrentUserService _currentUserService;

    public GetMyNotificationsQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<Result<IEnumerable<NotificationDto>>> HandleAsync(
        GetMyNotificationsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        // Identifico o utilizador autenticado.
        var userResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!userResult.IsSuccessful ||
            userResult.Value <= 0)
        {
            return Result<IEnumerable<NotificationDto>>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Consulto apenas as notificações
        // destinadas ao utilizador autenticado.
        var notificationsResult =
            await _unitOfWork.Notifications
                .GetByRecipientIdAsync(userResult.Value);

        if (!notificationsResult.IsSuccessful)
        {
            return Result<IEnumerable<NotificationDto>>.Failure(
                notificationsResult.Error);
        }

        // Converto as entidades para DTOs.
        IEnumerable<NotificationDto> notifications =
            notificationsResult.Value!
                .Select(notification => new NotificationDto(
                    notification.NotificationId,
                    notification.Title,
                    notification.Message,
                    notification.Type,
                    notification.RelatedEntityId,
                    notification.CreatedAtUtc,
                    notification.ReadAtUtc,
                    notification.IsRead))
                .ToList();

        return Result<IEnumerable<NotificationDto>>.Success(
            notifications);
    }
}