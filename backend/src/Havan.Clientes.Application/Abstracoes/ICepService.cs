using Havan.Clientes.Application.Dtos;

namespace Havan.Clientes.Application.Abstracoes;

/// <summary>Consulta de endereço em um serviço externo de CEP (implementado na infraestrutura).</summary>
public interface ICepService
{
    /// <param name="cep">CEP com 8 dígitos, já validado.</param>
    /// <returns>O endereço, ou <c>null</c> se o CEP não existir.</returns>
    /// <exception cref="ServicoCepIndisponivelException">O serviço externo falhou, demorou demais ou respondeu algo inesperado.</exception>
    Task<EnderecoDto?> ConsultarAsync(string cep, CancellationToken cancellationToken = default);
}
