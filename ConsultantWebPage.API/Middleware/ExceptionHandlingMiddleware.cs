
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ConsultantWebPage.API.Middleware;

/// <summary>
/// Criei este Middleware para intercetar exceções
/// inesperadas durante o processamento de pedidos HTTP.
///
/// Desta forma, centralizo o tratamento de erros
/// e evito expor detalhes internos da aplicação.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    /// <summary>
    /// Executa o próximo componente da pipeline
    /// e interceta exceções que não foram tratadas.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            // O cliente cancelou o pedido.
            // Não tentamos escrever uma resposta numa ligação cancelada.
            _logger.LogInformation(
                "Pedido HTTP cancelado pelo cliente: {Path}",
                context.Request.Path);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro inesperado ao processar {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                // Os headers já foram enviados.
                // Não podemos alterar o código HTTP.
                throw;
            }

            await HandleExceptionAsync(context);
        }
    }

    /// <summary>
    /// Devolve uma resposta padronizada para
    /// erros internos inesperados.
    /// </summary>
    private async Task HandleExceptionAsync(HttpContext context)
    {
        context.Response.Clear();

        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        var response = new
        {
            status = StatusCodes.Status500InternalServerError,
            title = "Erro interno do servidor",
            message = _environment.IsDevelopment()
                ? "Ocorreu uma exceção inesperada. Consulta os logs da API."
                : "Ocorreu um erro ao processar o pedido.",
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsJsonAsync(
            response,
            context.RequestAborted);
    }
}
