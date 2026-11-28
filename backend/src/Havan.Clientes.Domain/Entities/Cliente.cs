using Havan.Clientes.Domain.Validacao;

namespace Havan.Clientes.Domain.Entities;

public class Cliente
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    /// <summary>Somente dígitos (DDD + número).</summary>
    public string Telefone { get; private set; } = string.Empty;

    /// <summary>Somente dígitos.</summary>
    public string Cep { get; private set; } = string.Empty;

    public string Logradouro { get; private set; } = string.Empty;
    public string Numero { get; private set; } = string.Empty;
    public string? Complemento { get; private set; }
    public string Bairro { get; private set; } = string.Empty;
    public string Cidade { get; private set; } = string.Empty;
    public string Uf { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }

    // Usado pelo EF Core para materializar a entidade.
    private Cliente() { }

    /// <summary>
    /// Cria um cliente já normalizado (espaços removidos, telefone e CEP só com dígitos, UF em maiúsculas).
    /// A validação de formato acontece antes, na camada de aplicação.
    /// </summary>
    public static Cliente Criar(
        string nome,
        string telefone,
        string cep,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string uf,
        DateTime criadoEmUtc)
    {
        return new Cliente
        {
            Nome = nome.Trim(),
            Telefone = TelefoneFormato.Normalizar(telefone),
            Cep = CepFormato.Normalizar(cep),
            Logradouro = logradouro.Trim(),
            Numero = numero.Trim(),
            Complemento = string.IsNullOrWhiteSpace(complemento) ? null : complemento.Trim(),
            Bairro = bairro.Trim(),
            Cidade = cidade.Trim(),
            Uf = uf.Trim().ToUpperInvariant(),
            CriadoEm = criadoEmUtc,
        };
    }
}
