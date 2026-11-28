namespace Havan.Clientes.Application.Dtos;

/// <summary>Endereço devolvido pela consulta de CEP. O CEP vem só com dígitos.</summary>
public sealed record EnderecoDto(string Cep, string Logradouro, string Bairro, string Cidade, string Uf);
