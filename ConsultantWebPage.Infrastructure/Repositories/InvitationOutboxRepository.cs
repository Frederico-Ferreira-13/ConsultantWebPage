using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Implementa as operações genéricas e específicas
/// de persistência das mensagens da Outbox.
///
/// As operações genéricas seguem IGenericRepository.
/// As operações específicas controlam o processamento
/// e a reserva exclusiva das mensagens.
///
/// O UnitOfWork confirma as operações que utilizam
/// o tracking normal do Entity Framework.
/// </summary>
public sealed class InvitationOutboxRepository
    : IInvitationOutboxRepository
{
    private readonly ApplicationDbContext _context;

    public InvitationOutboxRepository(
        ApplicationDbContext context)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));
    }

    // ==========================================
    // MÉTODOS GENÉRICOS
    // ==========================================

    public async Task<Result<InvitationOutboxMessage>>
        GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return Result<InvitationOutboxMessage>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da mensagem é inválido."
                )
            );
        }

        var message = await _context
            .Set<InvitationOutboxMessage>()
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (message is null)
        {
            return Result<InvitationOutboxMessage>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "Mensagem da Outbox não encontrada."
                )
            );
        }

        return Result<InvitationOutboxMessage>.Success(
            message
        );
    }

    public async Task<
        Result<IEnumerable<InvitationOutboxMessage>>>
        GetAllAsync()
    {
        var messages = await _context
            .Set<InvitationOutboxMessage>()
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAtUtc)
            .ToListAsync();

        return Result<
            IEnumerable<InvitationOutboxMessage>>.Success(
                messages
            );
    }

    public Task<Result> AddAsync(
        InvitationOutboxMessage message)
    {
        return AddAsync(
            message,
            CancellationToken.None
        );
    }

    // Overload utilizado pelo InviteConsultantCommandHandler.
    public async Task<Result> AddAsync(
        InvitationOutboxMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        cancellationToken.ThrowIfCancellationRequested();

        await _context
            .Set<InvitationOutboxMessage>()
            .AddAsync(message, cancellationToken);

        // A gravação é confirmada pelo UnitOfWork.
        return Result.Success();
    }

    public Task<Result> UpdateAsync(
        InvitationOutboxMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        _context
            .Set<InvitationOutboxMessage>()
            .Update(message);

        return Task.FromResult(Result.Success());
    }

    public Task<Result> RemoveAsync(
        InvitationOutboxMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        _context
            .Set<InvitationOutboxMessage>()
            .Remove(message);

        return Task.FromResult(Result.Success());
    }

    public Task<bool> ExistsAsync(int id)
    {
        if (id <= 0)
        {
            return Task.FromResult(false);
        }

        return _context
            .Set<InvitationOutboxMessage>()
            .AsNoTracking()
            .AnyAsync(m => m.Id == id);
    }

    // ==========================================
    // CONSULTAR MENSAGENS PENDENTES
    // ==========================================

    public async Task<
        Result<IReadOnlyList<InvitationOutboxMessage>>>
        GetPendingAsync(
            DateTime nowUtc,
            int batchSize,
            CancellationToken cancellationToken = default)
    {
        if (nowUtc.Kind != DateTimeKind.Utc ||
            batchSize is < 1 or > 100)
        {
            return Result<
                IReadOnlyList<InvitationOutboxMessage>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "Os parâmetros de consulta são inválidos."
                    )
                );
        }

        var messages = await _context
            .Set<InvitationOutboxMessage>()
            .AsNoTracking()
            .Where(m =>
                m.SentAtUtc == null &&
                m.AttemptCount < 5 &&
                m.NextAttemptAtUtc != null &&
                m.NextAttemptAtUtc <= nowUtc &&
                (m.LeaseUntilUtc == null ||
                 m.LeaseUntilUtc <= nowUtc))
            .OrderBy(m => m.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        return Result<
            IReadOnlyList<InvitationOutboxMessage>>.Success(
                messages
            );
    }

    // ==========================================
    // RESERVAR MENSAGEM
    // ==========================================

    public async Task<bool> TryClaimAsync(
        int messageId,
        Guid leaseId,
        DateTime nowUtc,
        DateTime leaseUntilUtc,
        CancellationToken cancellationToken = default)
    {
        if (messageId <= 0 ||
            leaseId == Guid.Empty ||
            nowUtc.Kind != DateTimeKind.Utc ||
            leaseUntilUtc.Kind != DateTimeKind.Utc ||
            leaseUntilUtc <= nowUtc)
        {
            throw new ArgumentException(
                "Os dados da reserva são inválidos."
            );
        }

        int affectedRows = await _context
            .Set<InvitationOutboxMessage>()
            .Where(m =>
                m.Id == messageId &&
                m.SentAtUtc == null &&
                m.AttemptCount < 5 &&
                m.NextAttemptAtUtc != null &&
                m.NextAttemptAtUtc <= nowUtc &&
                (m.LeaseUntilUtc == null ||
                 m.LeaseUntilUtc <= nowUtc))
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        m => m.LeaseId,
                        (Guid?)leaseId)
                    .SetProperty(
                        m => m.LeaseUntilUtc,
                        (DateTime?)leaseUntilUtc),
                cancellationToken
            );

        return affectedRows == 1;
    }

    // ==========================================
    // CONFIRMAR ENVIO
    // ==========================================

    public async Task<bool> MarkSentAsync(
        int messageId,
        Guid leaseId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        int affectedRows = await _context
            .Set<InvitationOutboxMessage>()
            .Where(m =>
                m.Id == messageId &&
                m.LeaseId == leaseId &&
                m.LeaseUntilUtc > nowUtc &&
                m.SentAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        m => m.SentAtUtc,
                        (DateTime?)nowUtc)
                    .SetProperty(
                        m => m.NextAttemptAtUtc,
                        (DateTime?)null)
                    .SetProperty(
                        m => m.LeaseId,
                        (Guid?)null)
                    .SetProperty(
                        m => m.LeaseUntilUtc,
                        (DateTime?)null)
                    .SetProperty(
                        m => m.LastError,
                        (string?)null),
                cancellationToken
            );

        return affectedRows == 1;
    }

    // ==========================================
    // REGISTAR FALHA
    // ==========================================

    public async Task<bool> MarkFailedAsync(
        int messageId,
        Guid leaseId,
        DateTime nowUtc,
        DateTime? nextAttemptAtUtc,
        string errorCode,
        CancellationToken cancellationToken = default)
    {
        // Deve receber apenas códigos controlados
        // pela aplicação, nunca mensagens SMTP
        // que possam conter tokens ou dados sensíveis.

        string safeError =
            errorCode switch
            {
                "InvitationUnavailable" =>
                    "InvitationUnavailable",

                "DeliveryFailed" =>
                    "DeliveryFailed",

                _ => "DeliveryFailed"
            };

        int affectedRows = await _context
            .Set<InvitationOutboxMessage>()
            .Where(m =>
                m.Id == messageId &&
                m.LeaseId == leaseId &&
                m.LeaseUntilUtc > nowUtc &&
                m.SentAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        m => m.AttemptCount,
                        m => m.AttemptCount + 1)
                    .SetProperty(
                        m => m.NextAttemptAtUtc,
                        m => safeError == "InvitationUnavailable" ||
                            m.AttemptCount + 1 >= 5
                                ? (DateTime?)null
                                : nextAttemptAtUtc)
                    .SetProperty(
                        m => m.LastError,
                        safeError)
                    .SetProperty(
                        m => m.LeaseId,
                        (Guid?)null)
                    .SetProperty(
                        m => m.LeaseUntilUtc,
                        (DateTime?)null),
                cancellationToken
            );

        return affectedRows == 1;
    }
}