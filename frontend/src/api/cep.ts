import type { Endereco } from '../types';
import { requisitar } from './http';

/** Busca o endereço pela Web API (o front-end nunca chama o ViaCEP diretamente). */
export function buscarEndereco(cep: string, signal?: AbortSignal): Promise<Endereco> {
  return requisitar<Endereco>(`/api/cep/${encodeURIComponent(cep)}`, { signal });
}
