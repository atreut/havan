using Havan.Clientes.Application.Validacao;
using Havan.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Havan.Clientes.Infrastructure.Persistencia;

/// <summary>
/// Mapeamento da tabela Clientes. Deve permanecer igual a database/schema.sql,
/// que é o script usado para gerar o arquivo database/clientes.db versionado.
/// </summary>
internal sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.Nome).IsRequired().HasMaxLength(CriarClienteValidator.NomeMax);
        builder.Property(c => c.Telefone).IsRequired().HasMaxLength(11);
        builder.Property(c => c.Cep).IsRequired().HasMaxLength(8);
        builder.Property(c => c.Logradouro).IsRequired().HasMaxLength(CriarClienteValidator.LogradouroMax);
        builder.Property(c => c.Numero).IsRequired().HasMaxLength(CriarClienteValidator.NumeroMax);
        builder.Property(c => c.Complemento).HasMaxLength(CriarClienteValidator.ComplementoMax);
        builder.Property(c => c.Bairro).IsRequired().HasMaxLength(CriarClienteValidator.BairroMax);
        builder.Property(c => c.Cidade).IsRequired().HasMaxLength(CriarClienteValidator.CidadeMax);
        builder.Property(c => c.Uf).IsRequired().HasMaxLength(2);

        // O SQLite não guarda o "Kind" da data; tudo é gravado em UTC e lido de volta como UTC.
        builder.Property(c => c.CriadoEm)
            .IsRequired()
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        builder.HasIndex(c => c.Nome).HasDatabaseName("IX_Clientes_Nome");
    }
}
