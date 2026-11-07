namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.AssignCategoryToProperty;

/// <summary>
/// Criei este comando para associar
/// uma categoria a um imóvel.
///
/// Utilizo os dois identificadores
/// que formam a chave composta.
/// </summary>
public sealed record AssignCategoryToPropertyCommand(
    int RealEstateId,
    int CategoryId
);
