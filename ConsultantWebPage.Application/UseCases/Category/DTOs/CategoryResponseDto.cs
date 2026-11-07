
using System.Collections.Generic;

namespace ConsultantWebPage.Application.UseCases.Category.DTOs;

/// <summary>
/// Criei este DTO para representar
/// os dados de uma categoria nas respostas
/// da Application.
///
/// Utilizo este objeto para evitar
/// devolver diretamente a entidade Category
/// do Domain através da API.
///
/// Incluí os identificadores, o nome,
/// o tipo de categoria e a relação
/// com a categoria principal.
///
/// Acrescentei uma coleção de subcategorias
/// para permitir apresentar a hierarquia
/// dos conteúdos imobiliários.
///
/// A estrutura será limitada a um nível
/// de subcategorias no Mapping,
/// evitando referências circulares.
/// </summary>
public sealed record CategoryResponseDto(
    int CategoryId,
    string CategoryName,
    int CategoryTypeId,
    int? ParentCategoryId,
    string? CategoryTypeName,
    IReadOnlyList<CategoryResponseDto> SubCategories
);
