using Havan.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Havan.Clientes.Infrastructure.Persistencia;

public sealed class ClientesDbContext(DbContextOptions<ClientesDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClientesDbContext).Assembly);
}
