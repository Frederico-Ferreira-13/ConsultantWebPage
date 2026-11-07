using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Testimonials.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Testimonials.Commands.DeleteTestimonial;

public sealed class DeleteTestimonialCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteTestimonialCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeleteTestimonialCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result> HandleAsync(
        DeleteTestimonialCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.TestimonialId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do testemunho é inválido."));
        }

        var testimonialResult = await _unitOfWork.Testimonials
            .GetByIdAsync(command.TestimonialId);

        if (!testimonialResult.IsSuccessful)
            return Result.Failure(testimonialResult.Error);

        var testimonial = testimonialResult.Value!;

        var accessResult = await TestimonialAccess.CanModerateAsync(
            _unitOfWork,
            _currentUserService,
            testimonial.ConsultantId);

        if (!accessResult.IsSuccessful)
            return Result.Failure(accessResult.Error);

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult = await _unitOfWork.Testimonials
                    .RemoveAsync(testimonial);

                if (!removeResult.IsSuccessful)
                    return Result.Failure(removeResult.Error);

                return Result.Success(
                    "Testemunho eliminado com sucesso.");
            },
            "Erro ao eliminar o testemunho.");
    }
}
