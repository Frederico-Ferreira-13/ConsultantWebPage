namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;

public sealed record RealEstateMediaResponseDto(
    int MediaId,
    int RealEstateId,
    string MediaUrl,
    string MediaType,
    bool IsMain
);
