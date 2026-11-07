namespace ConsultantWebPage.Application.UseCases.Category.Queries.GetCategoryByName;

public record GetCategoryByNameQuery(
    string CategoryName,
    int CategoryTypeId,
    int? ParentCategoryId
);
