namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.SetMainImage;

public sealed record SetMainImageCommand(
    int RealEstateId,
    int MediaId
);
