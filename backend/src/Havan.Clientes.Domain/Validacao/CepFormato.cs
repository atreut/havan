using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Havan.Clientes.Domain.Validacao;

/// <summary>Regras de formato do CEP: 8 dígitos, com ou sem hífen (89160-000 ou 89160000).</summary>
public static partial class CepFormato
{
    [GeneratedRegex(@"^\d{5}-?\d{3}$")]
    private static partial Regex Formato();

    public static bool EhValido([NotNullWhen(true)] string? valor) =>
        !string.IsNullOrWhiteSpace(valor) && Formato().IsMatch(valor.Trim());

    /// <summary>Devolve o CEP apenas com dígitos, forma em que é armazenado.</summary>
    public static string Normalizar(string valor) => Digitos.Extrair(valor);
}
