namespace ConsultantWebPage.Application.UseCases.Testimonials.Commands.UpdateVisibility;

public sealed record UpdateVisibilityCommand(
    int TestimonialId,
    bool IsVisible
);
