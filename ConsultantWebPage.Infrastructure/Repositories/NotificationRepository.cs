using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Repositório responsável pela persistência
/// e consulta das notificações da plataforma.
///
/// Herdo de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implemento INotificationRepository para
/// consultar notificações por destinatário,
/// filtrar notificações não lidas
/// e calcular a respetiva contagem.
///
/// A confirmação das alterações fica
/// a cargo do UnitOfWork.
/// </summary>
public class NotificationRepository
    : GenericRepository<Notification>,
      INotificationRepository
{
    /// <summary>
    /// Recebo o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public NotificationRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Obtém todas as notificações
    /// destinadas a determinado utilizador.
    ///
    /// Ordeno pelas mais recentes primeiro.
    ///
    /// Utilizo AsNoTracking porque
    /// a consulta não altera entidades.
    /// </summary>
    public async Task<Result<IEnumerable<Notification>>>
        GetByRecipientIdAsync(int recipientUserId)
    {
        if (recipientUserId <= 0)
        {
            return Result<IEnumerable<Notification>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do destinatário é inválido.")
            );
        }

        List<Notification> notifications = await _dbSet
            .AsNoTracking()
            .Where(n =>
                n.RecipientUserId == recipientUserId)
            .OrderByDescending(n => n.CreatedAtUtc)
            .ThenByDescending(n => n.Id)
            .ToListAsync();

        return Result<IEnumerable<Notification>>.Success(
            notifications);
    }

    /// <summary>
    /// Obtém apenas as notificações
    /// que ainda não foram lidas.
    ///
    /// Uma notificação é considerada
    /// não lida quando ReadAtUtc é null.
    /// </summary>
    public async Task<Result<IEnumerable<Notification>>>
        GetUnreadByRecipientIdAsync(int recipientUserId)
    {
        if (recipientUserId <= 0)
        {
            return Result<IEnumerable<Notification>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do destinatário é inválido.")
            );
        }

        List<Notification> notifications = await _dbSet
            .AsNoTracking()
            .Where(n =>
                n.RecipientUserId == recipientUserId &&
                n.ReadAtUtc == null)
            .OrderByDescending(n => n.CreatedAtUtc)
            .ThenByDescending(n => n.Id)
            .ToListAsync();

        return Result<IEnumerable<Notification>>.Success(
            notifications);
    }

    /// <summary>
    /// Conta as notificações não lidas
    /// de determinado utilizador.
    ///
    /// Utilizo CountAsync para executar
    /// a contagem diretamente na base de dados,
    /// sem carregar todas as entidades.
    /// </summary>
    public async Task<Result<int>>
        GetUnreadCountAsync(int recipientUserId)
    {
        if (recipientUserId <= 0)
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do destinatário é inválido.")
            );
        }

        int count = await _dbSet
            .AsNoTracking()
            .CountAsync(n =>
                n.RecipientUserId == recipientUserId &&
                n.ReadAtUtc == null);

        return Result<int>.Success(count);
    }
}