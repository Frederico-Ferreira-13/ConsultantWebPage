using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.DTOs;
using ConsultantWebPage.Domain.Entities;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Mappings;

/// <summary>
/// Criei esta classe para converter
/// associações entre imóveis e categorias
/// em DTOs da Application.
///
/// Utilizo os dados da entidade Category
/// que já são carregados pelo repositório.
/// </summary>
public static class RealEstateCategoryMappings
{
    /// <summary>
    /// Defini este método para converter
    /// uma categoria num DTO de resposta.
    /// </summary>
    public static PropertyCategoryDto ToPropertyCategoryDto(
        this CategoryEntity category)
    {
        ArgumentNullException.ThrowIfNull(category);

        return new PropertyCategoryDto(
            CategoryId: category.Id,
            Name: category.Name,
            CategoryTypeId: category.CategoryTypeId,
            ParentCategoryId: category.ParentCategoryId
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de associações
    /// numa lista de categorias.
    /// </summary>
    public static IReadOnlyList<PropertyCategoryDto>
        ToPropertyCategoryDtos(
            this IEnumerable<RealEstateCategory> associations)
    {
        ArgumentNullException.ThrowIfNull(associations);

        return associations
            .Where(association => association.Category is not null)
            .Select(association =>
                association.Category!.ToPropertyCategoryDto())
            .ToList();
    }
}
