
using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Representa uma solicitação de visita a um imóvel.
///
/// O cliente indica a data pretendida.
/// A visita permanece pendente até ser
/// confirmada ou rejeitada pelo consultor.
/// </summary>
public class PropertyVisit : Entity
{
    private const string PendingStatus = "Pending";
    private const string ConfirmedStatus = "Confirmed";
    private const string RejectedStatus = "Rejected";
    private const string CancelledStatus = "Cancelled";

    // Reutiliza o Id da classe base Entity.
    public int PropertyVisitId => Id;

    public int RealEstateId { get; private set; }

    public int UserId { get; private set; }

    public DateTime PreferredDate { get; private set; }

    public string Status { get; private set; } = PendingStatus;

    public DateTime CreatedAt { get; private set; }

    // Construtor necessário para materialização pelo EF Core.
    private PropertyVisit()
    {
    }

    private PropertyVisit(
        int realEstateId,
        int userId,
        DateTime preferredDateUtc)
    {
        RealEstateId = realEstateId;
        UserId = userId;
        PreferredDate = preferredDateUtc;

        Status = PendingStatus;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cria uma solicitação de visita.
    ///
    /// Centraliza as validações e devolve
    /// um Result em vez de lançar exceções
    /// para entradas inválidas.
    /// </summary>
    public static Result<PropertyVisit> Create(
        int realEstateId,
        int userId,
        DateTime preferredDate)
    {
        if (realEstateId <= 0)
        {
            return Result<PropertyVisit>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        if (userId <= 0)
        {
            return Result<PropertyVisit>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        // Uma data sem indicação de fuso horário
        // não permite uma conversão segura para UTC.
        if (preferredDate.Kind == DateTimeKind.Unspecified)
        {
            return Result<PropertyVisit>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A data da visita deve indicar o fuso horário."));
        }

        DateTime preferredDateUtc =
            preferredDate.ToUniversalTime();

        if (preferredDateUtc <= DateTime.UtcNow)
        {
            return Result<PropertyVisit>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A data da visita deve ser futura."));
        }

        var visit = new PropertyVisit(
            realEstateId,
            userId,
            preferredDateUtc);

        return Result<PropertyVisit>.Success(visit);
    }

    /// <summary>
    /// Confirma uma visita pendente.
    /// </summary>
    public Result Confirm()
    {
        if (Status != PendingStatus)
        {
            return Error.BusinessRuleViolation(
                ErrorCodes.Business.InvalidOperation,
                "Apenas visitas pendentes podem ser confirmadas.");
        }

        if (PreferredDate <= DateTime.UtcNow)
        {
            return Error.BusinessRuleViolation(
                ErrorCodes.Business.RuleViolation,
                "Não é possível confirmar uma visita com data ultrapassada.");
        }

        Status = ConfirmedStatus;

        return Result.Success(
            "Visita confirmada com sucesso.");
    }

    /// <summary>
    /// Rejeita uma solicitação pendente.
    /// </summary>
    public Result Reject()
    {
        if (Status != PendingStatus)
        {
            return Error.BusinessRuleViolation(
                ErrorCodes.Business.InvalidOperation,
                "Apenas visitas pendentes podem ser rejeitadas.");
        }

        Status = RejectedStatus;

        return Result.Success(
            "Solicitação de visita rejeitada.");
    }

    /// <summary>
    /// Cancela uma solicitação pendente
    /// ou uma visita já confirmada.
    /// </summary>
    public Result Cancel()
    {
        if (Status != PendingStatus &&
            Status != ConfirmedStatus)
        {
            return Error.BusinessRuleViolation(
                ErrorCodes.Business.InvalidOperation,
                "Esta visita já não pode ser cancelada.");
        }

        Status = CancelledStatus;

        return Result.Success(
            "Visita cancelada com sucesso.");
    }

    public bool IsPending()
    {
        return Status == PendingStatus;
    }

    public bool IsConfirmed()
    {
        return Status == ConfirmedStatus;
    }
}