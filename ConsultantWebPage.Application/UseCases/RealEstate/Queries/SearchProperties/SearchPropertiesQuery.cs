namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.SearchProperties;

public sealed record SearchPropertiesQuery(
    int ConsultantId,
    string? SearchTerm = null,
    int? CityId = null,
    int? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int? Rooms = null,
    int Page = 1,
    int PageSize = 20
);
