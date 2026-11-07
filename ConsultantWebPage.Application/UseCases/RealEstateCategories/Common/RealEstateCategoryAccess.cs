using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using RealEstateEntity = ConsultantWebPage.Domain.Entities.RealEstate;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Common;

/// <summary>
/// Criei esta classe para centralizar
/// a autorização das operações
/// sobre categorias de imóveis.
///
/// Reutilizo RealEstateAccess para verificar
/// se o utilizador pode gerir o imóvel.
///
/// Nas consultas públicas, permito acesso
/// a imóveis ativos.
///
/// Os imóveis inativos apenas podem ser
/// consultados pelo responsável ou administrador.
/// </summary>
public static class RealEstateCategoryAccess
{
    /// <summary>
    /// Defini este método para obter um imóvel
    /// que o utilizador autenticado
    /// tem permissão para modificar.
    /// </summary>
    public static async Task<Result<RealEstateEntity>>
        GetManageablePropertyAsync(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<RealEstateEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        var actorResult = await RealEstateAccess.ResolveAsync(
            unitOfWork,
            currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<RealEstateEntity>.Failure(
                actorResult.Error);
        }

        var propertyResult =
            await unitOfWork.RealEstates.GetByIdAsync(realEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<RealEstateEntity>.Failure(
                propertyResult.Error);
        }

        RealEstateEntity property = propertyResult.Value!;

        if (!actorResult.Value!.CanManage(property))
        {
            return Result<RealEstateEntity>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para gerir este imóvel."));
        }

        return Result<RealEstateEntity>.Success(property);
    }

    /// <summary>
    /// Defini este método para obter um imóvel
    /// que pode ser consultado.
///
/// Permito a leitura pública de imóveis ativos.
///
/// Para imóveis inativos, verifico
/// as permissões de gestão.
/// </summary>
    public static async Task<Result<RealEstateEntity>>
        GetVisiblePropertyAsync(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<RealEstateEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        var propertyResult =
            await unitOfWork.RealEstates.GetByIdAsync(realEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<RealEstateEntity>.Failure(
                propertyResult.Error);
        }

        RealEstateEntity property = propertyResult.Value!;

        if (property.GetIsActive())
        {
            return Result<RealEstateEntity>.Success(property);
        }

        var actorResult = await RealEstateAccess.ResolveAsync(
            unitOfWork,
            currentUserService);

        if (!actorResult.IsSuccessful)
        {
            if (actorResult.Error.Type == ErrorType.Unauthorized ||
                actorResult.Error.Type == ErrorType.Forbidden)
            {
                return Result<RealEstateEntity>.Failure(
                    UnavailablePropertyError());
            }

            return Result<RealEstateEntity>.Failure(
                actorResult.Error);
        }

        if (!actorResult.Value!.CanManage(property))
        {
            return Result<RealEstateEntity>.Failure(
                UnavailablePropertyError());
        }

        return Result<RealEstateEntity>.Success(property);
    }

    private static Error UnavailablePropertyError()
    {
        return Error.NotFound(
            ErrorCodes.Common.NotFound,
            "O imóvel não está disponível.");
    }
}
