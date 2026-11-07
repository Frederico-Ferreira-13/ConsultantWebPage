using System;
using System.Collections.Generic;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar as categorias
/// utilizadas na organização dos conteúdos imobiliários.
///
/// Cada categoria pertence a um tipo de categoria
/// e pode estar associada a uma categoria principal.
///
/// Esta estrutura permite criar hierarquias
/// de categorias e subcategorias.
///
/// Centralizei as validações para garantir que
/// os dados são consistentes na criação e atualização.
/// </summary>
public class Category : Entity
{
    private const int MaxNameLength = 100;

    public string Name { get; private set; } = string.Empty;

    public int CategoryTypeId { get; private set; }
    public int? ParentCategoryId { get; private set; }

    public virtual CategoryType? CategoryType { get; private set; }
    public virtual Category? ParentCategory { get; private set; }
    public virtual ICollection<Category> SubCategories { get; private set; } = new List<Category>();

    private Category() { }

    private Category(string name, int categoryTypeId, int? parentCategoryId)
    {
        Name = name;
        CategoryTypeId = categoryTypeId;
        ParentCategoryId = parentCategoryId;
    }

    public static Result<Category> Create(string name, int categoryTypeId, int? parentCategoryId = null)
    {
        string normalizedName = name?.Trim() ?? string.Empty;

        Error? validationError = Validate(
            normalizedName,
            categoryTypeId,
            parentCategoryId
        );

        if (validationError is not null)
        {
            return Result<Category>.Failure(validationError.Value);
        }

        var category = new Category(
            normalizedName,
            categoryTypeId,
            parentCategoryId
        );

        return Result<Category>.Success(category);
    }

    public Result Update(string name, int categoryTypeId, int? parentCategoryId = null)
    {
        string normalizedName = name?.Trim() ?? string.Empty;

        Error? validationError = Validate(
            normalizedName,
            categoryTypeId,
            parentCategoryId,
            Id
        );

        if (validationError is not null)
        {
            return Result.Failure(validationError.Value);
        }

        Name = normalizedName;
        CategoryTypeId = categoryTypeId;
        ParentCategoryId = parentCategoryId;

        return Result.Success();
    }

    private static Error? Validate(string name, int categoryTypeId, int? parentCategoryId,
        int? currentCategoryId = null)
    {
        // Valido o nome da categoria.
        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome da categoria é obrigatório."
            );
        }

        if (name.Length > MaxNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome da categoria não pode exceder {MaxNameLength} caracteres."
            );
        }

        // Valido o identificador do tipo.
        if (categoryTypeId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do tipo de categoria é inválido."
            );
        }

        // Valido o identificador da categoria principal,
        // quando foi indicado.
        if (parentCategoryId.HasValue &&
            parentCategoryId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da categoria principal é inválido."
            );
        }

        // Impede que uma categoria existente
        // seja definida como pai de si própria.
        if (currentCategoryId.HasValue &&
            currentCategoryId.Value > 0 &&
            parentCategoryId == currentCategoryId.Value)
        {
            return Error.Validation(
                ErrorCodes.Business.RuleViolation,
                "Uma categoria não pode ser pai de si própria."
            );
        }

        // Se não existir erro, os dados são válidos
        // segundo as regras locais da entidade.
        return null;
    }
}
