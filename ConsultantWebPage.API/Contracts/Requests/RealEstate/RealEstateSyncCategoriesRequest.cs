using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.RealEstate;

public record RealEstateSyncCategoriesRequest(
    IEnumerable<int> CategoryIds
);
