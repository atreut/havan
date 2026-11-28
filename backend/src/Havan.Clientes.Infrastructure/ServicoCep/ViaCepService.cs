using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Havan.Clientes.Application.Abstracoes;
using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Domain.Validacao;
using Microsoft.Extensions.Logging;

namespace Havan.Clientes.Infrastructure.ServicoCep;

/// <summary>
/// Implementação de <see cref="ICepService"/> usando o ViaCEP (https://viacep.com.br).
/// O <see cref="HttpClient"/> é injetado pelo IHttpClientFactory (typed client),
/// que cuida do ciclo de vida dos handlers e evita esgotamento de sockets.
/// </summary>
public sealed class ViaCepService(HttpClient httpClient, ILogger<ViaCepService> logger) : ICepService
{
    private const string MensagemFalha = "Falha ao consultar o serviço ViaCEP.";

    public async Task<EnderecoDto?> ConsultarAsync(string cep, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage resposta;
        try
        {
            resposta = await httpClient.GetAsync($"{cep}/json/", cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Erro de rede ao consultar o CEP {Cep} no ViaCEP.", cep);
            throw new ServicoCepIndisponivelException(MensagemFalha, ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            // Cancelamento sem pedido do chamador = estouro do HttpClient.Timeout.
            logger.LogWarning(ex, "Tempo esgotado ao consultar o CEP {Cep} no ViaCEP.", cep);
            throw new ServicoCepIndisponivelException(MensagemFalha, ex);
        }

        using (resposta)
        {
            // O ViaCEP responde 400 quando o formato do CEP é inválido.
            if (resposta.StatusCode == HttpStatusCode.BadRequest)
                return null;

            if (!resposta.IsSuccessStatusCode)
            {
                logger.LogError("ViaCEP respondeu {StatusCode} para o CEP {Cep}.", (int)resposta.StatusCode, cep);
                throw new ServicoCepIndisponivelException(MensagemFalha);
            }

            ViaCepResposta? corpo;
            try
            {
                corpo = await resposta.Content.ReadFromJsonAsync<ViaCepResposta>(cancellationToken);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                logger.LogError(ex, "Resposta inesperada do ViaCEP para o CEP {Cep}.", cep);
                throw new ServicoCepIndisponivelException(MensagemFalha, ex);
            }

            if (corpo is null)
                throw new ServicoCepIndisponivelException(MensagemFalha);

            // CEP com formato válido, mas inexistente: o ViaCEP responde 200 com { "erro": true }.
            if (corpo.IndicaErro)
                return null;

            return new EnderecoDto(
                Cep: CepFormato.Normalizar(corpo.Cep ?? cep),
                Logradouro: corpo.Logradouro?.Trim() ?? string.Empty,
                Bairro: corpo.Bairro?.Trim() ?? string.Empty,
                Cidade: corpo.Localidade?.Trim() ?? string.Empty,
                Uf: corpo.Uf?.Trim().ToUpperInvariant() ?? string.Empty);
        }
    }

    private sealed class ViaCepResposta
    {
        [JsonPropertyName("cep")] public string? Cep { get; set; }
        [JsonPropertyName("logradouro")] public string? Logradouro { get; set; }
        [JsonPropertyName("bairro")] public string? Bairro { get; set; }
        [JsonPropertyName("localidade")] public string? Localidade { get; set; }
        [JsonPropertyName("uf")] public string? Uf { get; set; }

        // Já foi devolvido como booleano (true) e como texto ("true"); aceitamos os dois.
        [JsonPropertyName("erro")] public JsonElement? Erro { get; set; }

        public bool IndicaErro => Erro is { } e
            && (e.ValueKind == JsonValueKind.True
                || (e.ValueKind == JsonValueKind.String && string.Equals(e.GetString(), "true", StringComparison.OrdinalIgnoreCase)));
    }
}
