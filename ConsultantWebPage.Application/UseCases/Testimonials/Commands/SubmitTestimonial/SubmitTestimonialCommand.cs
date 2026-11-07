namespace ConsultantWebPage.Application.UseCases.Testimonials.Commands.SubmitTestimonial;

public sealed record SubmitTestimonialCommand(
    int ConsultantId,
    string ClientName,
    string TestimonialText,
    int Rating
);
