import { afterEach, describe, expect, it, vi } from 'vitest';
import { ApiError, requisitar } from './http';

function respostaJson(corpo: unknown, status = 200): Response {
  return new Response(JSON.stringify(corpo), { status, headers: { 'Content-Type': 'application/json' } });
}

afterEach(() => {
  vi.unstubAllGlobals();
});

describe('requisitar', () => {
  it('devolve o JSON em caso de sucesso', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(respostaJson({ cidade: 'Rio do Sul' })));

    await expect(requisitar('/api/cep/89160000')).resolves.toEqual({ cidade: 'Rio do Sul' });
  });

  it('usa o "detail" do ProblemDetails como mensagem de erro', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(respostaJson({ status: 404, detail: 'CEP não encontrado.' }, 404)),
    );

    const erro = await requisitar('/api/cep/99999999').catch((e: unknown) => e);

    expect(erro).toBeInstanceOf(ApiError);
    expect((erro as ApiError).status).toBe(404);
    expect((erro as ApiError).message).toBe('CEP não encontrado.');
  });

  it('expõe os erros por campo da validação', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(respostaJson({ status: 400, errors: { nome: ['O nome é obrigatório.'] } }, 400)),
    );

    const erro = (await requisitar('/api/clientes', { method: 'POST', body: '{}' }).catch((e: unknown) => e)) as ApiError;

    expect(erro.errosDeCampo).toEqual({ nome: ['O nome é obrigatório.'] });
  });

  it('traduz falha de rede em ApiError com status 0', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Failed to fetch')));

    const erro = (await requisitar('/api/clientes').catch((e: unknown) => e)) as ApiError;

    expect(erro).toBeInstanceOf(ApiError);
    expect(erro.semConexao).toBe(true);
    expect(erro.message).toContain('Não foi possível conectar à API');
  });

  it('não engole cancelamentos (AbortError)', async () => {
    const abortado = new DOMException('Aborted', 'AbortError');
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(abortado));

    await expect(requisitar('/api/clientes')).rejects.toBe(abortado);
  });
});
