using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Testimonials.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using TestimonialEntity = ConsultantWebPage.Domain.Entities.Testimonials;

namespace ConsultantWebPage.Application.UseCases.Testimonials.Commands.SubmitTestimonial;

public sealed class SubmitTestimonialCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<SubmitTestimonialCommand, Result>
{
    public SubmitTestimonialCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    public async Task<Result> HandleAsync(
        SubmitTestimonialCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        // Confirmo que o destinatário é um consultor válido.
        var consultantResult =
            await TestimonialAccess.ValidateConsultantAsync(
                _unitOfWork,
                command.ConsultantId);

        if (!consultantResult.IsSuccessful)
            return Result.Failure(consultantResult.Error);

        // Utilizo a factory do Domain para validar
        // nome, texto e classificação.
        var createResult = TestimonialEntity.Create(
            command.ConsultantId,
            command.ClientName,
            command.TestimonialText,
            command.Rating,
            isVisible: false);

        if (!createResult.IsSuccessful)
            return Result.Failure(createResult.Error);

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult = await _unitOfWork.Testimonials
                    .AddAsync(createResult.Value!);

                if (!addResult.IsSuccessful)
                    return Result.Failure(addResult.Error);

                return Result.Success(
                    "Testemunho submetido com sucesso " +
                    "e aguarda moderação.");
            },
            "Erro ao submeter o testemunho.");
    }
}
