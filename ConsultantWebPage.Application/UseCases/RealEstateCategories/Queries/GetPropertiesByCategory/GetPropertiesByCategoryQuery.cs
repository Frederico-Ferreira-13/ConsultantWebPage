namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.GetPropertiesByCategory;

public sealed record GetPropertiesByCategoryQuery(
    int ConsultantId,
    int CategoryId
);
