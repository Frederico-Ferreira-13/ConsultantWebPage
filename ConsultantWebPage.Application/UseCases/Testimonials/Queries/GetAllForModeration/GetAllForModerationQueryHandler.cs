
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Testimonials.Common;
using ConsultantWebPage.Application.UseCases.Testimonials.DTOs;
using ConsultantWebPage.Application.UseCases.Testimonials.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Testimonials.Queries.GetAllForModeration;

/// <summary>
/// Criei este Handler para consultar
/// os testemunhos que ainda não estão visíveis.
///
/// Confirmo que o utilizador autenticado
/// é o consultor responsável ou um administrador.
///
/// Utilizo o repositório para consultar
/// os testemunhos e converto-os em DTOs
/// antes de devolver o resultado.
/// </summary>
public sealed class GetAllForModerationQueryHandler
    : IQueryHandler<
        GetAllForModerationQuery,
        Result<IReadOnlyList<TestimonialResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetAllForModerationQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<IReadOnlyList<TestimonialResponseDto>>>
        HandleAsync(
            GetAllForModerationQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.ConsultantId <= 0)
        {
            return Result<IReadOnlyList<TestimonialResponseDto>>
                .Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador do consultor é inválido."));
        }

        // Confirmo se o utilizador pode moderar
        // os testemunhos deste consultor.
        var accessResult = await TestimonialAccess.CanModerateAsync(
            _unitOfWork,
            _currentUserService,
            query.ConsultantId);

        if (!accessResult.IsSuccessful)
        {
            return Result<IReadOnlyList<TestimonialResponseDto>>
                .Failure(accessResult.Error);
        }

        // Consulto os testemunhos não visíveis.
        var result = await _unitOfWork.Testimonials
            .GetNotVisibleByConsultantIdAsync(
                query.ConsultantId);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<TestimonialResponseDto>>
                .Failure(result.Error);
        }

        // Converto as entidades em DTOs.
        var response = result.Value!.ToResponseDtos();

        return Result<IReadOnlyList<TestimonialResponseDto>>
            .Success(response);
    }
}
