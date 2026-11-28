using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Domain.Validacao;

namespace Havan.Clientes.Application.Validacao;

/// <summary>
/// Validação do cadastro. As mesmas regras e mensagens são aplicadas no front-end
/// (frontend/src/utils/validacao.ts); o back-end é a fonte da verdade.
/// </summary>
public static class CriarClienteValidator
{
    public const int NomeMin = 2;
    public const int NomeMax = 100;
    public const int LogradouroMax = 150;
    public const int NumeroMax = 10;
    public const int ComplementoMax = 60;
    public const int BairroMax = 100;
    public const int CidadeMax = 100;

    public const string MensagemCepInvalido = "CEP inválido. Informe 8 dígitos, ex.: 89160-000.";
    public const string MensagemTelefoneInvalido = "Telefone inválido. Informe DDD + número, ex.: (47) 99999-9999.";

    public static IReadOnlyDictionary<string, string[]> Validar(CriarClienteRequest r)
    {
        var erros = new Dictionary<string, List<string>>();

        void Adicionar(string campo, string mensagem)
        {
            if (!erros.TryGetValue(campo, out var lista))
                erros[campo] = lista = [];
            lista.Add(mensagem);
        }

        void Obrigatorio(string? valor, string campo, string rotulo, int max)
        {
            if (string.IsNullOrWhiteSpace(valor))
                Adicionar(campo, $"{rotulo} é obrigatório.");
            else if (valor.Trim().Length > max)
                Adicionar(campo, $"{rotulo} deve ter no máximo {max} caracteres.");
        }

        // Nome
        if (string.IsNullOrWhiteSpace(r.Nome))
            Adicionar("nome", "O nome é obrigatório.");
        else if (r.Nome.Trim().Length < NomeMin)
            Adicionar("nome", $"O nome deve ter pelo menos {NomeMin} caracteres.");
        else if (r.Nome.Trim().Length > NomeMax)
            Adicionar("nome", $"O nome deve ter no máximo {NomeMax} caracteres.");

        // Telefone
        if (string.IsNullOrWhiteSpace(r.Telefone))
            Adicionar("telefone", "O telefone é obrigatório.");
        else if (!TelefoneFormato.EhValido(r.Telefone))
            Adicionar("telefone", MensagemTelefoneInvalido);

        // CEP
        if (string.IsNullOrWhiteSpace(r.Cep))
            Adicionar("cep", "O CEP é obrigatório.");
        else if (!CepFormato.EhValido(r.Cep))
            Adicionar("cep", MensagemCepInvalido);

        // Endereço
        Obrigatorio(r.Logradouro, "logradouro", "O logradouro", LogradouroMax);
        Obrigatorio(r.Numero, "numero", "O número", NumeroMax);
        Obrigatorio(r.Bairro, "bairro", "O bairro", BairroMax);
        Obrigatorio(r.Cidade, "cidade", "A cidade", CidadeMax);

        if (!string.IsNullOrWhiteSpace(r.Complemento) && r.Complemento.Trim().Length > ComplementoMax)
            Adicionar("complemento", $"O complemento deve ter no máximo {ComplementoMax} caracteres.");

        if (string.IsNullOrWhiteSpace(r.Uf))
            Adicionar("uf", "A UF é obrigatória.");
        else if (!UfFormato.EhValida(r.Uf))
            Adicionar("uf", "UF inválida.");

        return erros.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }
}
