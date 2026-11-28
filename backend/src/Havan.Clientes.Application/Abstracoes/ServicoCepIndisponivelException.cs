namespace Havan.Clientes.Application.Abstracoes;

public sealed class ServicoCepIndisponivelException : Exception
{
    public ServicoCepIndisponivelException(string message) : base(message) { }

    public ServicoCepIndisponivelException(string message, Exception innerException) : base(message, innerException) { }
}
