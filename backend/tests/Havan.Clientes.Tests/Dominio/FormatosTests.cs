using Havan.Clientes.Domain.Validacao;

namespace Havan.Clientes.Tests.Dominio;

public class FormatosTests
{
    [Theory]
    [InlineData("89160-000")]
    [InlineData("89160000")]
    [InlineData(" 01001-000 ")]
    public void Cep_valido(string cep) => Assert.True(CepFormato.EhValido(cep));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("8916000")]
    [InlineData("891600000")]
    [InlineData("89.160-000")]
    [InlineData("abcde-fgh")]
    public void Cep_invalido(string? cep) => Assert.False(CepFormato.EhValido(cep));

    [Fact]
    public void Cep_normalizado_fica_so_com_digitos() => Assert.Equal("89160000", CepFormato.Normalizar("89160-000"));

    [Theory]
    [InlineData("(47) 99999-1234")] // celular
    [InlineData("47999991234")]
    [InlineData("(11) 3333-4444")]  // fixo
    [InlineData("1133334444")]
    public void Telefone_valido(string telefone) => Assert.True(TelefoneFormato.EhValido(telefone));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("99999-1234")]       // sem DDD
    [InlineData("(47) 89999-1234")]  // 11 dígitos sem o 9
    [InlineData("(47) 9999-1234")]   // fixo começando com 9
    [InlineData("(07) 99999-1234")]  // DDD inválido
    [InlineData("(47) 99999-12345")] // dígitos demais
    [InlineData("47 99999-1234 ramal")]
    public void Telefone_invalido(string? telefone) => Assert.False(TelefoneFormato.EhValido(telefone));

    [Theory]
    [InlineData("SC", true)]
    [InlineData("sp", true)]
    [InlineData("XX", false)]
    [InlineData("", false)]
    public void Uf(string uf, bool esperado) => Assert.Equal(esperado, UfFormato.EhValida(uf));
}
