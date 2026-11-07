using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os diferentes
/// tipos de categorias existentes na aplicação.
///
/// O objetivo é organizar as categorias utilizadas
/// na classificação dos conteúdos imobiliários.
///
/// Cada tipo de categoria pode estar associado
/// a várias categorias através de CategoryTypeId.
///
/// Centralizei as validações para garantir que
/// os nomes são válidos na criação e atualização.
/// </summary>
public class CategoryType : Entity
{
    private const int MaxNameLength = 100;

    public string Name { get; private set; } = string.Empty;

    private CategoryType() { }

    private CategoryType(string name)
    {
        Name = name;
    }

    public static Result<CategoryType> Create(string name)
    {
        string normalizedName = name?.Trim() ?? string.Empty;

        Error? validationError = Validate(normalizedName);

        if (validationError is not null)
        {
            return Result<CategoryType>.Failure(
                validationError.Value
            );
        }

        var categoryType = new CategoryType(normalizedName);

        return Result<CategoryType>.Success(categoryType);
    }

    public Result Update(string name)
    {
        string normalizedName = name?.Trim() ?? string.Empty;

        Error? validationError = Validate(normalizedName);

        if (validationError is not null)
        {
            return Result.Failure(validationError.Value);
        }

        Name = normalizedName;

        return Result.Success();
    }

    private static Error? Validate(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome do tipo de categoria é obrigatório."
            );
        }

        if (name.Length > MaxNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome do tipo de categoria não pode exceder {MaxNameLength} caracteres."
            );
        }

        return null;
    }

}
