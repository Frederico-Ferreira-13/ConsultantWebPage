using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryTypeEntity = ConsultantWebPage.Domain.Entities.CategoryType;

namespace ConsultantWebPage.Application.UseCases.CategoryType.Queries.GetCategoryTypeByName;

/// <summary>
/// Criei este handler para consultar
/// tipos de categorias pelo nome.
///
/// Valido o valor recebido
/// e utilizo GetByNameAsync
/// do ICategoryTypeRepository.
///
/// Mantenho esta operação
/// separada dos Commands,
/// respeitando o padrão CQRS.
/// </summary>
public class GetCategoryTypeByNameQueryHandler
    : IQueryHandler<
        GetCategoryTypeByNameQuery,
        Result<CategoryTypeEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryTypeByNameQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para procurar
    /// um tipo de categoria pelo nome.
///
/// Removo os espaços exteriores
/// e valido o tamanho do texto.
///
/// Quando o nome é válido,
/// delego a consulta ao repositório.
/// </summary>
    public async Task<Result<CategoryTypeEntity>> HandleAsync(
        GetCategoryTypeByNameQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query.Name))
        {
            return Result<CategoryTypeEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do tipo de categoria é obrigatório."));
        }

        string normalizedName = query.Name.Trim();

        if (normalizedName.Length > 100)
        {
            return Result<CategoryTypeEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome não pode exceder 100 caracteres."));
        }

        return await _unitOfWork.CategoryTypes
            .GetByNameAsync(normalizedName);
    }
}
