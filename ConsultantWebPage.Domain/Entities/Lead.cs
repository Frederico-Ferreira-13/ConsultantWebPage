using System;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os contactos
/// comerciais recebidos através da aplicação.
///
/// Uma Lead pode estar associada a um imóvel
/// e pode ser atribuída a um consultor imobiliário.
///
/// O objetivo é guardar os dados do potencial cliente
/// e controlar o acompanhamento do contacto,
/// incluindo a atribuição e alteração do seu estado.
/// </summary>
public class Lead : Entity
{
    private const int MaxClientNameLength = 255;

    public int LeadId => Id;

    public int? RealEstateId { get; private set; }
    public int? ConsultantId { get; private set; }

    public string ClientName { get; private set; } = string.Empty;

    public ContactInfo Contact { get; private set; } = null!;

    public string Message { get; private set; } = string.Empty;

    public string StatusValue { get; private set; } =
        LeadStatus.New.Value;

    public LeadStatus Status
    {
        get
        {
            var result = LeadStatus.FromString(StatusValue);

            if (result.IsFailure)
            {
                throw new InvalidOperationException(
                    $"A Lead contém um estado inválido: '{StatusValue}'."
                );
            }

            return result.Value!;
        }
    }


    public DateTime CreatedAt { get; private set; }

    public virtual RealEstate? RealEstate { get; private set; }

    private Lead() { }

   private Lead(int? realEstateId, int? consultantId, string clientName, ContactInfo contact, string message)
    {
        RealEstateId = realEstateId;
        ConsultantId = consultantId;
        ClientName = clientName;
        Contact = contact;
        Message = message;

        StatusValue = LeadStatus.New.Value;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Lead> Create(int? realEstateId, int? consultantId, string clientName, ContactInfo contact, string message)
    {
        if (realEstateId.HasValue &&
            realEstateId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        if (consultantId.HasValue &&
            consultantId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        string normalizedName =
            clientName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome do cliente é obrigatório."
            );
        }

        if (normalizedName.Length > MaxClientNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome do cliente não pode exceder {MaxClientNameLength} caracteres."
            );
        }

        if (contact is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "A informação de contacto é obrigatória."
            );
        }

        string normalizedMessage =
            message?.Trim() ?? string.Empty;

        var lead = new Lead(
            realEstateId,
            consultantId,
            normalizedName,
            contact,
            normalizedMessage
        );

        return Result<Lead>.Success(lead);
    }

    public Result AssignToConsultant(int consultantId)
    {
        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        if (ConsultantId == consultantId)
        {
            return Result.Success();
        }

        ConsultantId = consultantId;

        return Result.Success();
    }

    public Result UpdateStatus(LeadStatus newStatus)
    {
        if (newStatus is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado da Lead é inválido."
            );
        }

        LeadStatus currentStatus = Status;

        if (currentStatus.Equals(newStatus))
        {
            return Result.Success();
        }

        StatusValue = newStatus.Value;

        return Result.Success();
    }

    public Result Close()
    {
        if (Status.Equals(LeadStatus.Closed))
        {
            return Error.Conflict(
                ErrorCodes.Business.InvalidOperation,
                "A Lead já está fechada."
            );
        }

        return UpdateStatus(LeadStatus.Closed);
    }
}
