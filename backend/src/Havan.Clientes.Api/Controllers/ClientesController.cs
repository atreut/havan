using Havan.Clientes.Api.Erros;
using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Application.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace Havan.Clientes.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public sealed class ClientesController(IClienteService clienteService) : ControllerBase
{
    /// <summary>Lista os clientes cadastrados, do mais recente para o mais antigo.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ClienteDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClienteDto>>> Listar(CancellationToken cancellationToken)
    {
        var clientes = await clienteService.ListarAsync(cancellationToken);
        return Ok(clientes);
    }

    /// <summary>Obtém um cliente pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> ObterPorId(int id, CancellationToken cancellationToken)
    {
        var cliente = await clienteService.ObterPorIdAsync(id, cancellationToken);

        return cliente is null
            ? Problem(detail: $"Cliente {id} não encontrado.", statusCode: StatusCodes.Status404NotFound, title: "Não encontrado")
            : Ok(cliente);
    }

    /// <summary>Cadastra um cliente com nome, telefone e endereço completo.</summary>
    /// <response code="201">Cliente cadastrado.</response>
    /// <response code="400">Dados inválidos; o corpo traz os erros por campo.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteDto>> Criar(CriarClienteRequest request, CancellationToken cancellationToken)
    {
        var resultado = await clienteService.CriarAsync(request, cancellationToken);

        if (!resultado.Sucesso)
            return this.Problema(resultado.Erro);

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Valor.Id }, resultado.Valor);
    }
}
