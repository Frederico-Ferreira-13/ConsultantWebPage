using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.Common.Behaviors;

/// <summary>
/// Criei esta classe base para centralizar a gestão
/// das transações dos Commands.
///
/// Confirmo a transação quando a operação tem sucesso,
/// e reverto as alterações quando ocorre uma falha.
///
/// Não exponho mensagens internas de exceções
/// nas respostas devolvidas à API.
/// </summary>
public abstract class TransactionalHandlerBase
{
    protected readonly IUnitOfWork _unitOfWork;

    protected TransactionalHandlerBase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para executar uma operação
    /// transacional que devolve um valor.
    /// </summary>
    protected async Task<Result<T>> ExecuteInTransactionAsync<T>(
        Func<Task<Result<T>>> operation,
        string genericErrorMessage)
    {
        bool transactionStarted = false;

        try
        {
            await _unitOfWork.BeginTransactionAsync();
            transactionStarted = true;

            var result = await operation();

            if (!result.IsSuccessful)
            {
                _unitOfWork.Rollback();
                transactionStarted = false;

                return result;
            }

            await _unitOfWork.CommitAsync();
            transactionStarted = false;

            return result;
        }
        catch (OperationCanceledException)
        {
            if (transactionStarted)
                _unitOfWork.Rollback();

            throw;
        }
        catch (Exception)
        {
            if (transactionStarted)
                _unitOfWork.Rollback();

            return Result<T>.Failure(
                Error.InternalServerError(
                    ErrorCodes.Server.Error,
                    genericErrorMessage));
        }
    }

    /// <summary>
    /// Defini este método para executar uma operação
    /// transacional sem valor de retorno.
    /// </summary>
    protected async Task<Result> ExecuteInTransactionAsync(
        Func<Task<Result>> operation,
        string genericErrorMessage)
    {
        bool transactionStarted = false;

        try
        {
            await _unitOfWork.BeginTransactionAsync();
            transactionStarted = true;

            var result = await operation();

            if (!result.IsSuccessful)
            {
                _unitOfWork.Rollback();
                transactionStarted = false;

                return result;
            }

            await _unitOfWork.CommitAsync();
            transactionStarted = false;

            return result;
        }
        catch (OperationCanceledException)
        {
            if (transactionStarted)
                _unitOfWork.Rollback();

            throw;
        }
        catch (Exception)
        {
            if (transactionStarted)
                _unitOfWork.Rollback();

            return Result.Failure(
                Error.InternalServerError(
                    ErrorCodes.Server.Error,
                    genericErrorMessage));
        }
    }
}
