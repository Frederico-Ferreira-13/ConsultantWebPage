
using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

/// <summary>
/// Criei esta interface para definir as operações
/// de persistência das associações entre imóveis
/// e categorias.
///
/// Não herdei de IGenericRepository porque
/// RealEstateCategory utiliza uma chave composta,
/// formada por RealEstateId e CategoriesId.
///
/// Defini operações específicas para consultar,
/// adicionar e remover estas associações.
///
/// A implementação concreta ficará na Infrastructure.
/// </summary>
public interface IRealEstateCategoryRepository
{
    /// <summary>
    /// Defini este método para obter todas
    /// as categorias associadas a um imóvel.
    /// </summary>
    Task<Result<IEnumerable<RealEstateCategory>>>
        GetByRealEstateIdAsync(int realEstateId);

    /// <summary>
    /// Defini este método para obter todas
    /// as associações de uma categoria
    /// aos diferentes imóveis.
    /// </summary>
    Task<Result<IEnumerable<RealEstateCategory>>>
        GetByCategoryIdAsync(int categoryId);

    /// <summary>
    /// Defini este método para obter uma associação
    /// através dos seus dois identificadores.
    /// </summary>
    Task<Result<RealEstateCategory>>
        GetByRealEstateIdAndCategoryIdAsync(
            int realEstateId,
            int categoryId);

    /// <summary>
    /// Defini este método para verificar
    /// se determinada associação já existe.
    /// </summary>
    Task<Result<bool>> ExistsAsync(
        int realEstateId,
        int categoryId);

    /// <summary>
    /// Defini este método para preparar
    /// a criação de uma associação.
    ///
    /// A confirmação das alterações pertence
    /// ao Unit of Work.
    /// </summary>
    Task<Result> AddAsync(
        RealEstateCategory realEstateCategory);

    /// <summary>
    /// Defini este método para remover uma associação
    /// através da respetiva chave composta.
    /// </summary>
    Task<Result> RemoveAsync(
        int realEstateId,
        int categoryId);

    /// <summary>
    /// Defini este método para remover todas
    /// as associações de determinado imóvel.
    /// </summary>
    Task<Result> RemoveAllByRealEstateIdAsync(
        int realEstateId);
}
