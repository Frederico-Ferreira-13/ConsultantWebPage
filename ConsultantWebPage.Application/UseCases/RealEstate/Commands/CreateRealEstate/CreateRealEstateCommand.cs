using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Commands.CreateRealEstate;

public sealed record CreateRealEstateCommand(
    int RealEstateTypeId,
    int CityId,
    string Title,
    string? Description,
    string? ThumbnailUrl,
    string? ExternalSourceUrl,
    string? ExternalReferenceId,
    decimal Price,
    string Currency,
    RealEstateAddressInput Address,
    bool IsFeatured = false
);
