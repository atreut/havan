import { useEffect, useState } from 'react';
import type { FormEvent } from 'react';
import { buscarEndereco } from '../api/cep';
import { criarCliente } from '../api/clientes';
import { ApiError, ehCancelamento, mensagemDeErro } from '../api/http';
import type { CampoFormulario, Cliente, ErrosFormulario, FormularioCliente, NovoCliente } from '../types';
import { formatarCep, formatarTelefone, somenteDigitos } from '../utils/formatacao';
import { LIMITES, validarCliente } from '../utils/validacao';
import { CampoTexto } from './CampoTexto';

const FORMULARIO_VAZIO: FormularioCliente = {
  nome: '',
  telefone: '',
  cep: '',
  logradouro: '',
  numero: '',
  complemento: '',
  bairro: '',
  cidade: '',
  uf: '',
};

const CAMPOS_ENDERECO: CampoFormulario[] = ['logradouro', 'bairro', 'cidade', 'uf'];

type EstadoCep =
  | { situacao: 'ocioso' }
  | { situacao: 'buscando' }
  | { situacao: 'encontrado'; aviso?: string }
  | { situacao: 'erro'; mensagem: string; podeTentarNovamente: boolean };

interface Props {
  aoCadastrar: (cliente: Cliente) => void;
}

export function ClienteForm({ aoCadastrar }: Props) {
  const [form, setForm] = useState<FormularioCliente>(FORMULARIO_VAZIO);
  const [erros, setErros] = useState<ErrosFormulario>({});
  const [estadoCep, setEstadoCep] = useState<EstadoCep>({ situacao: 'ocioso' });
  // Logradouro e bairro só ficam editáveis quando o CEP não os traz (CEP geral de cidade).
  const [enderecoTravado, setEnderecoTravado] = useState({ logradouro: false, bairro: false });
  const [tentativaCep, setTentativaCep] = useState(0);
  const [enviando, setEnviando] = useState(false);
  const [sucesso, setSucesso] = useState<string | null>(null);
  const [erroGeral, setErroGeral] = useState<string | null>(null);

  const cepDigitos = somenteDigitos(form.cep);

  // Busca o endereço assim que o CEP tem 8 dígitos. Uma nova digitação cancela a busca anterior.
  useEffect(() => {
    if (cepDigitos.length !== 8) return;

    const controle = new AbortController();
    setEstadoCep({ situacao: 'buscando' });

    buscarEndereco(cepDigitos, controle.signal)
      .then((endereco) => {
        setForm((atual) => ({
          ...atual,
          logradouro: endereco.logradouro,
          bairro: endereco.bairro,
          cidade: endereco.cidade,
          uf: endereco.uf,
        }));
        setEnderecoTravado({ logradouro: endereco.logradouro !== '', bairro: endereco.bairro !== '' });
        setErros((atual) => limparErros(atual, ['cep', ...CAMPOS_ENDERECO]));
        setEstadoCep({
          situacao: 'encontrado',
          aviso:
            !endereco.logradouro || !endereco.bairro
              ? 'Este CEP é geral da cidade: informe o logradouro e o bairro.'
              : undefined,
        });
      })
      .catch((erro: unknown) => {
        if (ehCancelamento(erro)) return;
        const apiErro = erro instanceof ApiError ? erro : null;
        setEstadoCep({
          situacao: 'erro',
          mensagem: apiErro?.errosDeCampo.cep?.[0] ?? mensagemDeErro(erro),
          // Vale tentar de novo quando o problema é a API ou o serviço externo, não o CEP.
          podeTentarNovamente: apiErro !== null && (apiErro.semConexao || apiErro.status >= 500),
        });
      });

    return () => controle.abort();
  }, [cepDigitos, tentativaCep]);

  function alterar(campo: CampoFormulario, valor: string) {
    setForm((atual) => ({ ...atual, [campo]: valor }));
    if (erros[campo]) setErros((atual) => limparErros(atual, [campo]));
    setSucesso(null);
  }

  function alterarCep(valor: string) {
    const novoCep = formatarCep(valor);
    if (somenteDigitos(novoCep) !== cepDigitos) {
      // CEP mudou: o endereço anterior deixa de valer.
      setForm((atual) => ({ ...atual, cep: novoCep, logradouro: '', bairro: '', cidade: '', uf: '' }));
      setEnderecoTravado({ logradouro: false, bairro: false });
      setEstadoCep({ situacao: 'ocioso' });
      setErros((atual) => limparErros(atual, ['cep', ...CAMPOS_ENDERECO]));
    } else {
      setForm((atual) => ({ ...atual, cep: novoCep }));
    }
    setSucesso(null);
  }

  async function enviar(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault();
    setSucesso(null);
    setErroGeral(null);

    const errosValidacao = validarCliente(form);
    if (!errosValidacao.cep && estadoCep.situacao !== 'encontrado') {
      errosValidacao.cep =
        estadoCep.situacao === 'buscando'
          ? 'Aguarde a busca do endereço.'
          : estadoCep.situacao === 'erro'
            ? estadoCep.mensagem
            : 'Informe um CEP válido para buscar o endereço.';
    }

    setErros(errosValidacao);
    if (Object.keys(errosValidacao).length > 0) {
      focarPrimeiroErro(errosValidacao);
      return;
    }

    setEnviando(true);
    try {
      const cliente = await criarCliente(paraRequisicao(form));
      aoCadastrar(cliente);
      setForm(FORMULARIO_VAZIO);
      setEnderecoTravado({ logradouro: false, bairro: false });
      setEstadoCep({ situacao: 'ocioso' });
      setSucesso(`Cliente "${cliente.nome}" cadastrado com sucesso.`);
    } catch (erro) {
      if (erro instanceof ApiError && Object.keys(erro.errosDeCampo).length > 0) {
        const errosApi = converterErrosApi(erro.errosDeCampo);
        setErros(errosApi);
        setErroGeral('Não foi possível salvar. Corrija os campos destacados.');
        focarPrimeiroErro(errosApi);
      } else {
        setErroGeral(mensagemDeErro(erro));
      }
    } finally {
      setEnviando(false);
    }
  }

  const buscando = estadoCep.situacao === 'buscando';
  const enderecoCarregado = estadoCep.situacao === 'encontrado';

  return (
    <form className="cartao formulario" onSubmit={enviar} noValidate>
      <h2>Novo cliente</h2>

      {sucesso && (
        <div className="alerta alerta--sucesso" role="status">
          {sucesso}
        </div>
      )}
      {erroGeral && (
        <div className="alerta alerta--erro" role="alert">
          {erroGeral}
        </div>
      )}

      <fieldset disabled={enviando}>
        <legend>Dados pessoais</legend>
        <div className="grade">
          <CampoTexto
            id="nome"
            rotulo="Nome"
            className="col-8"
            valor={form.nome}
            aoAlterar={(v) => alterar('nome', v)}
            erro={erros.nome}
            required
            maxLength={LIMITES.nome}
            autoComplete="name"
            placeholder="Nome completo"
          />
          <CampoTexto
            id="telefone"
            rotulo="Telefone"
            className="col-4"
            valor={form.telefone}
            aoAlterar={(v) => alterar('telefone', formatarTelefone(v))}
            erro={erros.telefone}
            required
            inputMode="tel"
            autoComplete="tel-national"
            placeholder="(47) 99999-9999"
          />
        </div>
      </fieldset>

      <fieldset disabled={enviando}>
        <legend>Endereço</legend>
        <div className="grade">
          <CampoTexto
            id="cep"
            rotulo="CEP"
            className="col-4"
            valor={form.cep}
            aoAlterar={alterarCep}
            erro={erros.cep ?? (estadoCep.situacao === 'erro' ? estadoCep.mensagem : undefined)}
            dica={
              buscando ? (
                <span className="carregando">Buscando endereço…</span>
              ) : estadoCep.situacao === 'encontrado' && estadoCep.aviso ? (
                estadoCep.aviso
              ) : (
                'Digite o CEP para preencher o endereço automaticamente.'
              )
            }
            required
            inputMode="numeric"
            autoComplete="postal-code"
            placeholder="89160-000"
            aria-busy={buscando || undefined}
          />
          <div className="col-8 acoes-cep">
            {estadoCep.situacao === 'erro' && estadoCep.podeTentarNovamente && (
              <button type="button" className="botao botao--secundario" onClick={() => setTentativaCep((t) => t + 1)}>
                Tentar novamente
              </button>
            )}
          </div>

          <CampoTexto
            id="logradouro"
            rotulo="Logradouro"
            className="col-8"
            valor={form.logradouro}
            aoAlterar={(v) => alterar('logradouro', v)}
            erro={erros.logradouro}
            required
            readOnly={!enderecoCarregado || enderecoTravado.logradouro}
            maxLength={LIMITES.logradouro}
          />
          <CampoTexto
            id="numero"
            rotulo="Número"
            className="col-2"
            valor={form.numero}
            aoAlterar={(v) => alterar('numero', v)}
            erro={erros.numero}
            required
            maxLength={LIMITES.numero}
            placeholder="123 ou S/N"
          />
          <CampoTexto
            id="complemento"
            rotulo="Complemento"
            className="col-2"
            valor={form.complemento}
            aoAlterar={(v) => alterar('complemento', v)}
            erro={erros.complemento}
            maxLength={LIMITES.complemento}
            placeholder="Apto, sala…"
          />
          <CampoTexto
            id="bairro"
            rotulo="Bairro"
            className="col-5"
            valor={form.bairro}
            aoAlterar={(v) => alterar('bairro', v)}
            erro={erros.bairro}
            required
            readOnly={!enderecoCarregado || enderecoTravado.bairro}
            maxLength={LIMITES.bairro}
          />
          <CampoTexto
            id="cidade"
            rotulo="Cidade"
            className="col-5"
            valor={form.cidade}
            aoAlterar={(v) => alterar('cidade', v)}
            erro={erros.cidade}
            required
            readOnly
            tabIndex={-1}
          />
          <CampoTexto
            id="uf"
            rotulo="UF"
            className="col-2"
            valor={form.uf}
            aoAlterar={(v) => alterar('uf', v)}
            erro={erros.uf}
            required
            readOnly
            tabIndex={-1}
          />
        </div>
      </fieldset>

      <div className="formulario__rodape">
        <small>
          <span className="obrigatorio">*</span> Campos obrigatórios
        </small>
        <button type="submit" className="botao" disabled={enviando || buscando}>
          {enviando ? 'Salvando…' : 'Cadastrar cliente'}
        </button>
      </div>
    </form>
  );
}

function limparErros(erros: ErrosFormulario, campos: CampoFormulario[]): ErrosFormulario {
  const copia = { ...erros };
  for (const campo of campos) delete copia[campo];
  return copia;
}

function paraRequisicao(f: FormularioCliente): NovoCliente {
  return {
    nome: f.nome.trim(),
    telefone: somenteDigitos(f.telefone),
    cep: somenteDigitos(f.cep),
    logradouro: f.logradouro.trim(),
    numero: f.numero.trim(),
    complemento: f.complemento.trim() || null,
    bairro: f.bairro.trim(),
    cidade: f.cidade.trim(),
    uf: f.uf.trim(),
  };
}

/** A API devolve os erros por campo com as mesmas chaves do formulário (nome, telefone, cep…). */
function converterErrosApi(errosApi: Record<string, string[]>): ErrosFormulario {
  const erros: ErrosFormulario = {};
  for (const [chave, mensagens] of Object.entries(errosApi)) {
    if (chave in FORMULARIO_VAZIO) erros[chave as CampoFormulario] = mensagens[0];
  }
  return erros;
}

function focarPrimeiroErro(erros: ErrosFormulario) {
  const primeiro = (Object.keys(FORMULARIO_VAZIO) as CampoFormulario[]).find((campo) => erros[campo]);
  if (primeiro) document.getElementById(primeiro)?.focus();
}
