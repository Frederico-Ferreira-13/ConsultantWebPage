using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.RealEstate;

public record CreateRealEstateRequest(
    int RealEstateTypeId,
    int ConsultantId,
    int CityId,
    string Title,
    string? Description,
    string? ThumbnailUrl,
    string? ExternalSourceUrl,
    string? ExternalReferenceId,
    decimal Price,
    string? Currency,
    string Street,
    string Number,
    string City,
    string PostalCode,
    string Country,
    string? Complement,
    string? Status,
    bool IsFeatured
);
