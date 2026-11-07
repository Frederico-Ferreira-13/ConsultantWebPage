using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryTypeEntity = ConsultantWebPage.Domain.Entities.CategoryType;

namespace ConsultantWebPage.Application.UseCases.CategoryType.Queries.GetAllCategoryTypes;

/// <summary>
/// Criei este handler para consultar
/// todos os tipos de categorias.
///
/// Utilizo o repositório CategoryTypes
/// através do IUnitOfWork.
///
/// Esta operação é apenas de leitura,
/// pelo que não inicio transações
/// de escrita.
/// </summary>
public class GetAllCategoryTypesQueryHandler
    : IQueryHandler<
        GetAllCategoryTypesQuery,
        Result<IEnumerable<CategoryTypeEntity>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllCategoryTypesQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para devolver
    /// os tipos de categorias disponíveis.
///
/// Preservo o resultado produzido
/// pelo repositório, incluindo
/// eventuais erros.
    /// </summary>
    public Task<Result<IEnumerable<CategoryTypeEntity>>> HandleAsync(
        GetAllCategoryTypesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        return _unitOfWork.CategoryTypes.GetAllAsync();
    }
}
