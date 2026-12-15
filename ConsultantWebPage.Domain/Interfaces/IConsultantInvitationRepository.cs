using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

/// <summary>
/// Define as operações de persistência
/// dos convites de consultores.
///
/// O Domain não conhece Entity Framework Core
/// nem detalhes da base de dados.
/// </summary>
public interface IConsultantInvitationRepository
{
    /// <summary>
    /// Adiciona um novo convite.
    /// A transação será gerida pelo UnitOfWork.
    /// </summary>
    Task<Result> AddAsync(
        ConsultantInvitation invitation,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Procura um convite pelo hash do token.
    /// </summary>
    Task<Result<ConsultantInvitation>> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica se já existe um convite pendente
    /// e válido para determinado email.
    /// </summary>
    Task<Result<bool>> ExistsPendingByEmailAsync(
        string email,
        DateTime nowUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Consulta os convites criados
    /// pelo proprietário do website.
    /// </summary>
    Task<Result<IReadOnlyList<ConsultantInvitation>>> GetByInviterAsync(
        int invitedByUserId,
        CancellationToken cancellationToken = default);

    Task<bool> TryAcceptAsync(
        int invitationId,
        int acceptedUserId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default);
}