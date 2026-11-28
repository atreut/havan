# Cadastro de Clientes com consulta de CEP

Aplicação composta por uma **Web API em .NET 10** e uma **SPA em React** para cadastrar clientes.
O usuário informa nome, telefone e CEP; o endereço (logradouro, bairro, cidade e UF) é preenchido
automaticamente a partir do CEP, consultado pela API no **ViaCEP**. Número e complemento são
informados manualmente. Os clientes são gravados em um banco **SQLite** versionado e listados na
própria página.

---

## Pré-requisitos

| Ferramenta | Versão | Observação |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | **10.0.100 ou superior** (.NET 10 LTS) | `dotnet --version` |
| [Node.js](https://nodejs.org/) | **20.19 ou superior** (recomendado 22 LTS ou 24 LTS) | exigência do Vite 7 — `node --version` |
| npm | o que acompanha o Node | `npm --version` |
| Acesso à internet | — | para restaurar pacotes e para a API consultar o ViaCEP |

Nenhum banco de dados precisa ser instalado: o SQLite é embarcado e o arquivo do banco já está no repositório.

---

## Como executar

Abra **dois terminais** na raiz do repositório.

### 1. Web API (terminal 1)

```bash
cd backend/src/Havan.Clientes.Api
dotnet run
```

A API sobe em **http://localhost:5080**. No primeiro `dotnet run` os pacotes NuGet são restaurados automaticamente.
No log de inicialização aparece o caminho do banco em uso (`Usando o banco SQLite em .../database/clientes.db`).

### 2. Front-end (terminal 2)

```bash
cd frontend
npm install
npm run dev
```

Acesse **http://localhost:5173** no navegador.

> A API precisa estar rodando para o front-end funcionar. Se ela estiver fora do ar, a página mostra
> a mensagem "Não foi possível conectar à API…".

### Portas utilizadas

| Aplicação | URL | Onde configurar |
|---|---|---|
| Web API | http://localhost:5080 | `backend/src/Havan.Clientes.Api/Properties/launchSettings.json` |
| Front-end (Vite) | http://localhost:5173 | `frontend/vite.config.ts` (`strictPort: true`) |

<div align="center">
  <img width="480" alt="image" src="https://github.com/user-attachments/assets/380afe69-d3f9-4b99-930e-598e936dfbb2" />
</div>
Se mudar a porta do front-end, ajuste `Cors:OrigensPermitidas` em `backend/src/Havan.Clientes.Api/appsettings.json`.
Se mudar a porta da API, crie `frontend/.env.local` com `VITE_API_URL=http://localhost:<porta>` (modelo em `frontend/.env.example`).

### Testes automatizados

```bash
# Back-end: unidade + integração (xUnit). Não acessa a internet nem altera o banco versionado.
dotnet test backend/Havan.Clientes.slnx

# Front-end: máscaras, validação e cliente HTTP (Vitest)
cd frontend
npm test
```

---

## Endpoints da API

| Método | Rota | Descrição | Respostas |
|---|---|---|---|
| `GET` | `/api/cep/{cep}` | Consulta o endereço do CEP no ViaCEP | `200` endereço · `400` formato inválido · `404` não encontrado · `503` serviço de CEP indisponível |
| `GET` | `/api/clientes` | Lista os clientes (mais recentes primeiro) | `200` |
| `GET` | `/api/clientes/{id}` | Obtém um cliente | `200` · `404` |
| `POST` | `/api/clientes` | Cadastra um cliente | `201` + header `Location` · `400` com erros por campo |

Erros seguem o padrão **ProblemDetails** (RFC 9457). Erros de validação trazem o objeto `errors`
com as mesmas chaves dos campos do formulário:

```json
{
  "title": "Dados inválidos",
  "status": 400,
  "errors": {
    "telefone": ["Telefone inválido. Informe DDD + número, ex.: (47) 99999-9999."],
    "cep": ["CEP inválido. Informe 8 dígitos, ex.: 89160-000."]
  }
}
```

Exemplo de cadastro:

```bash
curl -X POST http://localhost:5080/api/clientes \
  -H "Content-Type: application/json" \
  -d '{"nome":"Maria da Silva","telefone":"(47) 99999-1234","cep":"89160-000",
       "logradouro":"Rua XV de Novembro","numero":"100","complemento":"Sala 2",
       "bairro":"Centro","cidade":"Rio do Sul","uf":"SC"}'
```

Há mais exemplos em `backend/src/Havan.Clientes.Api/Havan.Clientes.Api.http`. Em ambiente de
desenvolvimento o documento OpenAPI fica em http://localhost:5080/openapi/v1.json.

---

## Serviço de CEP: ViaCEP

Foi escolhido o **[ViaCEP](https://viacep.com.br)** (`https://viacep.com.br/ws/{cep}/json/`): gratuito,
sem cadastro nem chave de acesso, amplamente usado e com resposta simples.

**Somente a Web API chama o ViaCEP**; o front-end consulta `GET /api/cep/{cep}` da própria API.
Como cada situação é tratada:

| Situação | Comportamento da API | Mensagem exibida ao usuário |
|---|---|---|
| CEP fora do formato (ex.: `123`) | `400`, sem chamar o ViaCEP | "CEP inválido. Informe 8 dígitos, ex.: 89160-000." |
| CEP inexistente (ViaCEP devolve `{"erro": true}`) | `404` | "CEP não encontrado. Verifique o número informado." |
| ViaCEP fora do ar, erro 5xx, timeout (5 s) ou resposta inválida | `503` (detalhe técnico vai para o log) | "O serviço de consulta de CEP está indisponível no momento…" + botão **Tentar novamente** |
| API fora do ar | — | "Não foi possível conectar à API em http://localhost:5080…" |

URL base e timeout ficam em `appsettings.json` (seção `ViaCep`). Trocar de provedor (ex.: BrasilAPI)
exige apenas uma nova implementação de `ICepService` registrada na injeção de dependência.

---

## Banco de dados (SQLite)

- O arquivo **`database/clientes.db` está versionado** e já contém a tabela `Clientes` (vazia). Ao clonar
  o repositório, a estrutura de dados já está disponível — não há migrations nem scripts para rodar.
- `database/schema.sql` é o script que gerou o arquivo, mantido para documentação e para recriá-lo
  (`sqlite3 database/clientes.db < database/schema.sql`).
- A connection string usa caminho relativo (`Data Source=../../../database/clientes.db`), resolvido a partir
  da pasta do projeto da API — funciona em qualquer máquina, sem caminho absoluto.
- Rede de segurança: se o arquivo for apagado, a API o recria vazio na inicialização (`EnsureCreated`), e avisa no log.
- Para voltar o banco ao estado original (vazio): `git checkout -- database/clientes.db`.

Telefone e CEP são gravados **só com dígitos**; a formatação é feita na exibição. Datas são gravadas em UTC.

---

## Teste escrito resolvido (DOCX e PDF)

A pasta `teste-havan/` contém o script que gera as respostas do teste escrito (partes 1 a 7) em **Word (.docx)**
e **PDF**, com o cabeçalho da HAVAN Labs em todas as páginas.

### Pré-requisitos

| Ferramenta | Para quê | Instalação (Ubuntu) |
|---|---|---|
| Python 3.10 ou superior | executar o script | já vem no Ubuntu — `python3 --version` |
| python-docx | gerar o .docx | `sudo apt install python3-docx` |
| LibreOffice Writer | converter o .docx em .pdf | `sudo apt install libreoffice-writer` |

> No Ubuntu 23.04 ou superior, o `pip install` global é bloqueado (PEP 668). Por isso o python-docx é
> instalado pelo `apt`. Alternativa com ambiente virtual:
> `python3 -m venv .venv && source .venv/bin/activate && pip install python-docx`.

### Como gerar

```bash
cd teste-havan
python3 gerador-teste.py
```

São gerados, na própria pasta `teste-havan/`:

- `Teste_Escrito_Dev_FullStack_NET_React_Resolvido.docx`
- `Teste_Escrito_Dev_FullStack_NET_React_Resolvido.pdf`

Se o LibreOffice não estiver instalado, o script gera apenas o .docx e avisa no terminal. Feche o LibreOffice
antes de rodar o script: com uma janela dele aberta, a conversão para PDF pode falhar sem gerar o arquivo.

| Arquivo | Função |
|---|---|
| `gerador-teste.py` | monta o documento com as respostas e salva em .docx e .pdf |
| `cabecalho_havan.py` | adiciona o cabeçalho (logo, área de negócios e título do teste) em todas as páginas |
| `havan-labs-logo.png` | logo usado no cabeçalho |

---

## Estrutura do repositório

```
.
├── backend/
│   ├── Havan.Clientes.slnx                  # solução
│   ├── Directory.Build.props                # net10.0, nullable, implicit usings
│   ├── src/
│   │   ├── Havan.Clientes.Domain/           # entidade Cliente + regras de formato (CEP, telefone, UF)
│   │   ├── Havan.Clientes.Application/      # casos de uso, DTOs, validação, interfaces (ICepService, IClienteRepository)
│   │   ├── Havan.Clientes.Infrastructure/   # EF Core + SQLite, repositório, ViaCepService (HttpClient)
│   │   └── Havan.Clientes.Api/              # controllers REST, ProblemDetails, CORS, Program.cs
│   └── tests/
│       └── Havan.Clientes.Tests/            # xUnit: domínio, aplicação, ViaCEP e integração da API
├── database/
│   ├── clientes.db                          # banco SQLite versionado (tabelas já criadas)
│   └── schema.sql                           # script que gerou o banco
├── frontend/                                # SPA React + Vite + TypeScript
│   └── src/
│       ├── api/                             # chamadas HTTP à Web API e tratamento de erros
│       ├── components/                      # formulário, listagem e campo de texto
│       └── utils/                           # máscaras e validação
├── teste-havan/                             # gerador do teste escrito resolvido (DOCX e PDF)
└── global.json                              # SDK .NET mínimo (10.0.100)
```

---

## Tecnologias utilizadas

### Back-end

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET / C# | .NET 10 (LTS) | plataforma e linguagem da API |
| ASP.NET Core Web API | 10 | endpoints REST com controllers, ProblemDetails, CORS e `IExceptionHandler` |
| Entity Framework Core + `Microsoft.EntityFrameworkCore.Sqlite` | 10.0 | acesso ao banco SQLite com mapeamento Fluent API |
| SQLite (`SQLitePCLRaw.lib.e_sqlite3`) | 2.1.12 | banco de dados embarcado em arquivo; versão referenciada diretamente para corrigir vulnerabilidade da versão transitiva |
| `IHttpClientFactory` (typed client) | nativo do .NET | chamadas HTTP ao ViaCEP com timeout configurável |
| `Microsoft.AspNetCore.OpenApi` + `Microsoft.OpenApi` | 10.0 / 2.7.5 | documento OpenAPI em `/openapi/v1.json` (ambiente de desenvolvimento) |
| Injeção de dependência e Options | nativos do ASP.NET Core | registro por camada (`AddApplication`, `AddInfrastructure`) e configuração tipada |
| xUnit | 2.9 | testes de unidade e de integração |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0 | testes de integração da API com `WebApplicationFactory` |

### Front-end

| Tecnologia | Versão | Uso |
|---|---|---|
| React | 19 | SPA (componentes funcionais e hooks) |
| TypeScript | 5.9 | tipagem estática |
| Vite | 7 | servidor de desenvolvimento e build |
| Vitest | 3 | testes de máscaras, validação e cliente HTTP |
| `fetch` + `AbortController` | nativos do navegador | chamadas à Web API e cancelamento de buscas de CEP antigas |
| CSS puro | — | layout responsivo, sem bibliotecas de UI |

### Serviços e ferramentas

| Tecnologia | Uso |
|---|---|
| [ViaCEP](https://viacep.com.br) | consulta de endereço por CEP, feita somente pela API |
| Git + GitHub | versionamento, com commits por camada no padrão *Conventional Commits* |
| Python 3 + `python-docx` | geração do teste escrito resolvido em .docx (pasta `teste-havan/`) |
| LibreOffice (modo *headless*) | conversão do .docx do teste escrito para .pdf |

---

## Decisões de projeto

**Arquitetura em camadas (Domain → Application → Infrastructure → Api).** Dependências apontam para dentro:
o domínio não conhece ninguém; a aplicação define as interfaces de que precisa (`ICepService`,
`IClienteRepository`); a infraestrutura as implementa; a API só orquestra HTTP. Cada camada expõe um método
de extensão de registro (`AddApplication()`, `AddInfrastructure()`), e tudo é resolvido por **injeção de
dependência** nativa do ASP.NET Core.

**HttpClient com IHttpClientFactory.** `ViaCepService` é um *typed client* registrado com
`AddHttpClient<ICepService, ViaCepService>()`. A fábrica gerencia o pool de handlers (evita esgotamento de
sockets e problemas de DNS de um `HttpClient` estático) e centraliza `BaseAddress`, timeout e cabeçalhos.

**Erros esperados como resultado, não como exceção.** Os casos de uso devolvem `Resultado<T>` com o tipo de
erro (validação, não encontrado, serviço indisponível), e a API o traduz para `400`/`404`/`503` em formato
ProblemDetails. Exceções ficam para o inesperado, capturadas por um `IExceptionHandler` global que responde `500`
sem expor detalhes internos.

**`503` para falha do serviço externo.** Diferencia claramente "o CEP não existe" (`404`, culpa do dado) de
"não foi possível consultar agora" (`503`, vale tentar de novo) — e o front-end usa essa diferença para mostrar
ou não o botão "Tentar novamente".

**Validação nos dois lados, com as mesmas regras.** O back-end é a fonte da verdade (`CriarClienteValidator`);
o front-end replica as regras para dar retorno imediato e, se ainda assim a API recusar, exibe os erros por campo
devolvidos por ela. Regras:
- **nome**: obrigatório, 2 a 100 caracteres;
- **telefone**: DDD + número; celular com 11 dígitos começando com 9 após o DDD, fixo com 10 dígitos começando
  de 2 a 5; aceita máscara `(47) 99999-9999`;
- **CEP**: 8 dígitos, com ou sem hífen;
- **número**: obrigatório (texto, para aceitar "S/N" ou "120A"); **complemento**: opcional, até 60 caracteres;
- **logradouro, bairro, cidade e UF**: obrigatórios; UF precisa ser uma sigla válida.

**O endereço é enviado pelo front-end no cadastro.** A API não reconsulta o ViaCEP ao salvar: assim o cadastro
não depende da disponibilidade do serviço externo no momento do POST, e o usuário consegue completar CEPs gerais de
cidade (comuns em municípios pequenos), que o ViaCEP devolve sem logradouro e bairro. Nesse caso esses dois campos são
liberados para digitação; cidade e UF sempre vêm do CEP.

**EF Core sem migrations.** Como o banco precisa vir pronto no repositório, a estrutura é definida em
`schema.sql` e o mapeamento Fluent (`ClienteConfiguration`) reflete exatamente essa tabela. Para um projeto que
evoluísse o schema, migrations seriam o próximo passo.

**Front-end sem bibliotecas extras.** Apenas React + Vite + TypeScript, com `fetch` nativo, máscaras e validação
próprias — menos dependências para o avaliador instalar. A busca do CEP dispara automaticamente ao completar 8
dígitos e usa `AbortController` para descartar respostas antigas quando o usuário altera o CEP.

**CORS explícito em vez de proxy.** O front-end chama a API diretamente por HTTP (`http://localhost:5080`), e a
API libera apenas a origem do front-end, configurável em `appsettings.json`.

**Testes.** Back-end com xUnit: regras de formato, casos de uso com dublês em memória, `ViaCepService` com
`HttpMessageHandler` falso (CEP encontrado, inexistente, erro HTTP, falha de rede, resposta inválida e timeout) e
testes de integração da API com `WebApplicationFactory`, usando um SQLite temporário e um serviço de CEP falso
(sem depender da internet e sem sujar o banco versionado). Front-end com Vitest para máscaras, validação e o
cliente HTTP.

### Possíveis evoluções

- Fallback automático para a BrasilAPI quando o ViaCEP estiver indisponível, e cache dos CEPs consultados.
- Políticas de resiliência (retry com backoff, circuit breaker) via `Microsoft.Extensions.Http.Resilience`.
- Paginação e busca na listagem; edição e exclusão de clientes.
- Testes de componentes React (Testing Library) e testes ponta a ponta (Playwright).

---

## Uso de inteligência artificial

Este projeto foi desenvolvido com o apoio do **Claude Code**, assistente de programação com IA da
[Anthropic](https://www.anthropic.com).

- **Com a IA:** foram produzidos a estrutura em camadas da solução, o código da API e do front-end, os testes
  automatizados, o banco SQLite inicial, este README e o gerador do teste escrito com o cabeçalho da HAVAN Labs.
- **Pelo autor:** foram feitos a definição dos requisitos a partir do enunciado, a execução e a validação local
  (build, testes automatizados e uso da aplicação no navegador), os ajustes de ambiente e de dependências, como a
  instalação do .NET 10 e a atualização de pacotes com vulnerabilidades conhecidas, a personalização visual e a
  publicação no GitHub.
- Os commits feitos com a ajuda da IA trazem a linha `Co-Authored-By: Claude` na mensagem, o que deixa o
  histórico do Git transparente sobre essa participação.

Todo o código foi executado e testado localmente antes da entrega, e o autor é responsável pelas decisões e
pelo conteúdo final do repositório.
