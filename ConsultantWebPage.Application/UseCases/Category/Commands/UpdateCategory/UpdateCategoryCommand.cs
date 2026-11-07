namespace ConsultantWebPage.Application.UseCases.Category.Commands.UpdateCategory;

/// <summary>
/// Criei este comando para transportar
/// os dados necessários à atualização
/// de uma categoria existente.
/// </summary>
public record UpdateCategoryCommand(
    int CategoryId,
    string CategoryName,
    int CategoryTypeId,
    int? ParentCategoryId
);
