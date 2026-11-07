using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public record SubmitTestimonialRequest(
    int ConsultantId,
    string ClientName,
    string TestimonialText,
    int Rating
);
