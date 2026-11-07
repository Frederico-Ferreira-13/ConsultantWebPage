using System;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os pedidos
/// de avaliação imobiliária recebidos pelos consultores.
///
/// O objetivo é guardar os dados do cliente, as
/// características do imóvel e o estado do pedido.
///
/// Cada avaliação pertence a um consultor e pode
/// estar associada a um utilizador registado.
///
/// Centralizei as validações e as alterações de estado
/// para proteger as regras de negócio da aplicação.
/// </summary>
public class PropertyEvaluations : Entity
{
    // Limites definidos para os campos da avaliação.
    private const int MaxClientNameLength = 255;
    private const int MaxClientContactLength = 255;
    private const int MaxPropertyTypeLength = 100;
    private const int MaxTypologyLength = 50;
    private const int MaxConditionLength = 100;
    private const int MaxVisitPreferenceLength = 255;

    public int EvaluationId => Id;

    public int ConsultantId { get; private set; }

    public int? UserId { get; private set; }

    public string ClientName { get; private set; } = string.Empty;

    public string ClientContact { get; private set; } = string.Empty;

    public string PropertyType { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public string Typology { get; private set; } = string.Empty;

    public decimal Area { get; private set; }

    public string Condition { get; private set; } = string.Empty;

    public string? VisitPreference { get; private set; }

    public string StatusValue { get; private set; }
        = PropertyEvaluationStatus.Pending.Value;

    /// <summary>
    /// Disponibiliza o estado através do Value Object
    /// PropertyEvaluationStatus.
    ///
    /// Não converto estados desconhecidos em Pending,
    /// porque isso esconderia dados inválidos.
    /// </summary>
    public PropertyEvaluationStatus Status
    {
        get
        {
            var result = PropertyEvaluationStatus.FromString(
                StatusValue
            );

            if (result.IsFailure)
            {
                throw new InvalidOperationException(
                    $"A avaliação contém um estado inválido: '{StatusValue}'."
                );
            }

            return result.Value!;
        }
    }

    public DateTime CreatedAt { get; private set; }

    public virtual Users? Consultant { get; private set; }

    /// <summary>
    /// Relação opcional com o utilizador
    /// que solicitou a avaliação.
    /// </summary>
    public virtual Users? Requester { get; private set; }

    private PropertyEvaluations()
    {
    }

    private PropertyEvaluations(int consultantId, string clientName, string clientContact,
        string propertyType, string address, string typology, decimal area, string condition,
        int? userId, string? visitPreference)
    {
        ConsultantId = consultantId;
        UserId = userId;

        ClientName = clientName;
        ClientContact = clientContact;

        PropertyType = propertyType;
        Address = address;
        Typology = typology;
        Area = area;
        Condition = condition;
        VisitPreference = visitPreference;

        StatusValue = PropertyEvaluationStatus.Pending.Value;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<PropertyEvaluations> Create(int consultantId, string? clientName, string? clientContact,
        string? propertyType, string? address, string? typology, decimal area, string? condition,
        int? userId = null, string? visitPreference = null)
    {
        // Normalizo os dados antes de validar.
        string normalizedName =
            clientName?.Trim() ?? string.Empty;

        string normalizedContact =
            clientContact?.Trim() ?? string.Empty;

        string normalizedPropertyType =
            propertyType?.Trim() ?? string.Empty;

        string normalizedAddress =
            address?.Trim() ?? string.Empty;

        string normalizedTypology =
            typology?.Trim() ?? string.Empty;

        string normalizedCondition =
            condition?.Trim() ?? string.Empty;

        string? normalizedVisitPreference =
            string.IsNullOrWhiteSpace(visitPreference)
                ? null
                : visitPreference.Trim();

        Error? error = Validate(
            consultantId,
            userId,
            normalizedName,
            normalizedContact,
            normalizedPropertyType,
            normalizedTypology,
            area,
            normalizedCondition,
            normalizedVisitPreference
        );

        if (error is not null)
        {
            return Result<PropertyEvaluations>.Failure(
                error.Value
            );
        }

        // Crio o pedido apenas depois
        // de confirmar que os dados são válidos.
        var evaluation = new PropertyEvaluations(
            consultantId,
            normalizedName,
            normalizedContact,
            normalizedPropertyType,
            normalizedAddress,
            normalizedTypology,
            area,
            normalizedCondition,
            userId,
            normalizedVisitPreference
        );

        return Result<PropertyEvaluations>.Success(evaluation);
    }

    public Result UpdateStatus(
        PropertyEvaluationStatus? newStatus)
    {
        if (newStatus is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado da avaliação é inválido."
            );
        }

        // Confirmo que o estado atual é válido.
        PropertyEvaluationStatus currentStatus = Status;

        if (currentStatus.Equals(newStatus))
        {
            return Result.Success();
        }

        // Atualizo apenas o estado da avaliação.
        StatusValue = newStatus.Value;

        return Result.Success();
    }

    public bool GetIsActive()
    {
        return Status.Equals(
            PropertyEvaluationStatus.Pending
        );
    }

    private static Error? Validate(int consultantId, int? userId, string clientName,
        string clientContact, string propertyType, string typology, decimal area,
        string condition, string? visitPreference)
    {
        // Valido o identificador do consultor.
        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        // O utilizador é opcional,
        // mas o seu identificador deve ser positivo.
        if (userId.HasValue && userId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do utilizador é inválido."
            );
        }

        // Valido o nome do cliente.
        if (string.IsNullOrWhiteSpace(clientName))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome do cliente é obrigatório."
            );
        }

        if (clientName.Length > MaxClientNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome do cliente não pode exceder {MaxClientNameLength} caracteres."
            );
        }

        // Valido o contacto do cliente.
        if (string.IsNullOrWhiteSpace(clientContact))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O contacto do cliente é obrigatório."
            );
        }

        if (clientContact.Length > MaxClientContactLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O contacto não pode exceder {MaxClientContactLength} caracteres."
            );
        }

        // Valido os limites dos campos opcionais.
        if (propertyType.Length > MaxPropertyTypeLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O tipo de imóvel não pode exceder {MaxPropertyTypeLength} caracteres."
            );
        }

        if (typology.Length > MaxTypologyLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"A tipologia não pode exceder {MaxTypologyLength} caracteres."
            );
        }

        // A área deve representar
        // uma superfície superior a zero.
        if (area <= 0m)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A área do imóvel deve ser superior a zero."
            );
        }

        // A base de dados atual utiliza decimal(18,2).
        // Rejeito precisão adicional para não arredondar
        // silenciosamente o valor informado pelo cliente.
        if (decimal.Round(area, 2) != area)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A área não pode ter mais de duas casas decimais."
            );
        }

        if (condition.Length > MaxConditionLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O estado de conservação não pode exceder {MaxConditionLength} caracteres."
            );
        }

        if (visitPreference is not null &&
            visitPreference.Length > MaxVisitPreferenceLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"A preferência de visita não pode exceder {MaxVisitPreferenceLength} caracteres."
            );
        }

        // Todos os valores respeitam as regras locais.
        return null;
    }
}
