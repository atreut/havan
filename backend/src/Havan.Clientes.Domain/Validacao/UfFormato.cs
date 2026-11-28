using System.Diagnostics.CodeAnalysis;

namespace Havan.Clientes.Domain.Validacao;

public static class UfFormato
{
    private static readonly HashSet<string> Ufs = new(StringComparer.OrdinalIgnoreCase)
    {
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA",
        "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO",
    };

    public static bool EhValida([NotNullWhen(true)] string? valor) =>
        !string.IsNullOrWhiteSpace(valor) && Ufs.Contains(valor.Trim());
}
