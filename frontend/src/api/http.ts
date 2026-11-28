export const API_URL = (import.meta.env.VITE_API_URL ?? 'http://localhost:5080').replace(/\/+$/, '');

/** Erro de chamada à API, já com uma mensagem pronta para exibir ao usuário. */
export class ApiError extends Error {
  readonly status: number;
  readonly errosDeCampo: Record<string, string[]>;

  constructor(mensagem: string, status: number, errosDeCampo: Record<string, string[]> = {}) {
    super(mensagem);
    this.name = 'ApiError';
    this.status = status;
    this.errosDeCampo = errosDeCampo;
  }

  /** Status 0 = a API não respondeu (fora do ar, CORS, sem rede). */
  get semConexao(): boolean {
    return this.status === 0;
  }
}

interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export function ehCancelamento(erro: unknown): boolean {
  return erro instanceof Error && erro.name === 'AbortError';
}

export async function requisitar<T>(caminho: string, init: RequestInit = {}): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' };
  if (init.body) headers['Content-Type'] = 'application/json';

  let resposta: Response;
  try {
    resposta = await fetch(`${API_URL}${caminho}`, { ...init, headers });
  } catch (erro) {
    if (ehCancelamento(erro)) throw erro;
    throw new ApiError(
      `Não foi possível conectar à API em ${API_URL}. Verifique se ela está em execução.`,
      0,
    );
  }

  if (!resposta.ok) {
    const problema = (await resposta.json().catch(() => null)) as ProblemDetails | null;
    throw new ApiError(
      problema?.detail ?? problema?.title ?? `Erro inesperado ao chamar a API (HTTP ${resposta.status}).`,
      resposta.status,
      problema?.errors ?? {},
    );
  }

  return (await resposta.json()) as T;
}

/** Converte qualquer erro em uma mensagem legível. */
export function mensagemDeErro(erro: unknown): string {
  if (erro instanceof ApiError) return erro.message;
  return 'Ocorreu um erro inesperado. Tente novamente.';
}
