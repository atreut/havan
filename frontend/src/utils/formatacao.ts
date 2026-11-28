export const somenteDigitos = (valor: string): string => valor.replace(/\D/g, '');

/** Máscara de CEP enquanto o usuário digita: 89160-000. */
export function formatarCep(valor: string): string {
  const d = somenteDigitos(valor).slice(0, 8);
  return d.length > 5 ? `${d.slice(0, 5)}-${d.slice(5)}` : d;
}

/** Máscara de telefone enquanto o usuário digita: (47) 3333-4444 ou (47) 99999-9999. */
export function formatarTelefone(valor: string): string {
  const d = somenteDigitos(valor).slice(0, 11);
  if (d.length === 0) return '';
  if (d.length <= 2) return `(${d}`;

  const ddd = d.slice(0, 2);
  const numero = d.slice(2);
  if (numero.length <= 4) return `(${ddd}) ${numero}`;

  const corte = d.length === 11 ? 5 : 4;
  return `(${ddd}) ${numero.slice(0, corte)}-${numero.slice(corte)}`;
}

/** Endereço em uma linha, para a listagem. */
export function formatarEndereco(e: {
  logradouro: string;
  numero: string;
  complemento: string | null;
  bairro: string;
  cidade: string;
  uf: string;
}): string {
  const complemento = e.complemento ? ` - ${e.complemento}` : '';
  return `${e.logradouro}, ${e.numero}${complemento} · ${e.bairro} · ${e.cidade}/${e.uf}`;
}
