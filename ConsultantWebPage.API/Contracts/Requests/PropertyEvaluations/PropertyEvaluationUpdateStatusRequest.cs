using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.PropertyEvaluations;

public record PropertyEvaluationUpdateStatusRequest(string NewStatus);
