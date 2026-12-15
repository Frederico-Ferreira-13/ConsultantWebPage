using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.InviteConsultant;

/// <summary>
/// Cria convites para novos consultores.
///
/// Apenas o proprietário principal do website
/// pode convidar membros para a sua equipa.
///
/// O convite e a mensagem da Outbox são
/// persistidos na mesma transação.
/// </summary>
public sealed class InviteConsultantCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<InviteConsultantCommand, Result>
{
    private static readonly TimeSpan InvitationLifetime =
        TimeSpan.FromDays(2);

    private readonly ICurrentUserService _currentUserService;
    private readonly IWebsiteOwnerResolver _websiteOwnerResolver;
    private readonly IInvitationTokenProtector _tokenProtector;

    public InviteConsultantCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IWebsiteOwnerResolver websiteOwnerResolver,
        IInvitationTokenProtector tokenProtector)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));

        _websiteOwnerResolver = websiteOwnerResolver
            ?? throw new ArgumentNullException(
                nameof(websiteOwnerResolver));

        _tokenProtector = tokenProtector
            ?? throw new ArgumentNullException(
                nameof(tokenProtector));
    }

    public async Task<Result> HandleAsync(
        InviteConsultantCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. IDENTIFICAR UTILIZADOR AUTENTICADO
        // ==========================================

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService
        );

        if (!actorResult.IsSuccessful)
        {
            return Result.Failure(actorResult.Error);
        }

        var actor = actorResult.Value!;

        // ==========================================
        // 2. VALIDAR PERFIL ADMINISTRATIVO
        // ==========================================

        if (!actor.IsAdministrator)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Apenas o administrador pode convidar consultores."
                )
            );
        }

        // ==========================================
        // 3. IDENTIFICAR PROPRIETÁRIO DO WEBSITE
        // ==========================================

        var ownerResult =
            await _websiteOwnerResolver
                .ResolveOwnerUserIdAsync(
                    cancellationToken
                );

        if (!ownerResult.IsSuccessful)
        {
            return Result.Failure(ownerResult.Error);
        }

        int ownerUserId = ownerResult.Value;

        if (actor.UserId != ownerUserId)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A gestão da equipa está reservada " +
                    "ao proprietário do website."
                )
            );
        }

        // ==========================================
        // 4. VALIDAR CONTACTOS
        // ==========================================

        var contactResult = ContactInfo.Create(
            command.Email,
            command.PhoneNumber
        );

        if (!contactResult.IsSuccessful)
        {
            return Result.Failure(contactResult.Error);
        }

        string email = contactResult.Value!.Email;

        // ==========================================
        // 5. VERIFICAR CONTA EXISTENTE
        // ==========================================

        var existingUserResult = await _unitOfWork.Users
            .ExistsByEmailAsync(email);

        if (!existingUserResult.IsSuccessful)
        {
            return Result.Failure(
                existingUserResult.Error
            );
        }

        if (existingUserResult.Value)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Business.InvalidOperation,
                    "Já existe um utilizador com este email."
                )
            );
        }

        // ==========================================
        // 6. VERIFICAR CONVITE PENDENTE
        // ==========================================

        DateTime nowUtc = DateTime.UtcNow;

        var pendingResult =
            await _unitOfWork.ConsultantInvitations
                .ExistsPendingByEmailAsync(
                    email,
                    nowUtc,
                    cancellationToken
                );

        if (!pendingResult.IsSuccessful)
        {
            return Result.Failure(
                pendingResult.Error
            );
        }

        if (pendingResult.Value)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Business.InvalidOperation,
                    "Já existe um convite pendente " +
                    "para este endereço de email."
                )
            );
        }

        // ==========================================
        // 7. GERAR TOKEN CRIPTOGRAFICAMENTE SEGURO
        // ==========================================

        byte[] tokenBytes =
            RandomNumberGenerator.GetBytes(32);

        string token =
            Convert.ToHexString(tokenBytes);

        byte[] hashBytes =
            SHA256.HashData(
                Encoding.UTF8.GetBytes(token)
            );

        string tokenHash =
            Convert.ToHexString(hashBytes);

        DateTime expiresAtUtc =
            nowUtc.Add(InvitationLifetime);

        // ==========================================
        // 8. PROTEGER TOKEN PARA A OUTBOX
        // ==========================================

        string protectedToken =
            _tokenProtector.Protect(token);

        // ==========================================
        // 9. CRIAR ENTIDADE CONSULTANT INVITATION
        // ==========================================

        var invitationResult =
            ConsultantInvitation.Create(
                ownerUserId,
                command.FullName,
                email,
                command.PhoneNumber,
                tokenHash,
                nowUtc,
                expiresAtUtc
            );

        if (!invitationResult.IsSuccessful)
        {
            return Result.Failure(
                invitationResult.Error
            );
        }

        var invitation = invitationResult.Value!;

        // ==========================================
        // 10. CRIAR ENTIDADE OUTBOX
        // ==========================================

        var outboxResult =
            InvitationOutboxMessage.Create(
                tokenHash,
                email,
                invitation.FullName,
                protectedToken,
                nowUtc
            );

        if (!outboxResult.IsSuccessful)
        {
            return Result.Failure(
                outboxResult.Error
            );
        }

        var outboxMessage = outboxResult.Value!;

        // ==========================================
        // 11. GUARDAR NUMA ÚNICA TRANSAÇÃO
        // ==========================================

        var transactionResult =
            await ExecuteInTransactionAsync(
                async () =>
                {
                    cancellationToken
                        .ThrowIfCancellationRequested();

                    // Guardar o convite.
                    var addInvitationResult =
                        await _unitOfWork
                            .ConsultantInvitations
                            .AddAsync(
                                invitation,
                                cancellationToken
                            );

                    if (!addInvitationResult.IsSuccessful)
                    {
                        return Result<
                            ConsultantInvitation>.Failure(
                                addInvitationResult.Error
                            );
                    }

                    // Guardar a mensagem de envio.
                    var addOutboxResult =
                        await _unitOfWork
                            .InvitationOutbox
                            .AddAsync(outboxMessage);

                    if (!addOutboxResult.IsSuccessful)
                    {
                        return Result<ConsultantInvitation>.Failure(
                            addOutboxResult.Error
                        );
                    }

                    return Result<
                        ConsultantInvitation>.Success(
                            invitation
                        );
                },
                "Não foi possível registar " +
                "o convite do consultor."
            );

        if (!transactionResult.IsSuccessful)
        {
            return Result.Failure(
                transactionResult.Error
            );
        }

        // ==========================================
        // 12. RESULTADO
        // ==========================================

        // Nunca devolvemos o token original
        // à API ou ao Frontend.

        return Result.Success();
    }
}