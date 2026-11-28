using Havan.Clientes.Application.Comum;
using Microsoft.AspNetCore.Mvc;

namespace Havan.Clientes.Api.Erros;

/// <summary>Traduz os erros esperados da aplicação para respostas HTTP no formato ProblemDetails (RFC 9457).</summary>
internal static class ResultadoHttpExtensions
{
    public static ActionResult Problema(this ControllerBase controller, Erro erro)
    {
        if (erro.Tipo == TipoErro.Validacao)
        {
            var errosDeCampo = erro.ErrosDeCampo?.ToDictionary(e => e.Key, e => e.Value)
                ?? new Dictionary<string, string[]>();

            return controller.BadRequest(new ValidationProblemDetails(errosDeCampo)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Dados inválidos",
                Detail = erro.ErrosDeCampo is { Count: 1 } ? erro.ErrosDeCampo.First().Value.First() : erro.Mensagem,
            });
        }

        var (status, titulo) = erro.Tipo switch
        {
            TipoErro.NaoEncontrado => (StatusCodes.Status404NotFound, "Não encontrado"),
            TipoErro.ServicoIndisponivel => (StatusCodes.Status503ServiceUnavailable, "Serviço indisponível"),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno"),
        };

        return controller.Problem(detail: erro.Mensagem, statusCode: status, title: titulo);
    }
}
