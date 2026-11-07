using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.PropertyEvaluations;

public record RequestEvaluationRequest(
    int ConsultantId,
    int? UserId,
    string ClientName,
    string ClientContact,
    string? PropertyType,
    string? Address,
    string? Typology,
    decimal Area,
    string? Condition,
    string? VisitPreference
);
