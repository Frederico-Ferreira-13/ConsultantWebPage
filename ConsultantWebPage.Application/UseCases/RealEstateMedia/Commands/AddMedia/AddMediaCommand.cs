namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.AddMedia;

public sealed record AddMediaCommand(
    int RealEstateId,
    string MediaUrl,
    string MediaType,
    bool IsMain = false
);
