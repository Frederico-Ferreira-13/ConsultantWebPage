using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.Favorite;

public sealed record AddFavoriteRequest(
    int RealEstateId
);
