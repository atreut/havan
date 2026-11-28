/** Endereço devolvido por GET /api/cep/{cep}. */
export interface Endereco {
  cep: string;
  logradouro: string;
  bairro: string;
  cidade: string;
  uf: string;
}

/** Cliente devolvido pela API. Telefone e CEP vêm só com dígitos. */
export interface Cliente {
  id: number;
  nome: string;
  telefone: string;
  cep: string;
  logradouro: string;
  numero: string;
  complemento: string | null;
  bairro: string;
  cidade: string;
  uf: string;
  criadoEm: string;
}

/** Corpo de POST /api/clientes. */
export interface NovoCliente {
  nome: string;
  telefone: string;
  cep: string;
  logradouro: string;
  numero: string;
  complemento: string | null;
  bairro: string;
  cidade: string;
  uf: string;
}

/** Estado do formulário: todos os campos são texto enquanto o usuário digita. */
export type FormularioCliente = Record<keyof NovoCliente, string>;

export type CampoFormulario = keyof FormularioCliente;

export type ErrosFormulario = Partial<Record<CampoFormulario, string>>;
