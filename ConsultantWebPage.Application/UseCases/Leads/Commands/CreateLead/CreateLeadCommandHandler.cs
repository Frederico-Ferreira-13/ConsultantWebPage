using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Enums;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Commands.CreateLead;

/// <summary>
/// Regista pedidos de contacto recebidos pelo website.
///
/// Atribui leads de imóveis ao consultor responsável
/// e leads gerais ao proprietário do website.
///
/// Cria notificações para o destinatário da lead
/// e para o proprietário, evitando duplicações.
/// </summary>
public class CreateLeadCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<CreateLeadCommand, Result>
{
    private static readonly TimeSpan RecentLeadWindow =
        TimeSpan.FromMinutes(15);

    private readonly IWebsiteOwnerResolver _websiteOwnerResolver;

    public CreateLeadCommandHandler(
        IUnitOfWork unitOfWork,
        IWebsiteOwnerResolver websiteOwnerResolver)
        : base(unitOfWork)
    {
        _websiteOwnerResolver = websiteOwnerResolver
            ?? throw new ArgumentNullException(
                nameof(websiteOwnerResolver));
    }

    public async Task<Result> HandleAsync(
        CreateLeadCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // VALIDAR IDENTIFICADORES
        // ==========================================

        if ((command.RealEstateId.HasValue &&
             command.RealEstateId.Value <= 0) ||
            (command.ConsultantId.HasValue &&
             command.ConsultantId.Value <= 0))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel ou do consultor é inválido."
                )
            );
        }

        // ==========================================
        // VALIDAR CONTACTO
        // ==========================================

        if (string.IsNullOrWhiteSpace(command.Phone))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O telefone é obrigatório para pedidos de contacto."
                )
            );
        }

        var contactResult = ContactInfo.Create(
            command.Email,
            command.Phone
        );

        if (!contactResult.IsSuccessful)
        {
            return Result.Failure(contactResult.Error);
        }

        // ==========================================
        // IDENTIFICAR O PROPRIETÁRIO
        // ==========================================

        var ownerResult =
            await _websiteOwnerResolver.ResolveOwnerUserIdAsync(
                cancellationToken
            );

        if (!ownerResult.IsSuccessful)
        {
            return Result.Failure(ownerResult.Error);
        }

        int ownerUserId = ownerResult.Value;

        // ==========================================
        // DETERMINAR O DESTINATÁRIO DA LEAD
        // ==========================================

        int consultantId;

        if (command.RealEstateId.HasValue)
        {
            var propertyResult =
                await _unitOfWork.RealEstates.GetByIdAsync(
                    command.RealEstateId.Value
                );

            if (!propertyResult.IsSuccessful)
            {
                return Result.Failure(propertyResult.Error);
            }

            var property = propertyResult.Value!;

            if (!property.GetIsActive())
            {
                return Result.Failure(
                    Error.NotFound(
                        ErrorCodes.Common.NotFound,
                        "O imóvel não está disponível."
                    )
                );
            }

            // O formulário público não pode escolher
            // um consultor diferente do responsável
            // pelo imóvel.

            if (command.ConsultantId.HasValue &&
                command.ConsultantId.Value !=
                    property.ConsultantId)
            {
                return Result.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O consultor indicado não corresponde " +
                        "ao responsável pelo imóvel."
                    )
                );
            }

            consultantId = property.ConsultantId;
        }
        else
        {
            // Contactos gerais são atribuídos
            // ao proprietário identificado no Backend.

            consultantId = ownerUserId;
        }

        // ==========================================
        // VALIDAR O CONSULTOR DESTINATÁRIO
        // ==========================================

        var consultantResult =
            await _unitOfWork.Users.GetByIdAsync(
                consultantId
            );

        if (!consultantResult.IsSuccessful)
        {
            return Result.Failure(
                consultantResult.Error
            );
        }

        var consultant = consultantResult.Value!;

        if (!consultant.IsActive ||
            consultant.IsDeleted ||
            !consultant.IsApproved)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O destinatário não possui uma conta ativa e aprovada."
                )
            );
        }

        var roleResult =
            await _unitOfWork.UsersRole.GetByIdAsync(
                consultant.UsersRoleId
            );

        if (!roleResult.IsSuccessful)
        {
            return Result.Failure(roleResult.Error);
        }

        string roleName = roleResult.Value!.RoleName;

        bool canReceiveLeads =
            string.Equals(
                roleName,
                AppRoles.Consultant,
                StringComparison.OrdinalIgnoreCase
            )
            ||
            string.Equals(
                roleName,
                AppRoles.Admin,
                StringComparison.OrdinalIgnoreCase
            );

        if (!canReceiveLeads)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O utilizador indicado não pode receber leads."
                )
            );
        }

        // ==========================================
        // CRIAR LEAD
        // ==========================================

        var leadResult = Lead.Create(
            command.RealEstateId,
            consultantId,
            command.ClientName,
            contactResult.Value!,
            command.Message
        );

        if (!leadResult.IsSuccessful)
        {
            return Result.Failure(leadResult.Error);
        }

        // ==========================================
        // VERIFICAR DUPLICADOS
        // ==========================================

        DateTime sinceUtc =
            DateTime.UtcNow.Subtract(RecentLeadWindow);

        var recentResult =
            await _unitOfWork.Leads.HasRecentByEmailAsync(
                contactResult.Value!.Email,
                command.RealEstateId,
                sinceUtc
            );

        if (!recentResult.IsSuccessful)
        {
            return Result.Failure(recentResult.Error);
        }

        if (recentResult.Value is true)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Common.Conflict,
                    "Já foi recebido recentemente um pedido " +
                    "de contacto com este email."
                )
            );
        }

        Lead lead = leadResult.Value!;

        // ==========================================
        // CRIAR NOTIFICAÇÕES
        // ==========================================

        // Primeiro preparamos as notificações.
        // Apenas serão guardadas se a criação
        // da lead e todas as operações terminarem
        // com sucesso.

        var consultantNotificationResult =
            Notification.Create(
                consultantId,
                "Nova lead recebida",
                "Recebeste um novo pedido de contacto " +
                "através do website.",
                NotificationType.LeadReceived
            );

        if (!consultantNotificationResult.IsSuccessful)
        {
            return Result.Failure(
                consultantNotificationResult.Error
            );
        }

        Notification? ownerNotification = null;

        // Quando o proprietário também é
        // o consultor, não criamos uma segunda
        // notificação para o mesmo utilizador.

        if (ownerUserId != consultantId)
        {
            var ownerNotificationResult =
                Notification.Create(
                    ownerUserId,
                    "Nova lead atribuída a um consultor",
                    $"O consultor {consultant.FullName} " +
                    "recebeu uma nova lead através do website.",
                    NotificationType.LeadReceived
                );

            if (!ownerNotificationResult.IsSuccessful)
            {
                return Result.Failure(
                    ownerNotificationResult.Error
                );
            }

            ownerNotification =
                ownerNotificationResult.Value!;
        }

        // ==========================================
        // GUARDAR NUMA ÚNICA TRANSAÇÃO
        // ==========================================

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 1. Guardar a lead.

                var addLeadResult =
                    await _unitOfWork.Leads.AddAsync(
                        lead
                    );

                if (!addLeadResult.IsSuccessful)
                {
                    return Result.Failure(
                        addLeadResult.Error
                    );
                }

                // 2. Guardar a notificação
                // do consultor destinatário.

                var addConsultantNotificationResult =
                    await _unitOfWork.Notifications.AddAsync(
                        consultantNotificationResult.Value!
                    );

                if (!addConsultantNotificationResult.IsSuccessful)
                {
                    return Result.Failure(
                        addConsultantNotificationResult.Error
                    );
                }

                // 3. Guardar a notificação
                // do proprietário, se for diferente.

                if (ownerNotification is not null)
                {
                    var addOwnerNotificationResult =
                        await _unitOfWork.Notifications.AddAsync(
                            ownerNotification
                        );

                    if (!addOwnerNotificationResult.IsSuccessful)
                    {
                        return Result.Failure(
                            addOwnerNotificationResult.Error
                        );
                    }
                }

                return Result.Success(
                    "Pedido de contacto registado com sucesso."
                );
            },
            "Erro ao registar o pedido de contacto."
        );
    }
}