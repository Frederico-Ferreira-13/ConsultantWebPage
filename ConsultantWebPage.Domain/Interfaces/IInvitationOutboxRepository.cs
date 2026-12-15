using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

/// <summary>
/// Define operações específicas da Outbox.
///
/// As operações genéricas são herdadas
/// de IGenericRepository.
/// </summary>
public interface IInvitationOutboxRepository
    : IGenericRepository<InvitationOutboxMessage>
{
    Task<Result<IReadOnlyList<InvitationOutboxMessage>>>
        GetPendingAsync(
            DateTime nowUtc,
            int batchSize,
            CancellationToken cancellationToken = default);

    Task<bool> TryClaimAsync(
        int messageId,
        Guid leaseId,
        DateTime nowUtc,
        DateTime leaseUntilUtc,
        CancellationToken cancellationToken = default);

    Task<bool> MarkSentAsync(
        int messageId,
        Guid leaseId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default);

    Task<bool> MarkFailedAsync(
        int messageId,
        Guid leaseId,
        DateTime nowUtc,
        DateTime? nextAttemptAtUtc,
        string errorCode,
        CancellationToken cancellationToken = default);
}