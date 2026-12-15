using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Commands.RejectPropertyVisit;

/// <summary>
/// Rejeita uma solicitação de visita pendente.
///
/// A validação da mudança de estado
/// é efetuada pela entidade PropertyVisit.
/// </summary>
public sealed class RejectPropertyVisitCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<RejectPropertyVisitCommand, Result>
{
    public RejectPropertyVisitCommandHandler(
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    public async Task<Result> HandleAsync(
        RejectPropertyVisitCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR IDENTIFICADOR
        // ==========================================

        if (command.PropertyVisitId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da visita é inválido."));
        }

        // ==========================================
        // 2. OBTER A VISITA
        // ==========================================

        var visitResult = await _unitOfWork.PropertyVisits
            .GetByIdAsync(command.PropertyVisitId);

        if (!visitResult.IsSuccessful)
            return Result.Failure(visitResult.Error);

        var visit = visitResult.Value!;

        // ==========================================
        // 3. REJEITAR E GUARDAR
        // ==========================================

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return Task.FromResult(visit.Reject());
            },
            "Erro ao rejeitar a visita.");
    }
}