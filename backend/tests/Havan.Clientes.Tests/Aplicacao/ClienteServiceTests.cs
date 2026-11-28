using Havan.Clientes.Application.Comum;
using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Application.Servicos;

namespace Havan.Clientes.Tests.Aplicacao;

public class ClienteServiceTests
{
    private static readonly DateTimeOffset Agora = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);

    private readonly ClienteRepositoryEmMemoria _repositorio = new();
    private readonly ClienteService _servico;

    public ClienteServiceTests() => _servico = new ClienteService(_repositorio, new RelogioFixo(Agora));

    private static CriarClienteRequest RequisicaoValida() => new()
    {
        Nome = "  Maria da Silva ",
        Telefone = "(47) 99999-1234",
        Cep = "89160-000",
        Logradouro = "Rua XV de Novembro",
        Numero = "100",
        Complemento = "  ",
        Bairro = "Centro",
        Cidade = "Rio do Sul",
        Uf = "sc",
    };

    [Fact]
    public async Task Criar_com_dados_validos_salva_normalizado()
    {
        var resultado = await _servico.CriarAsync(RequisicaoValida());

        Assert.True(resultado.Sucesso);
        var salvo = Assert.Single(_repositorio.Clientes);
        Assert.Equal("Maria da Silva", salvo.Nome);
        Assert.Equal("47999991234", salvo.Telefone);
        Assert.Equal("89160000", salvo.Cep);
        Assert.Null(salvo.Complemento);
        Assert.Equal("SC", salvo.Uf);
        Assert.Equal(Agora.UtcDateTime, salvo.CriadoEm);
    }

    [Fact]
    public async Task Criar_sem_campos_obrigatorios_retorna_erros_por_campo()
    {
        var resultado = await _servico.CriarAsync(new CriarClienteRequest());

        Assert.False(resultado.Sucesso);
        Assert.Equal(TipoErro.Validacao, resultado.Erro.Tipo);
        var campos = resultado.Erro.ErrosDeCampo!;
        foreach (var campo in new[] { "nome", "telefone", "cep", "logradouro", "numero", "bairro", "cidade", "uf" })
            Assert.True(campos.ContainsKey(campo), $"Esperava erro no campo '{campo}'.");

        Assert.Empty(_repositorio.Clientes);
    }

    [Fact]
    public async Task Criar_com_telefone_e_cep_invalidos_nao_salva()
    {
        var requisicao = RequisicaoValida();
        requisicao.Telefone = "1234";
        requisicao.Cep = "123";

        var resultado = await _servico.CriarAsync(requisicao);

        Assert.False(resultado.Sucesso);
        Assert.Equal(new[] { "cep", "telefone" }, resultado.Erro.ErrosDeCampo!.Keys.Order());
        Assert.Empty(_repositorio.Clientes);
    }

    [Fact]
    public async Task Criar_com_nome_muito_longo_retorna_erro()
    {
        var requisicao = RequisicaoValida();
        requisicao.Nome = new string('a', 101);

        var resultado = await _servico.CriarAsync(requisicao);

        Assert.False(resultado.Sucesso);
        Assert.True(resultado.Erro.ErrosDeCampo!.ContainsKey("nome"));
    }
}
