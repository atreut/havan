using Havan.Clientes.Application.Abstracoes;
using Havan.Clientes.Application.Comum;
using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Application.Validacao;
using Havan.Clientes.Domain.Entities;

namespace Havan.Clientes.Application.Servicos;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ClienteDto?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Resultado<ClienteDto>> CriarAsync(CriarClienteRequest request, CancellationToken cancellationToken = default);
}

public sealed class ClienteService(IClienteRepository repositorio, TimeProvider relogio) : IClienteService
{
    public async Task<IReadOnlyList<ClienteDto>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var clientes = await repositorio.ListarAsync(cancellationToken);
        return clientes.Select(ClienteDto.DeEntidade).ToList();
    }

    public async Task<ClienteDto?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await repositorio.ObterPorIdAsync(id, cancellationToken);
        return cliente is null ? null : ClienteDto.DeEntidade(cliente);
    }

    public async Task<Resultado<ClienteDto>> CriarAsync(CriarClienteRequest request, CancellationToken cancellationToken = default)
    {
        var erros = CriarClienteValidator.Validar(request);
        if (erros.Count > 0)
            return Resultado<ClienteDto>.Falha(Erro.DeValidacao(erros));

        // Após a validação, os campos obrigatórios não são nulos.
        var cliente = Cliente.Criar(
            request.Nome!,
            request.Telefone!,
            request.Cep!,
            request.Logradouro!,
            request.Numero!,
            request.Complemento,
            request.Bairro!,
            request.Cidade!,
            request.Uf!,
            relogio.GetUtcNow().UtcDateTime);

        await repositorio.AdicionarAsync(cliente, cancellationToken);

        return Resultado<ClienteDto>.Ok(ClienteDto.DeEntidade(cliente));
    }
}
