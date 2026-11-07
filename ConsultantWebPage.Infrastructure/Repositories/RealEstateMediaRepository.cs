using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência das fotografias
/// e dos vídeos associados aos imóveis.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IRealEstateMediaRepository
/// para consultar conteúdos multimédia,
/// obter a fotografia principal,
/// alterar a fotografia principal
/// e contar os conteúdos de um imóvel.
///
/// Utilizo os métodos da entidade RealEstateMedia
/// para respeitar as regras definidas no Domain.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class RealEstateMediaRepository
    : GenericRepository<RealEstateMedia>,
      IRealEstateMediaRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public RealEstateMediaRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// todas as fotografias e vídeos
    /// associados a determinado imóvel.
    ///
    /// Utilizo RealEstateId para filtrar
    /// os conteúdos do imóvel indicado.
    ///
    /// Ordeno primeiro a fotografia principal
    /// e depois os restantes conteúdos pelo Id.
    ///
    /// Utilizo AsNoTracking porque
    /// esta operação é destinada à leitura.
    ///
    /// Quando não existem conteúdos,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<RealEstateMedia>>>
        GetByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<IEnumerable<RealEstateMedia>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        List<RealEstateMedia> media = await _dbSet
            .AsNoTracking()
            .Where(m => m.RealEstateId == realEstateId)
            .OrderByDescending(m => m.IsMain)
            .ThenBy(m => m.Id)
            .ToListAsync();

        return Result<IEnumerable<RealEstateMedia>>.Success(
            media);
    }

    /// <summary>
    /// Criei este método para obter
    /// a fotografia principal de um imóvel.
    ///
    /// Procuro um conteúdo com IsMain igual
    /// a true e MediaType igual a image.
    ///
    /// Não devolvo vídeos como fotografia principal.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à apresentação dos dados.
    ///
    /// Quando não existe fotografia principal,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<RealEstateMedia>>
        GetMainByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<RealEstateMedia>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        RealEstateMedia? mainImage = await _dbSet
            .AsNoTracking()
            .Where(m =>
                m.RealEstateId == realEstateId &&
                m.IsMain &&
                m.MediaType == "image")
            .OrderBy(m => m.Id)
            .FirstOrDefaultAsync();

        if (mainImage is null)
        {
            return Result<RealEstateMedia>.Failure(
                Error.NotFound(
                    "REALESTATE_MEDIA.MAIN_NOT_FOUND",
                    "A fotografia principal do imóvel " +
                    "não foi encontrada."
                )
            );
        }

        return Result<RealEstateMedia>.Success(
            mainImage);
    }

    /// <summary>
    /// Criei este método para definir
    /// a fotografia principal de um imóvel.
    ///
    /// Primeiro verifico se o conteúdo indicado
    /// pertence ao imóvel e se é uma imagem.
    ///
    /// Depois utilizo o método Update()
    /// da entidade para alterar IsMain.
    ///
    /// Retiro a marcação principal
    /// dos restantes conteúdos desse imóvel.
    ///
    /// Utilizo entidades acompanhadas pelo EF Core,
    /// porque pretendo guardar alterações.
    ///
    /// Não executo SaveChangesAsync.
    ///
    /// A Application deverá confirmar a operação
    /// através do Unit of Work.
    /// </summary>
    public async Task<Result> SetMainAsync(
        int realEstateId,
        int mediaId)
    {
        if (realEstateId <= 0 || mediaId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do imóvel " +
                    "e do conteúdo multimédia são inválidos."
                )
            );
        }

        // Procuro o conteúdo que deverá
        // passar a ser a fotografia principal.
        RealEstateMedia? newMain = await _dbSet
            .FirstOrDefaultAsync(m =>
                m.RealEstateId == realEstateId &&
                m.Id == mediaId);

        if (newMain is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "REALESTATE_MEDIA.NOT_FOUND",
                    "O conteúdo multimédia não foi encontrado " +
                    "no imóvel indicado."
                )
            );
        }

        // Não permito definir um vídeo
        // como fotografia principal.
        if (!string.Equals(
            newMain.MediaType,
            "image",
            StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Apenas uma imagem pode ser definida " +
                    "como fotografia principal."
                )
            );
        }

        // Obtenho os restantes conteúdos
        // atualmente marcados como principais.
        List<RealEstateMedia> currentMainMedia =
            await _dbSet
                .Where(m =>
                    m.RealEstateId == realEstateId &&
                    m.IsMain &&
                    m.Id != mediaId)
                .ToListAsync();

        // Valido e atualizo a imagem selecionada
        // através do comportamento do Domain.
        Result updateNewMain = newMain.Update(
            newMain.MediaUrl,
            newMain.MediaType,
            true);

        if (updateNewMain.IsFailure)
        {
            return updateNewMain;
        }

        // Retiro a marcação principal
        // das restantes imagens do mesmo imóvel.
        foreach (RealEstateMedia item in currentMainMedia)
        {
            Result updateCurrent = item.Update(
                item.MediaUrl,
                item.MediaType,
                false);

            if (updateCurrent.IsFailure)
            {
                // Em caso de falha, a Application não deve
                // executar CommitAsync e deverá descartar
                // o contexto desta operação.
                return updateCurrent;
            }
        }

        // As alterações estão preparadas.
        // O Unit of Work irá confirmá-las.
        return Result.Success();
    }

    /// <summary>
    /// Criei este método para contar
    /// os conteúdos multimédia associados
    /// a determinado imóvel.
    ///
    /// Incluo fotografias e vídeos na contagem.
    ///
    /// Utilizo CountAsync para executar
    /// a contagem diretamente na base de dados.
    ///
    /// Quando não existem conteúdos,
    /// devolvo Success(0).
    /// </summary>
    public async Task<Result<int>>
        GetCountByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        int count = await _dbSet
            .CountAsync(m =>
                m.RealEstateId == realEstateId);

        return Result<int>.Success(count);
    }
}
