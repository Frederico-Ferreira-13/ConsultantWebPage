using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

/// <summary>
/// Define as operações de persistência
/// específicas das notificações.
///
/// As operações genéricas são herdadas
/// de IGenericRepository.
///
/// A implementação concreta ficará
/// na camada Infrastructure.
/// </summary>
public interface INotificationRepository
    : IGenericRepository<Notification>
{
    /// <summary>
    /// Obtém as notificações de um utilizador.
    ///
    /// A implementação deverá devolver
    /// as notificações mais recentes primeiro.
    /// </summary>
    Task<Result<IEnumerable<Notification>>>
        GetByRecipientIdAsync(int recipientUserId);

    /// <summary>
    /// Obtém apenas as notificações
    /// que ainda não foram lidas.
    /// </summary>
    Task<Result<IEnumerable<Notification>>>
        GetUnreadByRecipientIdAsync(int recipientUserId);

    /// <summary>
    /// Conta as notificações não lidas
    /// de determinado utilizador.
    /// </summary>
    Task<Result<int>>
        GetUnreadCountAsync(int recipientUserId);
}