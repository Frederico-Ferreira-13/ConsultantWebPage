using System.Collections.Generic;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os diferentes
/// tipos de imóveis disponíveis na aplicação.
///
/// O objetivo é permitir classificar os imóveis
/// como apartamentos, moradias, terrenos ou outros tipos.
///
/// Cada tipo pode estar associado a vários imóveis.
///
/// Centralizei as validações para garantir
/// a consistência dos dados na criação e atualização.
/// </summary>
public class RealEstateType : Entity
{
    private const int MaxTypeNameLength = 100;

    public int RealEstateTypeId => Id;

    public string TypeName { get; private set; } = string.Empty;

    /// <summary>
    /// Contém os imóveis associados a este tipo.
    ///
    /// Mantive ICollection e virtual por compatibilidade
    /// com a estrutura utilizada pelo EF Core.
    ///
    /// O encapsulamento desta coleção será revisto
    /// quando analisarmos a Infrastructure.
    /// </summary>
    public virtual ICollection<RealEstate> RealEstates
    {
        get;
        private set;
    } = new List<RealEstate>();

    private RealEstateType()
    {
    }

    private RealEstateType(string typeName)
    {
        TypeName = typeName;
    }

    public static Result<RealEstateType> Create(
        string? typeName)
    {
        // Normalizo o nome antes da validação.
        string normalizedName =
            typeName?.Trim() ?? string.Empty;

        // Verifico as regras da entidade.
        Error? validationError = Validate(normalizedName);

        if (validationError is not null)
        {
            return Result<RealEstateType>.Failure(
                validationError.Value
            );
        }

        // Crio a entidade depois de validar o nome.
        var realEstateType = new RealEstateType(
            normalizedName
        );

        return Result<RealEstateType>.Success(
            realEstateType
        );
    }

    public Result Update(string? typeName)
    {
        // Normalizo o novo nome.
        string normalizedName =
            typeName?.Trim() ?? string.Empty;

        // Valido antes de modificar os dados.
        Error? validationError = Validate(normalizedName);

        if (validationError is not null)
        {
            return Result.Failure(
                validationError.Value
            );
        }

        // Evito uma alteração desnecessária.
        if (TypeName == normalizedName)
        {
            return Result.Success();
        }

        // Atualizo o nome depois de validar.
        TypeName = normalizedName;

        return Result.Success();
    }

    private static Error? Validate(string typeName)
    {
        // Verifico se foi indicado um nome.
        if (string.IsNullOrWhiteSpace(typeName))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome do tipo de imóvel é obrigatório."
            );
        }

        // Verifico o comprimento máximo permitido.
        if (typeName.Length > MaxTypeNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome do tipo de imóvel não pode exceder {MaxTypeNameLength} caracteres."
            );
        }

        // O nome respeita as regras definidas.
        return null;
    }

    public bool GetIsActive()
    {
        return true;
    }
}
