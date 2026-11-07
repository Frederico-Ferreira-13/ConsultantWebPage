using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryTypeEntity = ConsultantWebPage.Domain.Entities.CategoryType;

namespace ConsultantWebPage.Application.UseCases.CategoryType.Queries.GetCategoryTypeById;

/// <summary>
/// Criei este handler para consultar
/// um tipo de categoria pelo ID.
///
/// Valido o identificador recebido
/// e delego a consulta ao repositório.
/// </summary>
public class GetCategoryTypeByIdQueryHandler
    : IQueryHandler<
        GetCategoryTypeByIdQuery,
        Result<CategoryTypeEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryTypeByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para procurar
    /// um tipo de categoria existente.
///
/// Devolvo um erro de validação
/// quando o identificador é inválido.
///
/// Preservo o resultado do repositório
/// quando a consulta é válida.
/// </summary>
    public async Task<Result<CategoryTypeEntity>> HandleAsync(
        GetCategoryTypeByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (query.CategoryTypeId <= 0)
        {
            return Result<CategoryTypeEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do tipo de categoria é inválido."));
        }

        return await _unitOfWork.CategoryTypes
            .GetByIdAsync(query.CategoryTypeId);
    }
}
