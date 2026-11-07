namespace ConsultantWebPage.Application.UseCases.RealEstateType.Commands.UpdateRealEstateType;

public sealed record UpdateRealEstateTypeCommand(
    int RealEstateTypeId,
    string TypeName
);
