using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyVisits.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Commands.RequestPropertyVisit;

/// <summary>
/// Processa uma solicitação de visita
/// a um imóvel publicado.
///
/// Identifica o utilizador autenticado,
/// valida a conta e o imóvel,
/// cria a solicitação através do Domain
/// e coordena a persistência.
/// </summary>
public sealed class RequestPropertyVisitCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          RequestPropertyVisitCommand,
          Result<PropertyVisitResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public RequestPropertyVisitCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<PropertyVisitResponseDto>> HandleAsync(
        RequestPropertyVisitCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR O IDENTIFICADOR DO IMÓVEL
        // ==========================================

        if (command.RealEstateId <= 0)
        {
            return Result<PropertyVisitResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        // ==========================================
        // 2. IDENTIFICAR O UTILIZADOR AUTENTICADO
        // ==========================================

        var identityResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful ||
            identityResult.Value <= 0)
        {
            return Result<PropertyVisitResponseDto>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão para solicitar uma visita."));
        }

        int userId = identityResult.Value;

        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 3. VALIDAR A CONTA DO UTILIZADOR
        // ==========================================

        var userResult = await _unitOfWork.Users
            .GetByIdAsync(userId);

        if (!userResult.IsSuccessful)
        {
            return Result<PropertyVisitResponseDto>.Failure(
                userResult.Error);
        }

        var user = userResult.Value!;

        if (!user.IsActive ||
            user.IsDeleted ||
            !user.IsApproved)
        {
            return Result<PropertyVisitResponseDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não está autorizada a solicitar visitas."));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 4. CONSULTAR O IMÓVEL
        // ==========================================

        var propertyResult = await _unitOfWork.RealEstates
            .GetByIdAsync(command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<PropertyVisitResponseDto>.Failure(
                propertyResult.Error);
        }

        var property = propertyResult.Value!;

        // Apenas imóveis publicados permitem visitas.
        if (!property.GetIsActive())
        {
            return Result<PropertyVisitResponseDto>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel não está disponível para visitas."));
        }

        // ==========================================
        // 5. CRIAR A SOLICITAÇÃO NO DOMAIN
        // ==========================================

        var createResult = PropertyVisit.Create(
            command.RealEstateId,
            userId,
            command.PreferredDate);

        if (!createResult.IsSuccessful)
        {
            return Result<PropertyVisitResponseDto>.Failure(
                createResult.Error);
        }

        PropertyVisit visit = createResult.Value!;

        // ==========================================
        // 6. GUARDAR ATRAVÉS DO UNIT OF WORK
        // ==========================================

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult =
                    await _unitOfWork.PropertyVisits.AddAsync(visit);

                if (!addResult.IsSuccessful)
                {
                    return Result<PropertyVisit>.Failure(
                        addResult.Error);
                }

                return Result<PropertyVisit>.Success(visit);
            },
            "Erro ao registar a solicitação de visita.");

        if (!saveResult.IsSuccessful)
        {
            return Result<PropertyVisitResponseDto>.Failure(
                saveResult.Error);
        }

        // ==========================================
        // 7. DEVOLVER O RESULTADO À API
        // ==========================================

        var savedVisit = saveResult.Value!;

        var response = new PropertyVisitResponseDto(
            savedVisit.PropertyVisitId,
            savedVisit.RealEstateId,
            savedVisit.PreferredDate,
            savedVisit.Status,
            savedVisit.CreatedAt);

        return Result<PropertyVisitResponseDto>.Success(
            response,
            "Solicitação de visita registada. Aguarda confirmação do consultor.");
    }
}