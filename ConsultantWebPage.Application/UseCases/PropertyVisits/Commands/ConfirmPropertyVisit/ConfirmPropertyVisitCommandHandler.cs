
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Commands.ConfirmPropertyVisit;

/// <summary>
/// Confirma uma solicitação de visita pendente.
///
/// As regras de transição de estado pertencem
/// à entidade PropertyVisit no Domain.
/// </summary>
public sealed class ConfirmPropertyVisitCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<ConfirmPropertyVisitCommand, Result>
{
    public ConfirmPropertyVisitCommandHandler(
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    public async Task<Result> HandleAsync(
        ConfirmPropertyVisitCommand command,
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
        // 3. CONFIRMAR E GUARDAR
        // ==========================================

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return Task.FromResult(visit.Confirm());
            },
            "Erro ao confirmar a visita.");
    }
}