import type { Cliente, NovoCliente } from '../types';
import { requisitar } from './http';

export function listarClientes(signal?: AbortSignal): Promise<Cliente[]> {
  return requisitar<Cliente[]>('/api/clientes', { signal });
}

export function criarCliente(cliente: NovoCliente): Promise<Cliente> {
  return requisitar<Cliente>('/api/clientes', {
    method: 'POST',
    body: JSON.stringify(cliente),
  });
}
