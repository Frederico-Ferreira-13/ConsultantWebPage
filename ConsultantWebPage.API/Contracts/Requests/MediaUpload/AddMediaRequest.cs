using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public record AddMediaRequest(
    int RealEstateId,
    string MediaUrl,
    string MediaType,
    bool IsMain
);
