using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Commands.AssignLead;

/// <summary>
/// Criei este handler para atribuir
/// leads aos consultores da plataforma.
///
/// Reservo a atribuição aos administradores
/// e verifico se o consultor destinatário
/// tem uma conta válida e aprovada.
/// </summary>
public class AssignLeadCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<AssignLeadCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public AssignLeadCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        AssignLeadCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.LeadId <= 0 || command.ConsultantId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores devem ser positivos."));
        }

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        if (!actorResult.Value!.IsAdministrator)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Apenas administradores podem atribuir leads."));
        }

        var consultantResult = await _unitOfWork.Users
            .GetByIdAsync(command.ConsultantId);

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
                    "O consultor não tem uma conta ativa e aprovada."));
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
                    "O utilizador indicado não é um consultor."));
        }

        var leadResult = await _unitOfWork.Leads
            .GetByIdAsync(command.LeadId);

        if (!leadResult.IsSuccessful)
            return Result.Failure(leadResult.Error);

        var lead = leadResult.Value!;

        if (lead.ConsultantId == command.ConsultantId)
        {
            return Result.Success(
                "A lead já está atribuída a este consultor.");
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var assignResult = lead.AssignToConsultant(
                    command.ConsultantId);

                if (!assignResult.IsSuccessful)
                    return Result.Failure(assignResult.Error);

                var updateResult = await _unitOfWork.Leads
                    .UpdateAsync(lead);

                if (!updateResult.IsSuccessful)
                    return Result.Failure(updateResult.Error);

                return Result.Success(
                    "Consultor atribuído com sucesso.");
            },
            "Erro ao atribuir a lead.");
    }
}
