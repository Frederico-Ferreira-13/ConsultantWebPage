namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.IsPropertyInCategory;

public sealed record IsPropertyInCategoryQuery(
    int RealEstateId,
    int CategoryId
);
