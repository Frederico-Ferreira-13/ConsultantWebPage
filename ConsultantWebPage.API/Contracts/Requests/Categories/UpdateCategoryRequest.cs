using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.Categories;

public sealed record UpdateCategoryRequest(
    string CategoryName,
    int CategoryTypeId,
    int? ParentCategoryId
);
