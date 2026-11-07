using System;
using ConsultantWebPage.Application.UseCases.CategoryType.DTOs;
using CategoryTypeEntity = ConsultantWebPage.Domain.Entities.CategoryType;

namespace ConsultantWebPage.Application.UseCases.CategoryType.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão da entidade CategoryType
/// para os DTOs da Application.
///
/// Utilizo métodos de extensão
/// para manter o mapeamento simples
/// e sem bibliotecas externas.
///
/// Defini um alias para a entidade
/// para evitar conflitos com o namespace
/// CategoryType dos casos de utilização.
/// </summary>
public static class CategoryTypeMappings
{
    /// <summary>
    /// Defini este método para converter
    /// a entidade num DTO de resposta.
///
/// Utilizo o Id e o Name da entidade,
/// que correspondem aos campos históricos
/// CategoryTypeId e TypeName.
/// </summary>
    public static CategoryTypeResponseDto ToResponseDto(
        this CategoryTypeEntity categoryType)
    {
        ArgumentNullException.ThrowIfNull(categoryType);

        return new CategoryTypeResponseDto(
            CategoryTypeId: categoryType.Id,
            TypeName: categoryType.Name
        );
    }
}
