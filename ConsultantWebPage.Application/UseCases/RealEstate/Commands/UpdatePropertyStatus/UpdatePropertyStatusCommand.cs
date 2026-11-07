namespace ConsultantWebPage.Application.UseCases.RealEstate.Commands.UpdatePropertyStatus;

public sealed record UpdatePropertyStatusCommand(
    int RealEstateId,
    bool IsActive
);
