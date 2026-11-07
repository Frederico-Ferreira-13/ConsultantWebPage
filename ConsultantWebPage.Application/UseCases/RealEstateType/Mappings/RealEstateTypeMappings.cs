using TypeEntity = ConsultantWebPage.Domain.Entities.RealEstateType;
using ConsultantWebPage.Application.UseCases.RealEstateType.DTOs;

namespace ConsultantWebPage.Application.UseCases.RealEstateType.Mappings;

/// <summary>
/// Criei estes métodos para converter tipos de imóveis
/// em DTOs, sem expor as entidades do Domain.
/// </summary>
public static class RealEstateTypeMappings
{
    public static RealEstateTypeResponseDto ToResponseDto(
        this TypeEntity type)
    {
        ArgumentNullException.ThrowIfNull(type);

        return new RealEstateTypeResponseDto(
            type.RealEstateTypeId,
            type.TypeName);
    }

    public static IReadOnlyList<RealEstateTypeResponseDto>
        ToResponseDtos(IEnumerable<TypeEntity> types)
    {
        ArgumentNullException.ThrowIfNull(types);

        return types
            .Select(type => type.ToResponseDto())
            .ToList();
    }
}
