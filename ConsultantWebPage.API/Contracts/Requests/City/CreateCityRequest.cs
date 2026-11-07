using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.City;

public sealed record CreateCityRequest(
    string CityName,
    string DistrictName
);
