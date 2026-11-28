using Havan.Clientes.Application.Abstracoes;
using Havan.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Havan.Clientes.Infrastructure.Persistencia;

public sealed class ClienteRepository(ClientesDbContext db) : IClienteRepository
{
    public async Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancellationToken = default) =>
        await db.Clientes
            .AsNoTracking()
            .OrderByDescending(c => c.Id)
            .ToListAsync(cancellationToken);

    public Task<Cliente?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync(cancellationToken);
    }
}
