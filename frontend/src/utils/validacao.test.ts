import { describe, expect, it } from 'vitest';
import type { FormularioCliente } from '../types';
import { cepValido, MENSAGEM_TELEFONE_INVALIDO, telefoneValido, validarCliente } from './validacao';

const valido: FormularioCliente = {
  nome: 'Maria da Silva',
  telefone: '(47) 99999-1234',
  cep: '89160-000',
  logradouro: 'Rua XV de Novembro',
  numero: '100',
  complemento: '',
  bairro: 'Centro',
  cidade: 'Rio do Sul',
  uf: 'SC',
};

describe('cepValido', () => {
  it.each(['89160-000', '89160000'])('aceita %s', (cep) => expect(cepValido(cep)).toBe(true));
  it.each(['', '8916000', '891600000', '89.160-000', 'abcde-fgh'])('rejeita "%s"', (cep) =>
    expect(cepValido(cep)).toBe(false),
  );
});

describe('telefoneValido', () => {
  it.each(['(47) 99999-1234', '47999991234', '(11) 3333-4444'])('aceita %s', (tel) =>
    expect(telefoneValido(tel)).toBe(true),
  );
  it.each(['', '99999-1234', '(47) 89999-1234', '(47) 9999-1234', '(07) 99999-1234', '47 9999a1234'])(
    'rejeita "%s"',
    (tel) => expect(telefoneValido(tel)).toBe(false),
  );
});

describe('validarCliente', () => {
  it('não retorna erros para um cadastro válido', () => {
    expect(validarCliente(valido)).toEqual({});
  });

  it('exige os campos obrigatórios', () => {
    const vazio = Object.fromEntries(Object.keys(valido).map((k) => [k, ''])) as FormularioCliente;

    expect(Object.keys(validarCliente(vazio)).sort()).toEqual(
      ['bairro', 'cep', 'cidade', 'logradouro', 'nome', 'numero', 'telefone', 'uf'].sort(),
    );
  });

  it('considera nome só com espaços como vazio', () => {
    expect(validarCliente({ ...valido, nome: '   ' }).nome).toBe('O nome é obrigatório.');
  });

  it('valida o formato do telefone', () => {
    expect(validarCliente({ ...valido, telefone: '1234' }).telefone).toBe(MENSAGEM_TELEFONE_INVALIDO);
  });

  it('limita o tamanho do complemento', () => {
    expect(validarCliente({ ...valido, complemento: 'x'.repeat(61) }).complemento).toBeDefined();
  });
});
