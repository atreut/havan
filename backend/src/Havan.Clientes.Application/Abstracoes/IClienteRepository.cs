using Havan.Clientes.Domain.Entities;

namespace Havan.Clientes.Application.Abstracoes;

public interface IClienteRepository
{
    /// <summary>Lista os clientes do mais recente para o mais antigo.</summary>
    Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancellationToken = default);

    Task<Cliente?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Adiciona e persiste o cliente; ao final, <see cref="Cliente.Id"/> está preenchido.</summary>
    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default);
}
