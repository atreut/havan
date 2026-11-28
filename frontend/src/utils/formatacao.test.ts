import { describe, expect, it } from 'vitest';
import { formatarCep, formatarEndereco, formatarTelefone, somenteDigitos } from './formatacao';

describe('somenteDigitos', () => {
  it('remove a máscara', () => {
    expect(somenteDigitos('(47) 99999-1234')).toBe('47999991234');
  });
});

describe('formatarCep', () => {
  it.each([
    ['', ''],
    ['891', '891'],
    ['89160', '89160'],
    ['891600', '89160-0'],
    ['89160000', '89160-000'],
    ['89160-000', '89160-000'],
    ['891600001234', '89160-000'], // corta no 8º dígito
    ['89a16b0000', '89160-000'],
  ])('%s -> %s', (entrada, esperado) => {
    expect(formatarCep(entrada)).toBe(esperado);
  });
});

describe('formatarTelefone', () => {
  it.each([
    ['', ''],
    ['4', '(4'],
    ['47', '(47'],
    ['479', '(47) 9'],
    ['4733334444', '(47) 3333-4444'],
    ['47999991234', '(47) 99999-1234'],
    ['(47) 99999-1234', '(47) 99999-1234'],
    ['4799999123456', '(47) 99999-1234'], // corta no 11º dígito
  ])('%s -> %s', (entrada, esperado) => {
    expect(formatarTelefone(entrada)).toBe(esperado);
  });
});

describe('formatarEndereco', () => {
  const base = { logradouro: 'Rua A', numero: '10', bairro: 'Centro', cidade: 'Rio do Sul', uf: 'SC' };

  it('inclui o complemento quando existe', () => {
    expect(formatarEndereco({ ...base, complemento: 'Sala 2' })).toBe('Rua A, 10 - Sala 2 · Centro · Rio do Sul/SC');
  });

  it('omite o complemento vazio', () => {
    expect(formatarEndereco({ ...base, complemento: null })).toBe('Rua A, 10 · Centro · Rio do Sul/SC');
  });
});
