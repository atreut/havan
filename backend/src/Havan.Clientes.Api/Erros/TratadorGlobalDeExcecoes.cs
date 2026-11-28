using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Havan.Clientes.Api.Erros;

/// <summary>
/// Captura exceções não tratadas e devolve um ProblemDetails genérico (500),
/// sem expor detalhes internos ao cliente. O erro completo vai para o log.
/// </summary>
internal sealed class TratadorGlobalDeExcecoes(
    IProblemDetailsService problemDetailsService,
    ILogger<TratadorGlobalDeExcecoes> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Erro não tratado ao processar {Metodo} {Caminho}.",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erro interno",
                Detail = "Ocorreu um erro inesperado. Tente novamente mais tarde.",
            },
        });
    }
}
