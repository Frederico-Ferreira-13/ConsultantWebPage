
using System;
using System.Linq;
using ConsultantWebPage.Application.UseCases.Category.DTOs;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.Category.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão das entidades Category
/// para os DTOs utilizados na Application.
///
/// Utilizo métodos de extensão para manter
/// os mapeamentos simples e explícitos,
/// sem dependências de bibliotecas externas.
///
/// Defini um alias para Category
/// para evitar conflitos com o namespace
/// dos casos de utilização.
///
/// Separei o mapeamento simples
/// do mapeamento com subcategorias,
/// permitindo controlar os dados devolvidos
/// e evitar referências circulares.
/// </summary>
public static class CategoryMappings
{
    /// <summary>
    /// Defini este método para converter
    /// uma categoria num DTO de resposta.
///
/// Incluo os identificadores, o nome
/// e o tipo de categoria, quando carregado.
///
/// Não incluo as subcategorias neste método,
/// devolvendo uma coleção vazia.
///
/// Desta forma, posso utilizar este mapeamento
/// nas consultas simples de categorias.
/// </summary>
    /// <param name="category">
    /// Entidade Category que pretendo converter.
    /// </param>
    /// <returns>
    /// DTO com os dados da categoria.
    /// </returns>
    public static CategoryResponseDto ToResponseDto(
        this CategoryEntity category)
    {
        ArgumentNullException.ThrowIfNull(category);

        return new CategoryResponseDto(
            CategoryId: category.Id,
            CategoryName: category.Name,
            CategoryTypeId: category.CategoryTypeId,
            ParentCategoryId: category.ParentCategoryId,
            CategoryTypeName: category.CategoryType?.Name,
            SubCategories: Array.Empty<CategoryResponseDto>()
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma categoria e as suas subcategorias
    /// diretas num DTO de resposta.
///
/// Utilizo ToResponseDto para converter
/// cada subcategoria sem voltar a carregar
/// os seus próprios descendentes.
///
/// Ordeno as subcategorias pelo nome
/// para facilitar a apresentação na interface.
///
/// Desta forma, mantenho a hierarquia
/// limitada a um nível e evito
/// referências circulares.
/// </summary>
    /// <param name="category">
    /// Categoria com as subcategorias
    /// previamente carregadas pelo repositório.
    /// </param>
    /// <returns>
    /// DTO com os dados da categoria
    /// e as suas subcategorias diretas.
    /// </returns>
    public static CategoryResponseDto ToResponseDtoWithSubs(
        this CategoryEntity category)
    {
        ArgumentNullException.ThrowIfNull(category);

        var subCategories = category.SubCategories
            .OrderBy(subCategory => subCategory.Name)
            .Select(subCategory => subCategory.ToResponseDto())
            .ToList();

        return category.ToResponseDto() with
        {
            SubCategories = subCategories
        };
    }
}
