namespace ConsultantWebPage.Application.UseCases.Category.Commands.CreateCategory;

public record CreateCategoryCommand(
    string CategoryName,
    int CategoryTypeId,
    int? ParentCategoryId
);
