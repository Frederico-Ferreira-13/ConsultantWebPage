using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Commands.CreateLead;

/// <summary>
/// Criei este handler para registar
/// os pedidos de contacto recebidos
/// através da plataforma.
///
/// Valido os dados de contacto,
/// a existência do imóvel e o consultor
/// que deverá receber a lead.
///
/// Evito submissões repetidas do mesmo
/// email para o mesmo imóvel
/// dentro de um intervalo definido.
/// </summary>
public class CreateLeadCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<CreateLeadCommand, Result>
{
    // Defini provisoriamente 15 minutos.
    // Esta duração deverá ser confirmada
    // como regra de negócio da plataforma.
    private static readonly TimeSpan RecentLeadWindow =
        TimeSpan.FromMinutes(15);

    public CreateLeadCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    public async Task<Result> HandleAsync(
        CreateLeadCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if ((command.RealEstateId.HasValue &&
             command.RealEstateId.Value <= 0) ||
            (command.ConsultantId.HasValue &&
             command.ConsultantId.Value <= 0))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel ou do consultor é inválido."));
        }

        // Valido e normalizo os dados de contacto
        // através do Value Object do Domain.
        var contactResult = ContactInfo.Create(
            command.Email,
            command.Phone);

        if (!contactResult.IsSuccessful)
            return Result.Failure(contactResult.Error);

        int? consultantId = command.ConsultantId;

        if (command.RealEstateId.HasValue)
        {
            var propertyResult = await _unitOfWork.RealEstates
                .GetByIdAsync(command.RealEstateId.Value);

            if (!propertyResult.IsSuccessful)
                return Result.Failure(propertyResult.Error);

            var property = propertyResult.Value!;

            if (!property.GetIsActive())
            {
                return Result.Failure(
                    Error.NotFound(
                        ErrorCodes.Common.NotFound,
                        "O imóvel não está disponível."));
            }

            // Não permito atribuir o contacto
            // a um consultor diferente daquele
            // que está associado ao imóvel.
            if (consultantId.HasValue &&
                consultantId.Value != property.ConsultantId)
            {
                return Result.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O consultor indicado não corresponde " +
                        "ao responsável pelo imóvel."));
            }

            consultantId = property.ConsultantId;
        }

        if (consultantId.HasValue)
        {
            var consultantResult = await _unitOfWork.Users
                .GetByIdAsync(consultantId.Value);

            if (!consultantResult.IsSuccessful)
                return Result.Failure(consultantResult.Error);

            var consultant = consultantResult.Value!;

            if (!consultant.IsActive ||
                consultant.IsDeleted ||
                !consultant.IsApproved)
            {
                return Result.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O consultor indicado não está disponível."));
            }

            var roleResult = await _unitOfWork.UsersRole
                .GetByIdAsync(consultant.UsersRoleId);

            if (!roleResult.IsSuccessful)
                return Result.Failure(roleResult.Error);

            if (!string.Equals(
                roleResult.Value!.RoleName,
                AppRoles.Consultant,
                StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O destinatário indicado não é um consultor."));
            }
        }

        // Crio a entidade recorrendo às regras
        // da camada Domain.
        var leadResult = Lead.Create(
            command.RealEstateId,
            consultantId,
            command.ClientName,
            contactResult.Value!,
            command.Message);

        if (!leadResult.IsSuccessful)
            return Result.Failure(leadResult.Error);

        // Verifico se o mesmo email submeteu
        // recentemente outro pedido
        // para o mesmo imóvel.
        DateTime sinceUtc =
            DateTime.UtcNow.Subtract(RecentLeadWindow);

        var recentResult =
            await _unitOfWork.Leads.HasRecentByEmailAsync(
                contactResult.Value!.Email,
                command.RealEstateId,
                sinceUtc);

        if (!recentResult.IsSuccessful)
            return Result.Failure(recentResult.Error);

        if (recentResult.Value is true)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Common.Conflict,
                    "Já foi recebido recentemente um pedido " +
                    "de contacto com este email."));
        }

        Lead lead = leadResult.Value!;

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult =
                    await _unitOfWork.Leads.AddAsync(lead);

                if (!addResult.IsSuccessful)
                    return Result.Failure(addResult.Error);

                // Não devolvo os dados pessoais
                // numa resposta de criação pública.
                return Result.Success(
                    "Pedido de contacto registado com sucesso.");
            },
            "Erro ao registar o pedido de contacto.");
    }
}
