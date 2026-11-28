using System.Net;
using System.Text;
using Havan.Clientes.Application.Abstracoes;
using Havan.Clientes.Infrastructure.ServicoCep;
using Microsoft.Extensions.Logging.Abstractions;

namespace Havan.Clientes.Tests.Infraestrutura;

public class ViaCepServiceTests
{
    private static ViaCepService Criar(Func<HttpRequestMessage, HttpResponseMessage> responder, TimeSpan? timeout = null)
    {
        var http = new HttpClient(new HandlerFalso(responder))
        {
            BaseAddress = new Uri("https://viacep.test/ws/"),
            Timeout = timeout ?? TimeSpan.FromSeconds(5),
        };
        return new ViaCepService(http, NullLogger<ViaCepService>.Instance);
    }

    private static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    [Fact]
    public async Task Cep_encontrado_mapeia_o_endereco()
    {
        Uri? chamada = null;
        var servico = Criar(req =>
        {
            chamada = req.RequestUri;
            return Json("""
                {"cep":"89160-000","logradouro":"Rua XV de Novembro","bairro":"Centro","localidade":"Rio do Sul","uf":"SC"}
                """);
        });

        var endereco = await servico.ConsultarAsync("89160000");

        Assert.NotNull(endereco);
        Assert.Equal("89160000", endereco.Cep);
        Assert.Equal("Rua XV de Novembro", endereco.Logradouro);
        Assert.Equal("Centro", endereco.Bairro);
        Assert.Equal("Rio do Sul", endereco.Cidade);
        Assert.Equal("SC", endereco.Uf);
        Assert.Equal("https://viacep.test/ws/89160000/json/", chamada?.ToString());
    }

    [Theory]
    [InlineData("""{"erro": true}""")]
    [InlineData("""{"erro": "true"}""")]
    public async Task Cep_inexistente_retorna_null(string corpo)
    {
        var servico = Criar(_ => Json(corpo));

        Assert.Null(await servico.ConsultarAsync("99999999"));
    }

    [Fact]
    public async Task Status_400_do_viacep_retorna_null()
    {
        var servico = Criar(_ => new HttpResponseMessage(HttpStatusCode.BadRequest));

        Assert.Null(await servico.ConsultarAsync("00000000"));
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task Erro_http_lanca_servico_indisponivel(HttpStatusCode status)
    {
        var servico = Criar(_ => new HttpResponseMessage(status));

        await Assert.ThrowsAsync<ServicoCepIndisponivelException>(() => servico.ConsultarAsync("89160000"));
    }

    [Fact]
    public async Task Falha_de_rede_lanca_servico_indisponivel()
    {
        var servico = Criar(_ => throw new HttpRequestException("sem rede"));

        await Assert.ThrowsAsync<ServicoCepIndisponivelException>(() => servico.ConsultarAsync("89160000"));
    }

    [Fact]
    public async Task Resposta_que_nao_e_json_lanca_servico_indisponivel()
    {
        var servico = Criar(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("<html>manutenção</html>", Encoding.UTF8, "text/html"),
        });

        await Assert.ThrowsAsync<ServicoCepIndisponivelException>(() => servico.ConsultarAsync("89160000"));
    }

    [Fact]
    public async Task Timeout_lanca_servico_indisponivel()
    {
        var http = new HttpClient(new HandlerLento())
        {
            BaseAddress = new Uri("https://viacep.test/ws/"),
            Timeout = TimeSpan.FromMilliseconds(50),
        };
        var servico = new ViaCepService(http, NullLogger<ViaCepService>.Instance);

        await Assert.ThrowsAsync<ServicoCepIndisponivelException>(() => servico.ConsultarAsync("89160000"));
    }

    private sealed class HandlerFalso(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }

    private sealed class HandlerLento : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
