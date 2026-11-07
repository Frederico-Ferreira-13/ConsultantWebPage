using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Testimonials.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Testimonials.Commands.UpdateVisibility;

/// <summary>
/// Criei este handler para gerir a visibilidade
/// dos testemunhos publicados na plataforma.
///
/// Apenas o consultor responsável ou
/// um administrador podem executar a operação.
/// </summary>
public sealed class UpdateVisibilityCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateVisibilityCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateVisibilityCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result> HandleAsync(
        UpdateVisibilityCommand command,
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

        if (testimonial.IsVisible == command.IsVisible)
            return Result.Success("A visibilidade já está atualizada.");

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // A entidade está acompanhada pelo EF Core.
                return Task.FromResult(
                    testimonial.UpdateVisibility(command.IsVisible));
            },
            "Erro ao alterar a visibilidade do testemunho.");
    }
}
