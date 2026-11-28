namespace Havan.Clientes.Domain.Validacao;

public static class Digitos
{
    /// <summary>Remove tudo o que não for dígito (máscaras, espaços, parênteses, hífens).</summary>
    public static string Extrair(string? valor) =>
        string.IsNullOrEmpty(valor) ? string.Empty : new string(valor.Where(char.IsAsciiDigit).ToArray());
}
