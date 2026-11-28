import { useCallback, useEffect, useState } from "react";
import { listarClientes } from "./api/clientes";
import { ehCancelamento, mensagemDeErro } from "./api/http";
import { ClienteForm } from "./components/ClienteForm";
import { ClienteLista } from "./components/ClienteLista";
import type { Cliente } from "./types";
import logoHavanLabs from "./assets/havan-labs-logo.png";

export default function App() {
  const [clientes, setClientes] = useState<Cliente[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [erroLista, setErroLista] = useState<string | null>(null);

  const carregar = useCallback(async (signal?: AbortSignal) => {
    setCarregando(true);
    setErroLista(null);
    try {
      setClientes(await listarClientes(signal));
    } catch (erro) {
      if (ehCancelamento(erro)) return;
      setErroLista(mensagemDeErro(erro));
    } finally {
      if (!signal?.aborted) setCarregando(false);
    }
  }, []);

  useEffect(() => {
    const controle = new AbortController();
    void carregar(controle.signal);
    return () => controle.abort();
  }, [carregar]);

  return (
    <>
      <header className="topo">
        <div className="conteiner topo__conteudo">
          <img src={logoHavanLabs} alt="HAVAN Labs" className="topo__logo" />
          <div>
            <h1>Cadastro de Clientes</h1>
            <p>Informe o CEP e o endereço é preenchido automaticamente.</p>
          </div>
        </div>
      </header>

      <main className="conteiner">
        <ClienteForm
          aoCadastrar={(novo) => setClientes((atual) => [novo, ...atual])}
        />
        <ClienteLista
          clientes={clientes}
          carregando={carregando}
          erro={erroLista}
          aoRecarregar={() => void carregar()}
        />
      </main>
    </>
  );
}
