using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

public class LeadAssignmentHistory : Entity
{
    public int LeadAssignmentHistoryId => Id;

    public int LeadId { get; private set; }

    public int? PreviousConsultantId { get; private set; }

    public int NewConsultantId { get; private set; }

    public int AssignedByUserId { get; private set; }

    public DateTime AssignedAtUtc { get; private set; }

    private LeadAssignmentHistory()
    {
    }

    private LeadAssignmentHistory(
        int leadId,
        int? previousConsultantId,
        int newConsultantId,
        int assignedByUserId,
        DateTime assignedAtUtc)
    {
        LeadId = leadId;
        PreviousConsultantId = previousConsultantId;
        NewConsultantId = newConsultantId;
        AssignedByUserId = assignedByUserId;
        AssignedAtUtc = assignedAtUtc;
    }

    public static Result<LeadAssignmentHistory> Create(
        int leadId,
        int? previousConsultantId,
        int newConsultantId,
        int assignedByUserId)
    {
        if (leadId <= 0)
        {
            return Result<LeadAssignmentHistory>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da lead é inválido."
                )
            );
        }

        if (newConsultantId <= 0)
        {
            return Result<LeadAssignmentHistory>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O novo consultor é inválido."
                )
            );
        }

        if (assignedByUserId <= 0)
        {
            return Result<LeadAssignmentHistory>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O utilizador responsável pela atribuição é inválido."
                )
            );
        }

        if (previousConsultantId.HasValue &&
            previousConsultantId.Value <= 0)
        {
            return Result<LeadAssignmentHistory>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O consultor anterior é inválido."
                )
            );
        }

        if (previousConsultantId == newConsultantId)
        {
            return Result<LeadAssignmentHistory>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O novo responsável deve ser diferente " +
                    "do responsável anterior."
                )
            );
        }

        var history = new LeadAssignmentHistory(
            leadId,
            previousConsultantId,
            newConsultantId,
            assignedByUserId,
            DateTime.UtcNow
        );

        return Result<LeadAssignmentHistory>.Success(history);
    }
}
