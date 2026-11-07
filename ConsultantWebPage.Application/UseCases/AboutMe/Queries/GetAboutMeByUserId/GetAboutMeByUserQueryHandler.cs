using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using AboutMeEntity = ConsultantWebPage.Domain.Entities.AboutMe;

namespace ConsultantWebPage.Application.UseCases.AboutMe.Queries.GetAboutMeByUserId;

/// <summary>
/// Criei este handler para consultar
/// o perfil Sobre Mim de um utilizador.
///
/// Utilizo IUnitOfWork para aceder
/// ao repositório de perfis.
///
/// Esta operação é apenas de leitura,
/// pelo que não inicio uma transação
/// de escrita.
/// </summary>
public class GetAboutMeByUserIdQueryHandler
    : IQueryHandler<
        GetAboutMeByUserIdQuery,
        Result<AboutMeEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Criei este construtor para receber
    /// a unidade de trabalho.
    /// </summary>
    public GetAboutMeByUserIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para consultar
    /// o perfil associado ao UserId recebido.
///
/// Valido o identificador e devolvo
/// diretamente o resultado do repositório,
/// preservando o erro quando o perfil
/// não existe.
/// </summary>
    public async Task<Result<AboutMeEntity>> HandleAsync(
        GetAboutMeByUserIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.UserId <= 0)
        {
            return Result<AboutMeEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador deve ser positivo."));
        }

        return await _unitOfWork.AboutMe.GetByUserIdAsync(
            query.UserId);
    }
}
