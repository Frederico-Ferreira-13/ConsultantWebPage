namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetAllActivePropertyDetails;

public sealed record GetAllActivePropertyDetailsQuery(
    int ConsultantId,
    int Page = 1,
    int PageSize = 20
);
