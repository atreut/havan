import type { Cliente } from '../types';
import { formatarCep, formatarEndereco, formatarTelefone } from '../utils/formatacao';

interface Props {
  clientes: Cliente[];
  carregando: boolean;
  erro: string | null;
  aoRecarregar: () => void;
}

const formatoData = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' });

export function ClienteLista({ clientes, carregando, erro, aoRecarregar }: Props) {
  return (
    <section className="cartao" aria-labelledby="titulo-lista">
      <div className="lista__cabecalho">
        <h2 id="titulo-lista">
          Clientes cadastrados {!carregando && !erro && <span className="contador">{clientes.length}</span>}
        </h2>
        <button type="button" className="botao botao--secundario" onClick={aoRecarregar} disabled={carregando}>
          Atualizar
        </button>
      </div>

      {carregando && <p className="carregando">Carregando clientes…</p>}

      {!carregando && erro && (
        <div className="alerta alerta--erro" role="alert">
          {erro}
        </div>
      )}

      {!carregando && !erro && clientes.length === 0 && (
        <p className="vazio">Nenhum cliente cadastrado ainda. Use o formulário acima para cadastrar o primeiro.</p>
      )}

      {!carregando && !erro && clientes.length > 0 && (
        <div className="tabela-rolagem">
          <table>
            <thead>
              <tr>
                <th scope="col">Nome</th>
                <th scope="col">Telefone</th>
                <th scope="col">CEP</th>
                <th scope="col">Endereço</th>
                <th scope="col">Cadastro</th>
              </tr>
            </thead>
            <tbody>
              {clientes.map((c) => (
                <tr key={c.id}>
                  <td data-rotulo="Nome">{c.nome}</td>
                  <td data-rotulo="Telefone" className="nao-quebrar">
                    {formatarTelefone(c.telefone)}
                  </td>
                  <td data-rotulo="CEP" className="nao-quebrar">
                    {formatarCep(c.cep)}
                  </td>
                  <td data-rotulo="Endereço">{formatarEndereco(c)}</td>
                  <td data-rotulo="Cadastro" className="nao-quebrar">
                    {formatoData.format(new Date(c.criadoEm))}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}
