namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.DTOs;

public sealed record PropertyCategoryDto(
    int CategoryId,
    string Name,
    int CategoryTypeId,
    int? ParentCategoryId
);
