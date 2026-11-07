namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;

public sealed record RealEstateMediaInput(
    string MediaUrl,
    string MediaType,
    bool IsMain = false
);
