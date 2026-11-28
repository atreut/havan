using Havan.Clientes.Application.Comum;
using Havan.Clientes.Application.Servicos;

namespace Havan.Clientes.Tests.Aplicacao;

public class EnderecoServiceTests
{
    private readonly CepServiceFalso _cepService = new();
    private readonly EnderecoService _servico;

    public EnderecoServiceTests() => _servico = new EnderecoService(_cepService);

    [Fact]
    public async Task Cep_encontrado_retorna_endereco_e_consulta_so_com_digitos()
    {
        var resultado = await _servico.ConsultarPorCepAsync("89160-000");

        Assert.True(resultado.Sucesso);
        Assert.Equal("Rio do Sul", resultado.Valor.Cidade);
        Assert.Equal(new[] { "89160000" }, _cepService.CepsConsultados);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("123")]
    [InlineData("abcdefgh")]
    public async Task Cep_em_formato_invalido_nao_consulta_o_servico(string? cep)
    {
        var resultado = await _servico.ConsultarPorCepAsync(cep);

        Assert.False(resultado.Sucesso);
        Assert.Equal(TipoErro.Validacao, resultado.Erro.Tipo);
        Assert.Empty(_cepService.CepsConsultados);
    }

    [Fact]
    public async Task Cep_inexistente_retorna_nao_encontrado()
    {
        var resultado = await _servico.ConsultarPorCepAsync("99999-999");

        Assert.False(resultado.Sucesso);
        Assert.Equal(TipoErro.NaoEncontrado, resultado.Erro.Tipo);
    }

    [Fact]
    public async Task Falha_do_servico_externo_retorna_servico_indisponivel()
    {
        _cepService.Indisponivel = true;

        var resultado = await _servico.ConsultarPorCepAsync("89160000");

        Assert.False(resultado.Sucesso);
        Assert.Equal(TipoErro.ServicoIndisponivel, resultado.Erro.Tipo);
    }
}
