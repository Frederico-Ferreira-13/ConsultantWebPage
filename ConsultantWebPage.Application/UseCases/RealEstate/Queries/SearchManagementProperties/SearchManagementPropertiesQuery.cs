namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.SearchManagementProperties;

/// <summary>
/// Representa uma pesquisa de imóveis para
/// a área de gestão da plataforma.
///
/// Permite consultar imóveis de todos os
/// estados, incluindo os inativos.
///
/// O identificador do utilizador não é
/// recebido do Frontend por motivos de segurança.
/// É obtido através da sessão autenticada.
/// </summary>
public sealed record SearchManagementPropertiesQuery(
    string? SearchTerm = null,
    int? CityId = null,
    string? Status = null,
    int Page = 1,
    int PageSize = 20
);
