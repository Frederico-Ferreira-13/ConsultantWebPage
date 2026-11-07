namespace ConsultantWebPage.Application.UseCases.RealEstate.DTOs;

public sealed record RealEstateAddressInput(
    string Street,
    string Number,
    string City,
    string PostalCode,
    string Country,
    string? Complement
);
