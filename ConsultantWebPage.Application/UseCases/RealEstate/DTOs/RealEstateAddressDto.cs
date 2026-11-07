namespace ConsultantWebPage.Application.UseCases.RealEstate.DTOs;

public sealed record RealEstateAddressDto(
    string Street,
    string Number,
    string City,
    string PostalCode,
    string Country,
    string? Complement
);
