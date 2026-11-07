namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.RemoveCategoryFromProperty;

public sealed record RemoveCategoryFromPropertyCommand(
    int RealEstateId,
    int CategoryId
);
