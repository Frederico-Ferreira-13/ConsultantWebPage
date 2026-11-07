using System.Collections.Generic;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.SyncPropertyCategories;

public sealed record SyncPropertyCategoriesCommand(
    int RealEstateId,
    IEnumerable<int>? CategoryIds
);
