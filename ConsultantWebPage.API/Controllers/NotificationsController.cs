using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Notifications.Commands.MarkNotificationAsRead;
using ConsultantWebPage.Application.UseCases.Notifications.DTOs;
using ConsultantWebPage.Application.UseCases.Notifications.Queries.GetMyNotifications;
using ConsultantWebPage.Application.UseCases.Notifications.Queries.GetUnreadNotificationCount;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Disponibiliza os endpoints responsáveis
/// pela consulta e gestão das notificações.
///
/// Não implemento regras de negócio
/// diretamente no Controller.
///
/// Delego as operações para os
/// respetivos Commands e Queries.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class NotificationsController : ControllerBase
{
    private readonly IQueryHandler<
        GetMyNotificationsQuery,
        Result<IEnumerable<NotificationDto>>> _getNotificationsHandler;

    private readonly IQueryHandler<
        GetUnreadNotificationCountQuery,
        Result<int>> _getUnreadCountHandler;

    private readonly ICommandHandler<
        MarkNotificationAsReadCommand,
        Result> _markAsReadHandler;

    public NotificationsController(
        IQueryHandler<
            GetMyNotificationsQuery,
            Result<IEnumerable<NotificationDto>>> getNotificationsHandler,

        IQueryHandler<
            GetUnreadNotificationCountQuery,
            Result<int>> getUnreadCountHandler,

        ICommandHandler<
            MarkNotificationAsReadCommand,
            Result> markAsReadHandler)
    {
        _getNotificationsHandler = getNotificationsHandler
            ?? throw new ArgumentNullException(
                nameof(getNotificationsHandler));

        _getUnreadCountHandler = getUnreadCountHandler
            ?? throw new ArgumentNullException(
                nameof(getUnreadCountHandler));

        _markAsReadHandler = markAsReadHandler
            ?? throw new ArgumentNullException(
                nameof(markAsReadHandler));
    }

    /// <summary>
    /// Obtém as notificações pertencentes
    /// ao utilizador autenticado.
    ///
    /// GET api/notifications
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyNotifications(
        CancellationToken cancellationToken)
    {
        var query = new GetMyNotificationsQuery();

        var result = await _getNotificationsHandler
            .HandleAsync(query, cancellationToken);

        if (!result.IsSuccessful)
        {
            return MapError(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém a quantidade de notificações
    /// que ainda não foram lidas.
    ///
    /// GET api/notifications/unread-count
    /// </summary>
    [HttpGet("unread-count")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUnreadCount(
        CancellationToken cancellationToken)
    {
        var query =
            new GetUnreadNotificationCountQuery();

        var result = await _getUnreadCountHandler
            .HandleAsync(query, cancellationToken);

        if (!result.IsSuccessful)
        {
            return MapError(result.Error);
        }

        return Ok(new
        {
            Count = result.Value
        });
    }

    /// <summary>
    /// Marca determinada notificação como lida.
    ///
    /// Apenas o destinatário da notificação
    /// poderá realizar esta operação.
    ///
    /// PATCH api/notifications/{id}/read
    /// </summary>
    [HttpPatch("{id:int}/read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command =
            new MarkNotificationAsReadCommand(id);

        var result = await _markAsReadHandler
            .HandleAsync(command, cancellationToken);

        if (!result.IsSuccessful)
        {
            return MapError(result.Error);
        }

        return Ok(new
        {
            Message = "Notificação marcada como lida."
        });
    }

    /// <summary>
    /// Converte os erros da aplicação
    /// em respostas HTTP adequadas.
    ///
    /// Este mapeamento poderá ser substituído
    /// pelo mecanismo centralizado de erros
    /// utilizado nos restantes Controllers.
    /// </summary>
    private IActionResult MapError(Error error)
    {
        int statusCode = error.Type switch
        {
            ErrorType.Unauthorized =>
                StatusCodes.Status401Unauthorized,

            ErrorType.Forbidden =>
                StatusCodes.Status403Forbidden,

            ErrorType.NotFound =>
                StatusCodes.Status404NotFound,

            _ => StatusCodes.Status400BadRequest
        };

        return StatusCode(statusCode, error);
    }
}