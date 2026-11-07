namespace ConsultantWebPage.Application.UseCases.Testimonials.DTOs;

public sealed record TestimonialResponseDto(
    int TestimonialId,
    int ConsultantId,
    string ClientName,
    string TestimonialText,
    int Rating,
    bool IsVisible,
    DateTime CreatedAt
);
