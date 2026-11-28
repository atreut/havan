namespace Havan.Clientes.Application.Dtos;

/// <summary>
/// Corpo do POST /api/clientes. As propriedades são anuláveis de propósito: toda a validação
/// fica centralizada em <see cref="Validacao.CriarClienteValidator"/>, com mensagens em português
/// e chaves de erro iguais aos nomes dos campos do front-end.
/// </summary>
public sealed class CriarClienteRequest
{
    public string? Nome { get; set; }
    public string? Telefone { get; set; }
    public string? Cep { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
}
