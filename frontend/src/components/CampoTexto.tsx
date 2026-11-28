import type { InputHTMLAttributes, ReactNode } from 'react';

interface Props extends Omit<InputHTMLAttributes<HTMLInputElement>, 'onChange' | 'value'> {
  id: string;
  rotulo: string;
  valor: string;
  aoAlterar: (valor: string) => void;
  erro?: string;
  dica?: ReactNode;
  className?: string;
}

/** Campo de texto acessível: rótulo, mensagem de erro e dica associados ao input. */
export function CampoTexto({ id, rotulo, valor, aoAlterar, erro, dica, className, required, ...resto }: Props) {
  const idErro = `${id}-erro`;
  const idDica = `${id}-dica`;
  const descritoPor = [erro ? idErro : null, dica ? idDica : null].filter(Boolean).join(' ') || undefined;

  return (
    <div className={`campo ${className ?? ''} ${erro ? 'campo--erro' : ''}`.trim()}>
      <label htmlFor={id}>
        {rotulo}
        {required && <span className="obrigatorio" aria-hidden="true"> *</span>}
      </label>
      <input
        id={id}
        name={id}
        value={valor}
        onChange={(e) => aoAlterar(e.target.value)}
        aria-invalid={erro ? true : undefined}
        aria-describedby={descritoPor}
        aria-required={required || undefined}
        {...resto}
      />
      {dica && !erro && (
        <small id={idDica} className="campo__dica">
          {dica}
        </small>
      )}
      {erro && (
        <small id={idErro} className="campo__mensagem-erro" role="alert">
          {erro}
        </small>
      )}
    </div>
  );
}
