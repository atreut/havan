using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Havan.Clientes.Domain.Validacao;

/// <summary>
/// Regras de formato de telefone brasileiro com DDD:
/// <list type="bullet">
/// <item>celular: 11 dígitos, com o 9 logo após o DDD — (47) 99999-9999;</item>
/// <item>fixo: 10 dígitos, começando de 2 a 5 após o DDD — (47) 3333-4444.</item>
/// </list>
/// Aceita a máscara com parênteses, espaços e hífen.
/// </summary>
public static partial class TelefoneFormato
{
    [GeneratedRegex(@"^[\d\s()\-]+$")]
    private static partial Regex CaracteresPermitidos();

    public static bool EhValido([NotNullWhen(true)] string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor) || !CaracteresPermitidos().IsMatch(valor))
            return false;

        var digitos = Digitos.Extrair(valor);

        if (digitos.Length is not (10 or 11))
            return false;

        // DDDs brasileiros vão de 11 a 99, sem zero em nenhuma posição.
        if (digitos[0] == '0' || digitos[1] == '0')
            return false;

        return digitos.Length == 11
            ? digitos[2] == '9'
            : digitos[2] is >= '2' and <= '5';
    }

    /// <summary>Devolve o telefone apenas com dígitos, forma em que é armazenado.</summary>
    public static string Normalizar(string valor) => Digitos.Extrair(valor);
}
