using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Extensions;

/// <summary>
/// Criei esta classe para converter os erros
/// devolvidos pela Application em respostas HTTP.
///
/// Desta forma, centralizo o tratamento de erros
/// e evito repetir esta lógica nos Controllers.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converte um Result de falha na resposta HTTP
    /// correspondente ao respetivo tipo de erro.
    /// </summary>
    public static IActionResult ToHttpError(
        this ControllerBase controller,
        Result result)
    {
        if (result.IsSuccessful)
        {
            throw new InvalidOperationException(
                "Não é possível converter um resultado de sucesso num erro HTTP.");
        }

        return result.Error.Type switch
        {
            ErrorType.Validation =>
                controller.BadRequest(result.Message),

            ErrorType.BusinessRuleViolation =>
                controller.BadRequest(result.Message),

            ErrorType.NotFound =>
                controller.NotFound(result.Message),

            ErrorType.Unauthorized =>
                controller.Unauthorized(result.Message),

            ErrorType.Forbidden =>
                controller.StatusCode(
                    StatusCodes.Status403Forbidden,
                    new { message = result.Message }),

            ErrorType.Conflict =>
                controller.Conflict(result.Message),

            _ =>
                controller.Problem(
                    statusCode:
                        StatusCodes.Status500InternalServerError,
                    title:
                        "Erro interno ao processar o pedido.")
        };
    }
}
