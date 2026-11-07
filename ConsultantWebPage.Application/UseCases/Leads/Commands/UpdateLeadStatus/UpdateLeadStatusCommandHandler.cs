using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Commands.UpdateLeadStatus;

/// <summary>
/// Criei este handler para atualizar
/// o estado de acompanhamento das leads.
///
/// Utilizo o Value Object LeadStatus
/// para validar os estados permitidos.
///
/// Confirmo que o utilizador tem acesso
/// à lead antes de modificar os dados.
/// </summary>
public class UpdateLeadStatusCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateLeadStatusCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateLeadStatusCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        UpdateLeadStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.LeadId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da lead é inválido."));
        }

        // Converto a string recebida
        // num estado reconhecido pelo Domain.
        var statusResult = LeadStatus.FromString(
            command.NewStatus);

        if (!statusResult.IsSuccessful)
            return Result.Failure(statusResult.Error);

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        var leadResult = await _unitOfWork.Leads
            .GetByIdAsync(command.LeadId);

        if (!leadResult.IsSuccessful)
            return Result.Failure(leadResult.Error);

        var lead = leadResult.Value!;

        if (!actorResult.Value!.CanAccess(lead))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para alterar esta lead."));
        }

        if (lead.Status.Equals(statusResult.Value))
        {
            return Result.Success(
                "A lead já possui este estado.");
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var updateStatusResult = lead.UpdateStatus(
                    statusResult.Value!);

                if (!updateStatusResult.IsSuccessful)
                    return Result.Failure(updateStatusResult.Error);

                var repositoryResult = await _unitOfWork.Leads
                    .UpdateAsync(lead);

                if (!repositoryResult.IsSuccessful)
                    return Result.Failure(repositoryResult.Error);

                return Result.Success(
                    "Estado da lead atualizado com sucesso.");
            },
            "Erro ao atualizar o estado da lead.");
    }
}
