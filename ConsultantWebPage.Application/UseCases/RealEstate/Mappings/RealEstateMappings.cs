using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using RealEstateEntity = ConsultantWebPage.Domain.Entities.RealEstate;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão das entidades RealEstate
/// para DTOs da Application.
///
/// Separei os dados públicos
/// dos dados de gestão para evitar
/// a exposição de informações
/// que não são necessárias no website.
/// </summary>
public static class RealEstateMappings
{
    /// <summary>
    /// Defini este método para converter
    /// um imóvel num DTO público.
/// </summary>
    public static RealEstateResponseDto ToResponseDto(
        this RealEstateEntity property)
    {
        ArgumentNullException.ThrowIfNull(property);

        return new RealEstateResponseDto(
            RealEstateId: property.RealEstateId,
            ConsultantId: property.ConsultantId,
            RealEstateTypeId: property.RealEstateTypeId,
            CityId: property.CityId,
            Title: property.Title,
            Description: property.Description,
            ThumbnailUrl: property.ThumbnailUrl,
            Price: property.Price.Amount,
            Currency: property.Price.Currency,
            Status: property.Status,
            IsFeatured: property.IsFeatured,
            CreatedAt: property.CreatedAt
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// a entidade nos dados necessários
    /// à gestão e edição do imóvel.
/// </summary>
    public static RealEstateManagementDto ToManagementDto(
        this RealEstateEntity property)
    {
        ArgumentNullException.ThrowIfNull(property);

        return new RealEstateManagementDto(
            RealEstateId: property.RealEstateId,
            ConsultantId: property.ConsultantId,
            RealEstateTypeId: property.RealEstateTypeId,
            CityId: property.CityId,
            Title: property.Title,
            Description: property.Description,
            ThumbnailUrl: property.ThumbnailUrl,
            ExternalSourceUrl: property.ExternalSourceUrl,
            ExternalReferenceId: property.ExternalReferenceId,
            Price: property.Price.Amount,
            Currency: property.Price.Currency,
            Address: new RealEstateAddressDto(
                property.Address.Street,
                property.Address.Number,
                property.Address.City,
                property.Address.PostalCode,
                property.Address.Country,
                property.Address.Complement
            ),
            Status: property.Status,
            IsFeatured: property.IsFeatured,
            CreatedAt: property.CreatedAt,
            LastCheckDate: property.LastCheckDate
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de imóveis
    /// numa coleção de DTOs públicos.
    /// </summary>
    public static IReadOnlyList<RealEstateResponseDto> ToResponseDtos(
        this IEnumerable<RealEstateEntity> properties)
    {
        ArgumentNullException.ThrowIfNull(properties);

        return properties
            .Select(property => property.ToResponseDto())
            .ToList();
    }
}
