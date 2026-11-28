import type { ErrosFormulario, FormularioCliente } from '../types';
import { somenteDigitos } from './formatacao';

// Mesmas regras e mensagens do back-end
// (backend/src/Havan.Clientes.Application/Validacao/CriarClienteValidator.cs).

export const LIMITES = {
  nomeMin: 2,
  nome: 100,
  logradouro: 150,
  numero: 10,
  complemento: 60,
  bairro: 100,
  cidade: 100,
} as const;

export const MENSAGEM_CEP_INVALIDO = 'CEP inválido. Informe 8 dígitos, ex.: 89160-000.';
export const MENSAGEM_TELEFONE_INVALIDO = 'Telefone inválido. Informe DDD + número, ex.: (47) 99999-9999.';

export function cepValido(valor: string): boolean {
  return /^\d{5}-?\d{3}$/.test(valor.trim());
}

export function telefoneValido(valor: string): boolean {
  if (!/^[\d\s()-]+$/.test(valor)) return false;

  const d = somenteDigitos(valor);
  if (d.length !== 10 && d.length !== 11) return false;
  if (d[0] === '0' || d[1] === '0') return false;

  return d.length === 11 ? d[2] === '9' : d[2] >= '2' && d[2] <= '5';
}

export function validarCliente(f: FormularioCliente): ErrosFormulario {
  const erros: ErrosFormulario = {};

  const obrigatorio = (campo: keyof FormularioCliente, rotulo: string, max: number) => {
    const valor = f[campo].trim();
    if (!valor) erros[campo] = `${rotulo} é obrigatório.`;
    else if (valor.length > max) erros[campo] = `${rotulo} deve ter no máximo ${max} caracteres.`;
  };

  const nome = f.nome.trim();
  if (!nome) erros.nome = 'O nome é obrigatório.';
  else if (nome.length < LIMITES.nomeMin) erros.nome = `O nome deve ter pelo menos ${LIMITES.nomeMin} caracteres.`;
  else if (nome.length > LIMITES.nome) erros.nome = `O nome deve ter no máximo ${LIMITES.nome} caracteres.`;

  if (!f.telefone.trim()) erros.telefone = 'O telefone é obrigatório.';
  else if (!telefoneValido(f.telefone)) erros.telefone = MENSAGEM_TELEFONE_INVALIDO;

  if (!f.cep.trim()) erros.cep = 'O CEP é obrigatório.';
  else if (!cepValido(f.cep)) erros.cep = MENSAGEM_CEP_INVALIDO;

  obrigatorio('logradouro', 'O logradouro', LIMITES.logradouro);
  obrigatorio('numero', 'O número', LIMITES.numero);
  obrigatorio('bairro', 'O bairro', LIMITES.bairro);
  obrigatorio('cidade', 'A cidade', LIMITES.cidade);

  if (f.complemento.trim().length > LIMITES.complemento)
    erros.complemento = `O complemento deve ter no máximo ${LIMITES.complemento} caracteres.`;

  if (!f.uf.trim()) erros.uf = 'A UF é obrigatória.';

  return erros;
}
