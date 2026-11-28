using Havan.Clientes.Api.Erros;
using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Application.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace Havan.Clientes.Api.Controllers;

[ApiController]
[Route("api/cep")]
public sealed class CepController(IEnderecoService enderecoService) : ControllerBase
{
    /// <summary>Consulta o endereço de um CEP no serviço externo (ViaCEP).</summary>
    /// <param name="cep">CEP com 8 dígitos, com ou sem hífen.</param>
    /// <response code="200">Endereço encontrado.</response>
    /// <response code="400">CEP em formato inválido.</response>
    /// <response code="404">CEP não encontrado.</response>
    /// <response code="503">Serviço de CEP indisponível.</response>
    [HttpGet("{cep}")]
    [ProducesResponseType(typeof(EnderecoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<EnderecoDto>> Consultar(string cep, CancellationToken cancellationToken)
    {
        var resultado = await enderecoService.ConsultarPorCepAsync(cep, cancellationToken);

        return resultado.Sucesso ? Ok(resultado.Valor) : this.Problema(resultado.Erro);
    }
}
