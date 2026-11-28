namespace Havan.Clientes.Infrastructure.ServicoCep;

public sealed class ViaCepOptions
{
    public const string Secao = "ViaCep";

    /// <summary>URL base do ViaCEP. Deve terminar com "/".</summary>
    public string BaseUrl { get; set; } = "https://viacep.com.br/ws/";

    /// <summary>Tempo máximo de espera pela resposta do serviço externo.</summary>
    public int TimeoutSegundos { get; set; } = 5;
}
