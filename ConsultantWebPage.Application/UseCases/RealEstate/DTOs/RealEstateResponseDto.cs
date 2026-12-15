using System;

namespace ConsultantWebPage.Application.UseCases.RealEstate.DTOs;

public sealed record RealEstateResponseDto(
    int RealEstateId,
    int ConsultantId,
    int RealEstateTypeId,
    int CityId,
    string Title,
    string? Description,
    string? ThumbnailUrl,
    decimal Price,
    string Currency,
    string Status,
    bool IsFeatured,
    DateTime CreatedAt,
    string? ExternalReferenceId = null,
    string? ExternalSourceUrl = null
);
    