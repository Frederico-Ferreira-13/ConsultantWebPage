using ConsultantWebPage.Application.UseCases.Testimonials.DTOs;
using TestimonialEntity = ConsultantWebPage.Domain.Entities.Testimonials;

namespace ConsultantWebPage.Application.UseCases.Testimonials.Mappings;

public static class TestimonialMappings
{
    public static TestimonialResponseDto ToResponseDto(
        this TestimonialEntity testimonial)
    {
        ArgumentNullException.ThrowIfNull(testimonial);

        return new TestimonialResponseDto(
            testimonial.TestimonialId,
            testimonial.ConsultantId,
            testimonial.ClientName,
            testimonial.TestimonialText,
            testimonial.Rating,
            testimonial.IsVisible,
            testimonial.CreatedAt);
    }

    public static IReadOnlyList<TestimonialResponseDto>
        ToResponseDtos(
            this IEnumerable<TestimonialEntity> testimonials)
    {
        ArgumentNullException.ThrowIfNull(testimonials);

        return testimonials
            .Select(t => t.ToResponseDto())
            .ToList();
    }
}
