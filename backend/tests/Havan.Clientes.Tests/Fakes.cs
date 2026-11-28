using Havan.Clientes.Application.Abstracoes;
using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Domain.Entities;

namespace Havan.Clientes.Tests;

/// <summary>Serviço de CEP falso: responde a partir de um dicionário ou simula indisponibilidade.</summary>
public sealed class CepServiceFalso : ICepService
{
    public Dictionary<string, EnderecoDto> Enderecos { get; } = new()
    {
        ["89160000"] = new EnderecoDto("89160000", "Rua XV de Novembro", "Centro", "Rio do Sul", "SC"),
    };

    public bool Indisponivel { get; set; }
    public List<string> CepsConsultados { get; } = [];

    public Task<EnderecoDto?> ConsultarAsync(string cep, CancellationToken cancellationToken = default)
    {
        CepsConsultados.Add(cep);

        if (Indisponivel)
            throw new ServicoCepIndisponivelException("Simulação de falha.");

        return Task.FromResult(Enderecos.GetValueOrDefault(cep));
    }
}

public sealed class ClienteRepositoryEmMemoria : IClienteRepository
{
    private readonly List<Cliente> _clientes = [];

    public IReadOnlyList<Cliente> Clientes => _clientes;

    public Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Cliente>>(_clientes.AsEnumerable().Reverse().ToList());

    public Task<Cliente?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_clientes.FirstOrDefault(c => c.Id == id));

    public Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        _clientes.Add(cliente);
        return Task.CompletedTask;
    }
}

public sealed class RelogioFixo(DateTimeOffset agora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => agora;
}
