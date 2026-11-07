using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using PropertyEntity = ConsultantWebPage.Domain.Entities.RealEstate;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Common;

/// <summary>
/// Criei esta classe para centralizar as regras de acesso
/// aos conteúdos multimédia associados aos imóveis.
///
/// Permito alterações apenas ao consultor responsável
/// pelo imóvel ou a um administrador.
///
/// Permito a leitura pública dos media de imóveis ativos.
///
/// Para imóveis inativos, verifico as permissões
/// e evito expor informações a utilizadores
/// sem autorização.
/// </summary>
public static class RealEstateMediaAccess
{
    /// <summary>
    /// Defini este método para obter um imóvel
    /// que o utilizador autenticado pode gerir.
    ///
    /// Verifico primeiro a identidade e as permissões.
    ///
    /// Depois consulto o imóvel e confirmo
    /// que pertence ao utilizador ou que
    /// este possui permissões administrativas.
    /// </summary>
    public static async Task<Result<PropertyEntity>>
        GetManageablePropertyAsync(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            int realEstateId)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(currentUserService);

        if (realEstateId <= 0)
        {
            return Result<PropertyEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        // Confirmo a identidade e as permissões
        // do utilizador autenticado.
        var actorResult = await RealEstateAccess.ResolveAsync(
            unitOfWork,
            currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<PropertyEntity>.Failure(
                actorResult.Error);
        }

        // Consulto o imóvel pretendido.
        var propertyResult =
            await unitOfWork.RealEstates.GetByIdAsync(
                realEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<PropertyEntity>.Failure(
                propertyResult.Error);
        }

        PropertyEntity property = propertyResult.Value!;

        // Apenas o consultor responsável
        // ou um administrador pode gerir o imóvel.
        if (!actorResult.Value!.CanManage(property))
        {
            return Result<PropertyEntity>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para gerir " +
                    "os conteúdos multimédia deste imóvel."));
        }

        return Result<PropertyEntity>.Success(property);
    }

    /// <summary>
    /// Defini este método para consultar
    /// os conteúdos multimédia de um imóvel.
    ///
    /// Permito o acesso público a imóveis ativos.
    ///
    /// Quando o imóvel está inativo,
    /// verifico se o utilizador autenticado
    /// pode gerir esse imóvel.
    ///
    /// Para utilizadores sem autorização,
    /// devolvo NotFound para não expor
    /// a existência de anúncios inativos.
    /// </summary>
    public static async Task<Result<PropertyEntity>>
        GetVisiblePropertyAsync(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            int realEstateId)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(currentUserService);

        if (realEstateId <= 0)
        {
            return Result<PropertyEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        // Procuro o imóvel.
        var propertyResult =
            await unitOfWork.RealEstates.GetByIdAsync(
                realEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<PropertyEntity>.Failure(
                propertyResult.Error);
        }

        PropertyEntity property = propertyResult.Value!;

        // Os conteúdos de imóveis ativos
        // podem ser consultados publicamente.
        if (property.GetIsActive())
        {
            return Result<PropertyEntity>.Success(property);
        }

        // Para imóveis inativos, verifico
        // se o utilizador tem acesso de gestão.
        var actorResult = await RealEstateAccess.ResolveAsync(
            unitOfWork,
            currentUserService);

        if (!actorResult.IsSuccessful)
        {
            // Não confundo erros técnicos
            // com problemas de autorização.
            if (actorResult.Error.Type != ErrorType.Unauthorized &&
                actorResult.Error.Type != ErrorType.Forbidden)
            {
                return Result<PropertyEntity>.Failure(
                    actorResult.Error);
            }

            return Result<PropertyEntity>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel não está disponível."));
        }

        // Um utilizador autenticado também
        // pode não ter acesso a este imóvel.
        if (!actorResult.Value!.CanManage(property))
        {
            return Result<PropertyEntity>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel não está disponível."));
        }

        return Result<PropertyEntity>.Success(property);
    }
}
