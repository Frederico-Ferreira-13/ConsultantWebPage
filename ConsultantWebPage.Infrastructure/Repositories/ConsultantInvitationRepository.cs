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
/// Implementa a persistência dos convites
/// de consultores através do Entity Framework Core.
///
/// A responsabilidade deste repositório é:
/// - Guardar convites.
/// - Consultar convites por token.
/// - Verificar convites pendentes.
/// - Consultar os convites do proprietário.
///
/// A gestão das transações pertence ao UnitOfWork.
/// </summary>
public sealed class ConsultantInvitationRepository
    : IConsultantInvitationRepository
{
    private readonly ApplicationDbContext _context;

    public ConsultantInvitationRepository(
        ApplicationDbContext context)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));
    }

    // ==========================================
    // ADICIONAR CONVITE
    // ==========================================

    public async Task<Result> AddAsync(
        ConsultantInvitation invitation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(invitation);

        cancellationToken.ThrowIfCancellationRequested();

        await _context.Set<ConsultantInvitation>()
            .AddAsync(invitation, cancellationToken);

        // Não chamamos SaveChangesAsync aqui.
        // O UnitOfWork controla a transação.

        return Result.Success();
    }

    // ==========================================
    // CONSULTAR POR TOKEN HASH
    // ==========================================

    public async Task<Result<ConsultantInvitation>>
        GetByTokenHashAsync(
            string tokenHash,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            return Result<ConsultantInvitation>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do convite é inválido."
                )
            );
        }

        string normalizedHash = tokenHash.Trim();

        var invitation = await _context
            .Set<ConsultantInvitation>()
            .AsTracking()
            .FirstOrDefaultAsync(
                item => item.TokenHash == normalizedHash,
                cancellationToken
            );

        if (invitation is null)
        {
            return Result<ConsultantInvitation>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "Convite não encontrado."
                )
            );
        }

        return Result<ConsultantInvitation>.Success(
            invitation
        );
    }

    // ==========================================
    // VERIFICAR CONVITES PENDENTES
    // ==========================================

    public async Task<Result<bool>>
        ExistsPendingByEmailAsync(
            string email,
            DateTime nowUtc,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O email do consultor é obrigatório."
                )
            );
        }

        if (nowUtc.Kind != DateTimeKind.Utc)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A data de referência deve estar em UTC."
                )
            );
        }

        string normalizedEmail =
            email.Trim().ToLowerInvariant();

        bool exists = await _context
            .Set<ConsultantInvitation>()
            .AsNoTracking()
            .AnyAsync(
                item =>
                    item.Email == normalizedEmail &&
                    item.AcceptedAtUtc == null &&
                    item.RevokedAtUtc == null &&
                    item.ExpiresAtUtc > nowUtc,
                cancellationToken
            );

        return Result<bool>.Success(exists);
    }

    // ==========================================
    // CONSULTAR CONVITES DO PROPRIETÁRIO
    // ==========================================

    public async Task<
        Result<IReadOnlyList<ConsultantInvitation>>>
        GetByInviterAsync(
            int invitedByUserId,
            CancellationToken cancellationToken = default)
    {
        if (invitedByUserId <= 0)
        {
            return Result<
                IReadOnlyList<ConsultantInvitation>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador do proprietário é inválido."
                    )
                );
        }

        var invitations = await _context
            .Set<ConsultantInvitation>()
            .AsNoTracking()
            .Where(
                item =>
                    item.InvitedByUserId == invitedByUserId
            )
            .OrderByDescending(
                item => item.CreatedAtUtc
            )
            .ToListAsync(cancellationToken);

        return Result<
            IReadOnlyList<ConsultantInvitation>>.Success(
                invitations
            );
    }

    /// <summary>
    /// Marca um convite como aceite de forma condicional.
    ///
    /// Retorna false se o convite já tiver sido aceite,
    /// revogado ou estiver expirado.
    ///
    /// Deve ser executado dentro da mesma transação
    /// que cria a conta do consultor.
    /// </summary>
    public async Task<bool> TryAcceptAsync(
        int invitationId,
        int acceptedUserId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        if (invitationId <= 0 ||
            acceptedUserId <= 0 ||
            nowUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "Os parâmetros de aceitação são inválidos.");
        }

        int affectedRows = await _context
            .Set<ConsultantInvitation>()
            .Where(invitation =>
                invitation.Id == invitationId &&
                invitation.AcceptedAtUtc == null &&
                invitation.RevokedAtUtc == null &&
                invitation.ExpiresAtUtc > nowUtc)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        invitation => invitation.AcceptedUserId,
                        (int?)acceptedUserId)
                    .SetProperty(
                        invitation => invitation.AcceptedAtUtc,
                        (DateTime?)nowUtc),
                cancellationToken);

        return affectedRows == 1;
    }
}