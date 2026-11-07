using System;

namespace ConsultantWebPage.Application.UseCases.RealEstate.DTOs;

public sealed record RealEstateManagementDto(
    int RealEstateId,
    int ConsultantId,
    int RealEstateTypeId,
    int CityId,
    string Title,
    string? Description,
    string? ThumbnailUrl,
    string? ExternalSourceUrl,
    string? ExternalReferenceId,
    decimal Price,
    string Currency,
    RealEstateAddressDto Address,
    string Status,
    bool IsFeatured,
    DateTime CreatedAt,
    DateTime LastCheckDate
);
