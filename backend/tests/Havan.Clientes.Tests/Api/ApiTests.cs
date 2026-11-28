using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Havan.Clientes.Application.Dtos;

namespace Havan.Clientes.Tests.Api;

public class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _http = factory.CreateClient();

    private static object ClienteValido(string nome = "Maria da Silva") => new
    {
        nome,
        telefone = "(47) 99999-1234",
        cep = "89160-000",
        logradouro = "Rua XV de Novembro",
        numero = "100",
        complemento = "Sala 2",
        bairro = "Centro",
        cidade = "Rio do Sul",
        uf = "SC",
    };

    [Fact]
    public async Task Get_cep_valido_retorna_200_com_endereco()
    {
        var resposta = await _http.GetAsync("/api/cep/89160-000");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var endereco = await resposta.Content.ReadFromJsonAsync<EnderecoDto>();
        Assert.Equal("Rio do Sul", endereco!.Cidade);
        Assert.Equal("SC", endereco.Uf);
    }

    [Fact]
    public async Task Get_cep_em_formato_invalido_retorna_400()
    {
        var resposta = await _http.GetAsync("/api/cep/123");

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        using var json = await LerJson(resposta);
        Assert.True(json.RootElement.GetProperty("errors").TryGetProperty("cep", out _));
    }

    [Fact]
    public async Task Get_cep_inexistente_retorna_404_com_mensagem()
    {
        var resposta = await _http.GetAsync("/api/cep/99999999");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        using var json = await LerJson(resposta);
        Assert.Contains("CEP não encontrado", json.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Get_cep_com_servico_fora_retorna_503()
    {
        factory.Cep.Indisponivel = true;
        try
        {
            var resposta = await _http.GetAsync("/api/cep/89160000");

            Assert.Equal(HttpStatusCode.ServiceUnavailable, resposta.StatusCode);
            using var json = await LerJson(resposta);
            Assert.Contains("indisponível", json.RootElement.GetProperty("detail").GetString());
        }
        finally
        {
            factory.Cep.Indisponivel = false;
        }
    }

    [Fact]
    public async Task Post_cliente_valido_retorna_201_e_aparece_na_listagem()
    {
        var resposta = await _http.PostAsJsonAsync("/api/clientes", ClienteValido("Cliente Integração"));

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        Assert.NotNull(resposta.Headers.Location);

        var criado = await resposta.Content.ReadFromJsonAsync<ClienteDto>();
        Assert.NotNull(criado);
        Assert.True(criado.Id > 0);
        Assert.Equal("47999991234", criado.Telefone);
        Assert.Equal("89160000", criado.Cep);

        var lista = await _http.GetFromJsonAsync<List<ClienteDto>>("/api/clientes");
        Assert.Contains(lista!, c => c.Id == criado.Id && c.Nome == "Cliente Integração" && c.Complemento == "Sala 2");

        var porId = await _http.GetFromJsonAsync<ClienteDto>($"/api/clientes/{criado.Id}");
        Assert.Equal(criado.Id, porId!.Id);
    }

    [Fact]
    public async Task Post_cliente_invalido_retorna_400_com_erros_por_campo()
    {
        var resposta = await _http.PostAsJsonAsync("/api/clientes", new { nome = "", telefone = "123", cep = "abc" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        using var json = await LerJson(resposta);
        var erros = json.RootElement.GetProperty("errors");
        foreach (var campo in new[] { "nome", "telefone", "cep", "logradouro", "numero", "bairro", "cidade", "uf" })
            Assert.True(erros.TryGetProperty(campo, out _), $"Esperava erro no campo '{campo}'.");
    }

    [Fact]
    public async Task Get_cliente_inexistente_retorna_404()
    {
        var resposta = await _http.GetAsync("/api/clientes/999999");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    private static async Task<JsonDocument> LerJson(HttpResponseMessage resposta) =>
        JsonDocument.Parse(await resposta.Content.ReadAsStringAsync());
}
