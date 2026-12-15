using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases
    .Notifications.Queries.GetUnreadNotificationCount;

/// <summary>
/// Obtém a quantidade de notificações
/// não lidas do utilizador autenticado.
///
/// Identifico o utilizador através
/// do ICurrentUserService.
///
/// Não permito selecionar livremente
/// o destinatário da consulta.
/// </summary>
public sealed class GetUnreadNotificationCountQueryHandler
    : IQueryHandler<GetUnreadNotificationCountQuery, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly ICurrentUserService _currentUserService;

    public GetUnreadNotificationCountQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<Result<int>> HandleAsync(
        GetUnreadNotificationCountQuery query,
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
            return Result<int>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Conto apenas as notificações
        // pertencentes ao utilizador autenticado.
        var countResult =
            await _unitOfWork.Notifications
                .GetUnreadCountAsync(userResult.Value);

        if (!countResult.IsSuccessful)
        {
            return Result<int>.Failure(countResult.Error);
        }

        return Result<int>.Success(countResult.Value);
    }
}