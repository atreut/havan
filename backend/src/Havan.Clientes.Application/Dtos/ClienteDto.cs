using Havan.Clientes.Domain.Entities;

namespace Havan.Clientes.Application.Dtos;

public sealed record ClienteDto(
    int Id,
    string Nome,
    string Telefone,
    string Cep,
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Uf,
    DateTime CriadoEm)
{
    public static ClienteDto DeEntidade(Cliente c) => new(
        c.Id, c.Nome, c.Telefone, c.Cep, c.Logradouro, c.Numero, c.Complemento, c.Bairro, c.Cidade, c.Uf, c.CriadoEm);
}
