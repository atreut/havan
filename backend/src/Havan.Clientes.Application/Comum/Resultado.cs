using System.Diagnostics.CodeAnalysis;

namespace Havan.Clientes.Application.Comum;

public enum TipoErro
{
    Validacao,
    NaoEncontrado,
    ServicoIndisponivel,
}

public sealed record Erro(TipoErro Tipo, string Mensagem, IReadOnlyDictionary<string, string[]>? ErrosDeCampo = null)
{
    public static Erro DeValidacao(IReadOnlyDictionary<string, string[]> errosDeCampo) =>
        new(TipoErro.Validacao, "Um ou mais campos estão inválidos.", errosDeCampo);

    public static Erro DeValidacao(string campo, string mensagem) =>
        DeValidacao(new Dictionary<string, string[]> { [campo] = [mensagem] });

    public static Erro NaoEncontrado(string mensagem) => new(TipoErro.NaoEncontrado, mensagem);

    public static Erro ServicoIndisponivel(string mensagem) => new(TipoErro.ServicoIndisponivel, mensagem);
}

/// <summary>
/// Resultado de um caso de uso: ou um valor, ou um erro esperado (validação, não encontrado, serviço externo fora).
/// Erros esperados não são exceções; a API traduz cada <see cref="TipoErro"/> para um status HTTP.
/// </summary>
public sealed class Resultado<T>
{
    private Resultado(T? valor, Erro? erro)
    {
        Valor = valor;
        Erro = erro;
    }

    public T? Valor { get; }
    public Erro? Erro { get; }

    [MemberNotNullWhen(true, nameof(Valor))]
    [MemberNotNullWhen(false, nameof(Erro))]
    public bool Sucesso => Erro is null;

    public static Resultado<T> Ok(T valor) => new(valor, null);

    public static Resultado<T> Falha(Erro erro) => new(default, erro);
}
