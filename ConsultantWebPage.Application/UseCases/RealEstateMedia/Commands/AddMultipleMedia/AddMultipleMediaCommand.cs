using ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.AddMultipleMedia;

public sealed record AddMultipleMediaCommand(
    int RealEstateId,
    IReadOnlyList<RealEstateMediaInput>? Items
);
