using Havan.Clientes.Application.Abstracoes;
using Havan.Clientes.Application.Comum;
using Havan.Clientes.Application.Dtos;
using Havan.Clientes.Application.Validacao;
using Havan.Clientes.Domain.Validacao;

namespace Havan.Clientes.Application.Servicos;

public interface IEnderecoService
{
    Task<Resultado<EnderecoDto>> ConsultarPorCepAsync(string? cep, CancellationToken cancellationToken = default);
}

public sealed class EnderecoService(ICepService cepService) : IEnderecoService
{
    public const string MensagemNaoEncontrado = "CEP não encontrado. Verifique o número informado.";
    public const string MensagemIndisponivel =
        "O serviço de consulta de CEP está indisponível no momento. Tente novamente em instantes.";

    public async Task<Resultado<EnderecoDto>> ConsultarPorCepAsync(string? cep, CancellationToken cancellationToken = default)
    {
        if (!CepFormato.EhValido(cep))
            return Resultado<EnderecoDto>.Falha(Erro.DeValidacao("cep", CriarClienteValidator.MensagemCepInvalido));

        try
        {
            var endereco = await cepService.ConsultarAsync(CepFormato.Normalizar(cep), cancellationToken);

            return endereco is null
                ? Resultado<EnderecoDto>.Falha(Erro.NaoEncontrado(MensagemNaoEncontrado))
                : Resultado<EnderecoDto>.Ok(endereco);
        }
        catch (ServicoCepIndisponivelException)
        {
            // O detalhe técnico já foi registrado em log pela implementação do serviço.
            return Resultado<EnderecoDto>.Falha(Erro.ServicoIndisponivel(MensagemIndisponivel));
        }
    }
}
