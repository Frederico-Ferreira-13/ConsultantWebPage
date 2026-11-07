using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Testimonials.DTOs;
using ConsultantWebPage.Application.UseCases.Testimonials.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Testimonials.Queries.GetApprovedTestimonials;

public sealed class GetApprovedTestimonialsQueryHandler
    : IQueryHandler<
        GetApprovedTestimonialsQuery,
        Result<IReadOnlyList<TestimonialResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetApprovedTestimonialsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<TestimonialResponseDto>>>
        HandleAsync(
            GetApprovedTestimonialsQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _unitOfWork.Testimonials
            .GetVisibleByConsultantIdAsync(query.ConsultantId);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<TestimonialResponseDto>>
                .Failure(result.Error);
        }

        return Result<IReadOnlyList<TestimonialResponseDto>>
            .Success(result.Value!.ToResponseDtos());
    }
}
