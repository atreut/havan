from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn
from cabecalho_havan import adicionar_cabecalho

import shutil
import subprocess
from pathlib import Path

doc = Document()

adicionar_cabecalho(doc)

for section in doc.sections:
    section.page_width = Cm(21.0)
    section.page_height = Cm(29.7)
    section.top_margin = Cm(2.0)
    section.bottom_margin = Cm(2.0)
    section.left_margin = Cm(2.2)
    section.right_margin = Cm(2.2)

normal_style = doc.styles['Normal']
normal_style.font.name = 'Calibri'
normal_style.font.size = Pt(11)
normal_style.font.color.rgb = RGBColor(0x1F, 0x23, 0x28)
normal_style.paragraph_format.line_spacing = 1.15
normal_style.paragraph_format.space_after = Pt(4)

COR_PRIMARIA = RGBColor(0x0F, 0x3D, 0x6E)
COR_SECUNDARIA = RGBColor(0x1F, 0x4E, 0x79)
COR_TEXTO = RGBColor(0x1F, 0x23, 0x28)
COR_MUTED = RGBColor(0x57, 0x60, 0x6A)
COR_RESPOSTA = RGBColor(0x11, 0x3A, 0x5D)

def set_cell_shading(cell, fill_hex):
    shading = parse_xml(f'<w:shd {nsdecls("w")} w:fill="{fill_hex}"/>')
    cell._tc.get_or_add_tcPr().append(shading)

def set_cell_margins(cell, top=100, bottom=100, left=140, right=140):
    tcPr = cell._tc.get_or_add_tcPr()
    tcMar = OxmlElement('w:tcMar')
    for m, val in [('top', top), ('bottom', bottom), ('left', left), ('right', right)]:
        node = OxmlElement(f'w:{m}')
        node.set(qn('w:w'), str(val))
        node.set(qn('w:type'), 'dxa')
        tcMar.append(node)
    tcPr.append(tcMar)

def set_table_borders(table, color="D0D7DE", sz="4"):
    tblPr = table._tbl.tblPr
    borders = parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        f'<w:top w:val="single" w:sz="{sz}" w:space="0" w:color="{color}"/>'
        f'<w:bottom w:val="single" w:sz="{sz}" w:space="0" w:color="{color}"/>'
        f'<w:left w:val="single" w:sz="{sz}" w:space="0" w:color="{color}"/>'
        f'<w:right w:val="single" w:sz="{sz}" w:space="0" w:color="{color}"/>'
        f'<w:insideH w:val="single" w:sz="{sz}" w:space="0" w:color="{color}"/>'
        f'<w:insideV w:val="single" w:sz="{sz}" w:space="0" w:color="{color}"/>'
        f'</w:tblBorders>'
    )
    tblPr.append(borders)

def add_bottom_border(paragraph, color="0F3D6E", sz="12"):
    pPr = paragraph._p.get_or_add_pPr()
    pBdr = parse_xml(
        f'<w:pBdr {nsdecls("w")}>'
        f'<w:bottom w:val="single" w:sz="{sz}" w:space="4" w:color="{color}"/>'
        f'</w:pBdr>'
    )
    pPr.append(pBdr)

def add_title_block():
    p_title = doc.add_paragraph()
    p_title.paragraph_format.space_before = Pt(0)
    p_title.paragraph_format.space_after = Pt(2)
    r_t = p_title.add_run("Teste Técnico Escrito")
    r_t.font.name = "Calibri"
    r_t.font.size = Pt(20)
    r_t.font.bold = True
    r_t.font.color.rgb = COR_PRIMARIA

    p_sub = doc.add_paragraph()
    p_sub.paragraph_format.space_before = Pt(0)
    p_sub.paragraph_format.space_after = Pt(10)
    r_s = p_sub.add_run("Desenvolvedor(a) Full Stack Pleno - .NET e React")
    r_s.font.name = "Calibri"
    r_s.font.size = Pt(12.5)
    r_s.font.italic = True
    r_s.font.color.rgb = COR_MUTED

    tbl = doc.add_table(rows=3, cols=2)
    tbl.autofit = False
    set_table_borders(tbl, color="D0D7DE", sz="4")
    widths = [Cm(10.6), Cm(6.0)]
    dados = [
        [("Candidato(a): ", "Taylan Atreu da Silva"), ("Data: ", "28/11/2026")],
        [("Avaliador(a): ", ""), ("Nota mínima sugerida: ", "70 pontos")],
        [("Prova escrita: ", "100 pontos (partes 1 a 7)"), ("Desafio prático: ", "100 pontos (parte 8)")]
    ]
    for ri, row in enumerate(tbl.rows):
        for ci, cell in enumerate(row.cells):
            cell.width = widths[ci]
            set_cell_shading(cell, "F6F8FA")
            set_cell_margins(cell, top=70, bottom=70, left=120, right=120)
            p = cell.paragraphs[0]
            p.paragraph_format.space_before = Pt(0)
            p.paragraph_format.space_after = Pt(0)
            lbl, val = dados[ri][ci]
            r1 = p.add_run(lbl)
            r1.font.bold = True
            r1.font.size = Pt(10)
            r1.font.color.rgb = COR_TEXTO
            r2 = p.add_run(val)
            r2.font.size = Pt(10)
            r2.font.color.rgb = COR_TEXTO

def add_section_heading(title):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(14)
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.keep_with_next = True
    add_bottom_border(p, color="0F3D6E", sz="8")
    r = p.add_run(title)
    r.font.name = "Calibri"
    r.font.size = Pt(13)
    r.font.bold = True
    r.font.color.rgb = COR_PRIMARIA

def add_sub_heading(title):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(9)
    p.paragraph_format.space_after = Pt(3)
    p.paragraph_format.keep_with_next = True
    r = p.add_run(title)
    r.font.name = "Calibri"
    r.font.size = Pt(11.5)
    r.font.bold = True
    r.font.color.rgb = COR_SECUNDARIA

def add_note(text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.keep_with_next = True
    r = p.add_run(text)
    r.font.size = Pt(10)
    r.font.italic = True
    r.font.color.rgb = COR_MUTED

def add_bullet(text):
    p = doc.add_paragraph(style='List Bullet')
    p.paragraph_format.space_before = Pt(1)
    p.paragraph_format.space_after = Pt(3)
    p.paragraph_format.line_spacing = 1.15
    r = p.add_run(text)
    r.font.size = Pt(10.5)
    r.font.color.rgb = COR_TEXTO

def add_question(num, text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(9)
    p.paragraph_format.space_after = Pt(4)
    p.paragraph_format.keep_with_next = True
    r_num = p.add_run(f"{num}) ")
    r_num.font.bold = True
    r_num.font.size = Pt(11)
    r_num.font.color.rgb = COR_PRIMARIA
    r_txt = p.add_run(text)
    r_txt.font.bold = True
    r_txt.font.size = Pt(11)
    r_txt.font.color.rgb = COR_TEXTO

def add_code_block(code_text):
    tbl = doc.add_table(rows=1, cols=1)
    tbl.autofit = False
    set_table_borders(tbl, color="D8DEE4", sz="4")
    cell = tbl.cell(0, 0)
    cell.width = Cm(16.6)
    set_cell_shading(cell, "F6F8FA")
    set_cell_margins(cell, top=90, bottom=90, left=130, right=130)
    p = cell.paragraphs[0]
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.line_spacing = 1.08
    r = p.add_run(code_text)
    r.font.name = "Consolas"
    r.font.size = Pt(9.5)
    r.font.color.rgb = RGBColor(0x24, 0x29, 0x2F)
    sp = doc.add_paragraph()
    sp.paragraph_format.space_before = Pt(0)
    sp.paragraph_format.space_after = Pt(3)

def add_mc_options(options, correct_index):
    letters = ["A", "B", "C", "D"]
    for idx, opt in enumerate(options):
        p = doc.add_paragraph()
        p.paragraph_format.left_indent = Cm(0.6)
        p.paragraph_format.space_before = Pt(1)
        p.paragraph_format.space_after = Pt(2)
        p.paragraph_format.line_spacing = 1.12
        if idx == correct_index:
            pPr = p._p.get_or_add_pPr()
            shd = parse_xml(f'<w:shd {nsdecls("w")} w:fill="FFF8C5"/>')
            pPr.append(shd)
            r_mark = p.add_run(f"({letters[idx]}) {opt}")
            r_mark.font.bold = True
            r_mark.font.size = Pt(10.5)
            r_mark.font.color.rgb = RGBColor(0x1F, 0x23, 0x28)
        else:
            r_opt = p.add_run(f"{letters[idx]}) {opt}")
            r_opt.font.size = Pt(10.5)
            r_opt.font.color.rgb = COR_TEXTO

COR_CORRECAO = RGBColor(0x0B, 0x6E, 0x4F)

def add_answer_box(paragraphs_data):
    tbl = doc.add_table(rows=1, cols=1)
    tbl.autofit = False
    tblPr = tbl._tbl.tblPr
    borders = parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        f'<w:top w:val="single" w:sz="4" w:space="0" w:color="E1E4E8"/>'
        f'<w:bottom w:val="single" w:sz="4" w:space="0" w:color="E1E4E8"/>'
        f'<w:left w:val="single" w:sz="18" w:space="0" w:color="0F3D6E"/>'
        f'<w:right w:val="single" w:sz="4" w:space="0" w:color="E1E4E8"/>'
        f'</w:tblBorders>'
    )
    tblPr.append(borders)
    cell = tbl.cell(0, 0)
    cell.width = Cm(16.6)
    set_cell_shading(cell, "FAFBFC")
    set_cell_margins(cell, top=90, bottom=90, left=140, right=140)

    for idx, item in enumerate(paragraphs_data):
        p = cell.paragraphs[0] if idx == 0 else cell.add_paragraph()
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.line_spacing = 1.15

        if isinstance(item, tuple) and len(item) == 3 and item[2] == "correcao":
            bold_part, regular_part, _ = item
            p.paragraph_format.left_indent = Cm(0.4)
            p.paragraph_format.space_after = Pt(6 if idx < len(paragraphs_data) - 1 else 0)
            pPr = p._p.get_or_add_pPr()
            shd = parse_xml(f'<w:shd {nsdecls("w")} w:fill="EEF6F2"/>')
            pPr.append(shd)

            rb = p.add_run(bold_part)
            rb.font.bold = True
            rb.font.size = Pt(10)
            rb.font.color.rgb = COR_CORRECAO

            rr = p.add_run(regular_part)
            rr.font.size = Pt(10)
            rr.font.color.rgb = COR_TEXTO

        elif isinstance(item, tuple):
            bold_part, regular_part = item
            p.paragraph_format.space_after = Pt(2 if idx < len(paragraphs_data) - 1 else 0)
            rb = p.add_run(bold_part)
            rb.font.bold = True
            rb.font.size = Pt(10.5)
            rb.font.color.rgb = COR_RESPOSTA

            rr = p.add_run(regular_part)
            rr.font.size = Pt(10.5)
            rr.font.color.rgb = COR_TEXTO
        else:
            p.paragraph_format.space_after = Pt(3 if idx < len(paragraphs_data) - 1 else 0)
            rr = p.add_run(item)
            rr.font.size = Pt(10.5)
            rr.font.color.rgb = COR_TEXTO

    sp = doc.add_paragraph()
    sp.paragraph_format.space_before = Pt(0)
    sp.paragraph_format.space_after = Pt(3)

add_title_block()

add_section_heading("Instruções")
add_bullet("Consulta a materiais externos, internet e uso de IA generativa não são permitidos, salvo orientação do avaliador.")
add_bullet("Nas questões objetivas, marque apenas uma alternativa. Cada questão tem uma única resposta correta.")
add_bullet("Nas questões discursivas, seja objetivo(a). Priorize clareza e justificativa das decisões em vez de texto longo.")
add_bullet("Nas questões de código, a sintaxe exata é menos importante do que a lógica. Pseudocódigo é aceito quando indicado.")
add_bullet("Se precisar assumir algo, escreva a premissa na própria resposta.")

add_section_heading("Parte 1 - C# e .NET (objetivas) - 12 pontos")
add_note("Cada questão vale 2 pontos.")

add_question(1, "Em ASP.NET Core, qual é o tempo de vida de injeção de dependência normalmente recomendado para um DbContext do Entity Framework Core?")
add_mc_options(["Singleton", "Scoped", "Transient", "Static"], 1)

add_question(2, "Sobre IQueryable<T> no Entity Framework Core, assinale a alternativa correta.")
add_mc_options([
    "Todos os filtros são sempre executados em memória, após carregar a tabela inteira.",
    "A consulta é montada como uma árvore de expressão, traduzida para SQL e executada somente quando enumerada (por exemplo, com ToList()).",
    "IQueryable<T> só funciona com coleções em memória.",
    "IQueryable<T> executa a consulta no banco a cada chamada de Where()."
], 1)

add_question(3, "Qual é a abordagem correta para chamar um método assíncrono dentro de uma action de controller ASP.NET Core?")
add_mc_options([
    "Usar servico.ObterAsync().Result",
    "Usar servico.ObterAsync().Wait()",
    "Declarar a action como async Task<IActionResult> e usar await servico.ObterAsync()",
    "Usar Task.Run(() => servico.ObterAsync()).Result"
], 2)

add_question(4, "Considerando o código abaixo, qual é o valor de r?")
add_code_block(
    "var lista = new List<int> { 1, 2, 3, 4 };\n"
    "var q = lista.Where(x => x > 2);\n"
    "lista.Add(10);\n"
    "var r = q.Count();"
)
add_mc_options(["2", "3", "4", "5"], 1)

add_question(5, "Qual é a ordem correta dos middlewares abaixo no pipeline de uma API ASP.NET Core com autenticação?")
add_mc_options([
    "UseAuthorization, UseAuthentication, UseRouting, MapControllers",
    "UseRouting, UseAuthorization, UseAuthentication, MapControllers",
    "UseRouting, UseAuthentication, UseAuthorization, MapControllers",
    "MapControllers, UseRouting, UseAuthentication, UseAuthorization"
], 2)

add_question(6, "Em uma API REST, qual é o status HTTP mais adequado para um POST que criou um novo recurso com sucesso?")
add_mc_options([
    "200 OK",
    "201 Created, com o cabeçalho Location apontando para o novo recurso",
    "204 No Content",
    "202 Accepted"
], 1)

add_section_heading("Parte 2 - C# e .NET (discursivas) - 18 pontos")
add_note("Cada questão vale 6 pontos.")

add_question(7, "O que é o problema N+1 no Entity Framework Core? Explique como identificá-lo e cite pelo menos duas formas de resolvê-lo.")
add_answer_box([
    "O problema N+1 acontece quando o EF Core faz uma consulta para buscar uma lista principal e depois dispara mais uma consulta para cada item ao acessar os dados relacionados (muito comum com lazy loading ou acessando navegação dentro de um foreach). Dá para perceber olhando os logs SQL do EF (com LogTo) ou no profiler do banco, quando aparecem vários SELECTs quase iguais em sequência. Para resolver, eu uso Include/ThenInclude para carregar os dados relacionados juntos na mesma query ou faço projeção com Select direto para um DTO trazendo só os campos necessários."
])

add_question(8, "Descreva como você protegeria uma API ASP.NET Core usando JWT. Cite como o token é emitido e validado, onde o front-end deve armazená-lo e como tratar expiração (refresh token). Mencione também a diferença entre autenticação e autorização.")
add_answer_box([
    "Autenticação valida quem é o usuário; autorização define o que ele pode acessar (via roles, claims ou policies com [Authorize]). Na API, configuro AddAuthentication com JwtBearer: no endpoint de login valido as credenciais e emito o JWT assinado com chave secreta, claims básicas e expiração curta, e a cada request o middleware valida assinatura, issuer, audience e validade. No front-end, o ideal é guardar em cookie HttpOnly e Secure (em vez de localStorage, para evitar roubo via XSS). Como o access token expira rápido, uso um refresh token persistido no banco com rotação para renovar a sessão sem pedir senha toda hora."
])

add_question(9, "Explique o que é Injeção de Dependência e como ela se relaciona com o princípio da Inversão de Dependência (SOLID). Dê um exemplo curto (código ou pseudocódigo) de como isso facilita testes unitários.")
add_answer_box([
    "DI é passar as dependências de fora para a classe em vez de dar new dentro dela. Isso coloca em prática o DIP (do SOLID): módulos de alto e baixo nível dependem de abstração (interface), não de classe concreta. Ajuda muito em teste unitário porque dá para plugar um fake ou mock sem bater em serviço real ou rede:",
    ("Exemplo: ", "class PedidoService(IPagamentoGateway gw) { public bool Pagar() => gw.Cobrar(); } — no teste unitário, basta passar um FakePagamentoGateway para validar a regra isoladamente.")
])

add_section_heading("Parte 3 - Banco de dados - 8 pontos")
add_note("Considere as tabelas: Clientes (Id, Nome) e Pedidos (Id, ClienteId, DataPedido, Total).")

add_question(10, "Escreva uma consulta SQL que retorne os 5 clientes com maior valor total em pedidos realizados em 2025. Exiba Nome do cliente, quantidade de pedidos e soma do total, considerando apenas clientes cuja soma seja maior que 1.000. Ordene do maior para o menor valor. (8 pontos)")
add_code_block(
    "SELECT TOP 5\n"
    "    c.Nome,\n"
    "    COUNT(p.Id) AS QuantidadePedidos,\n"
    "    SUM(p.Total) AS ValorTotal\n"
    "FROM Clientes c\n"
    "INNER JOIN Pedidos p ON p.ClienteId = c.Id\n"
    "WHERE p.DataPedido >= '2025-01-01'\n"
    "  AND p.DataPedido < '2026-01-01'\n"
    "GROUP BY c.Id, c.Nome\n"
    "HAVING SUM(p.Total) > 1000\n"
    "ORDER BY ValorTotal DESC;"
)

add_section_heading("Parte 4 - React (objetivas) - 10 pontos")
add_note("Cada questão vale 2 pontos.")

add_question(11, "Quando o efeito abaixo é executado?")
add_code_block(
    "useEffect(() => {\n"
    "  carregarDados();\n"
    "}, []);"
)
add_mc_options([
    "A cada renderização do componente.",
    "Apenas após a primeira renderização (montagem) do componente.",
    "Antes da primeira renderização.",
    "Somente quando o componente é desmontado."
], 1)

add_question(12, "Qual é a principal finalidade da prop key ao renderizar listas em React?")
add_mc_options([
    "Aplicar estilos diferentes a cada item.",
    "Permitir que o React identifique de forma estável cada item entre renderizações, otimizando a reconciliação.",
    "Criptografar os dados do item.",
    "Impedir que o item seja re-renderizado."
], 1)

add_question(13, "O código abaixo não atualiza a tela como esperado. Por quê?")
add_code_block(
    "const [itens, setItens] = useState([]);\n"
    "function adicionar(novo) {\n"
    "  itens.push(novo);\n"
    "  setItens(itens);\n"
    "}"
)
add_mc_options([
    "push não pode ser usado em arrays.",
    "O estado foi mutado e a mesma referência foi passada ao setItens, então o React não detecta a mudança.",
    "useState só aceita objetos.",
    "setItens deve ser chamado dentro de useEffect."
], 1)

add_question(14, "Qual é o uso mais adequado de useMemo?")
add_mc_options([
    "Guardar o resultado de um cálculo custoso, recalculando somente quando suas dependências mudam.",
    "Substituir useState para qualquer valor.",
    "Executar efeitos colaterais após a renderização.",
    "Garantir que uma requisição HTTP seja feita apenas uma vez."
], 0)

add_question(15, "Qual é a diferença entre useState e useRef?")
add_mc_options([
    "Não há diferença prática.",
    "Alterar o valor de useRef causa nova renderização; alterar useState não.",
    "Alterar o valor de useState causa nova renderização; alterar ref.current não causa.",
    "useRef só pode guardar elementos do DOM."
], 2)

add_section_heading("Parte 5 - React (discursivas) - 12 pontos")
add_note("Cada questão vale 6 pontos.")

add_question(16, "Explique a diferença entre componentes controlados e não controlados em formulários React. Quando você usaria cada abordagem?")
add_answer_box([
    "Nos componentes controlados, o React controla o valor do campo pelo estado (useState + onChange); nos não controlados, o valor fica no próprio DOM e é lido quando precisa (via useRef ou FormData). Uso controlados quando preciso de validação em tempo real, máscaras ou campos que dependem um do outro. Já os não controlados funcionam bem para formulários simples, input de arquivo ou integração com libs que mexem direto no DOM."
])

add_question(17, "Em uma aplicação React de médio porte, como você decide entre estado local, Context API, uma biblioteca de estado global (Redux, Zustand etc.) e uma biblioteca de dados de servidor (React Query, SWR)? Dê critérios e exemplos.")
add_answer_box([
    ("Estado local: ", "para UI isolada de um componente ou tela, como abrir/fechar modal ou texto de filtro."),
    ("Context API: ", "para dados compartilhados na árvore que mudam pouco, como tema ou usuário logado, sem causar re-render em excesso."),
    ("Zustand / Redux: ", "quando há estado de cliente mais complexo e atualizado com frequência entre várias telas, como um carrinho ou checkout em etapas."),
    ("React Query / SWR: ", "para dados vindos da API, cuidando de cache, loading, erro e revalidação automática (ex.: listagem de produtos ou pedidos).")
])

add_section_heading("Parte 6 - Revisão de código - 20 pontos")

add_question(18, "Revise o trecho de C# abaixo e liste todos os problemas que encontrar (segurança, desempenho, design e manutenção), indicando como corrigir cada um. (10 pontos)")
add_code_block(
    '[HttpGet("pedidos")]\n'
    'public List<Pedido> GetPedidos(string cliente)\n'
    '{\n'
    '    var sql = "SELECT * FROM Pedidos WHERE Cliente = \'" + cliente + "\'";\n'
    '    var pedidos = _context.Pedidos.FromSqlRaw(sql).ToList();\n'
    '    foreach (var p in pedidos)\n'
    '    {\n'
    '        p.Itens = _context.Itens.Where(i => i.PedidoId == p.Id).ToList();\n'
    '    }\n'
    '    return pedidos;\n'
    '}'
)

add_answer_box([
    ("Segurança: ", "SQL Injection por concatenar o parâmetro cliente direto na query."),
    ("Correção: ", "usar FromSqlInterpolated, query parametrizada ou LINQ do EF Core, além de validar a entrada.", "correcao"),
    ("Desempenho: ", "Problema N+1 dentro do foreach, SELECT * trazendo colunas desnecessárias e chamadas síncronas bloqueando thread."),
    ("Correção: ", "usar Include(p => p.Itens) ou projeção em DTO, AsNoTracking() e ToListAsync().", "correcao"),
    ("Design: ", "O controller acessa o DbContext diretamente e expõe a entidade de domínio na resposta."),
    ("Correção: ", "mover a consulta para uma camada de serviço/repositório e retornar ActionResult<IEnumerable<PedidoDto>>.", "correcao"),
    ("Manutenção: ", "Falta paginação (pode retornar registros demais) e suporte a CancellationToken."),
    ("Correção: ", "adicionar paginação (page/pageSize) e propagar o CancellationToken até o EF Core.", "correcao")
])

add_question(19, "Revise o componente React abaixo e liste todos os problemas que encontrar, indicando como corrigir cada um. (10 pontos)")
add_code_block(
    'function Lista({ userId }) {\n'
    '  const [dados, setDados] = useState([]);\n'
    '  useEffect(() => {\n'
    '    fetch("/api/itens?user=" + userId)\n'
    '      .then(r => r.json())\n'
    '      .then(d => setDados(d));\n'
    '  });\n'
    '  return (\n'
    '    <ul>\n'
    '      {dados.map((d, i) => (\n'
    '        <li key={i} onClick={dados.splice(i, 1)}>{d.nome}</li>\n'
    '      ))}\n'
    '    </ul>\n'
    '  );\n'
    '}'
)

add_answer_box([
    ("Loop infinito no useEffect: ", "Falta o array de dependências [userId], fazendo o fetch rodar a cada renderização."),
    ("Correção: ", "passar [userId] e usar AbortController no cleanup para evitar race condition.", "correcao"),
    ("Mutação direta de estado e onClick executado no render: ", "onClick={dados.splice(i, 1)} executa imediatamente ao renderizar e muta o array original."),
    ("Correção: ", "passar uma arrow function e atualizar de forma imutável: onClick={() => setDados(prev => prev.filter(item => item.id !== d.id))}.", "correcao"),
    ("Key instável, URL e tratamento de erro: ", "Usar o índice i como key quebra a reconciliação ao remover itens; userId não está encodado e não há tratamento de erro/loading."),
    ("Correção: ", "usar key={d.id}, encodeURIComponent(userId), checar response.ok e exibir estados de carregamento/erro.", "correcao")
])

add_section_heading("Parte 7 - Arquitetura e prática - 20 pontos")

add_question(20, "Cenário: um sistema de pedidos com API em ASP.NET Core e SPA em React passou a ter lentidão em um relatório que lê cerca de 1 milhão de registros, e usuários relatam erros intermitentes em horários de pico. Descreva como você investigaria e resolveria o problema, cobrindo: (a) diagnóstico e observabilidade; (b) banco de dados e consultas; (c) cache e paginação; (d) mudanças no front-end; (e) como evitar regressões. (10 pontos)")
add_answer_box([
    ("(a) Diagnóstico e observabilidade: ", "Correlacionaria logs e traces (OpenTelemetry/CorrelationId) do React até o banco para cruzar os horários de pico com erros (429, 500, 502, 504), analisando latência p95/p99, consumo de memória/GC da API, esgotamento do connection pool e queries lentas/locks no banco."),
    ("(b) Banco de dados e consultas: ", "Evitaria carregar 1 milhão de entidades rastreadas usando AsNoTracking(), projeção em DTO (Select) apenas com as colunas necessárias e agregações feitas direto no SQL; criaria índices compostos para os filtros e ordenação, além de avaliar read replica para separar leitura pesada do fluxo transacional."),
    ("(c) Cache e paginação: ", "Aplicaria paginação no servidor (preferencialmente keyset/cursor para evitar OFFSET alto) e, caso o usuário precise exportar o relatório inteiro, moveria a geração para um job assíncrono em background com streaming; usaria Redis com TTL para consultas e filtros recorrentes."),
    ("(d) Mudanças no front-end: ", "Passaria paginação, filtros e ordenação para a API com debounce na busca, cancelamento de requisições antigas com AbortController (ou React Query/SWR) e virtualização de tabela para não renderizar milhares de linhas no DOM."),
    ("(e) Como evitar regressões: ", "Incluiria testes de carga com volume realista (1M+ registros), limites máximos de pageSize, timeouts e rate limiting na API, além de alertas de SLO para latência, memória e planos de execução antes de subir mudanças.")
])

add_question(21, "Escreva o componente React BuscaUsuarios, que contém um campo de texto e consulta GET /api/usuarios?nome={texto} após 300 ms sem digitação (debounce). Exiba estados de carregando, erro e lista vazia, e evite exibir resposta de uma busca antiga. Em seguida, esboce a action .NET que atende essa rota, com validação e paginação. Pode usar pseudocódigo. (10 pontos)")

add_sub_heading("Front-end (React - BuscaUsuarios.jsx)")
add_code_block(
    'import { useEffect, useState } from "react";\n\n'
    'export function BuscaUsuarios() {\n'
    '  const [nome, setNome] = useState("");\n'
    '  const [usuarios, setUsuarios] = useState([]);\n'
    '  const [carregando, setCarregando] = useState(false);\n'
    '  const [erro, setErro] = useState(null);\n\n'
    '  useEffect(() => {\n'
    '    const controller = new AbortController();\n'
    '    const timer = setTimeout(async () => {\n'
    '      setCarregando(true);\n'
    '      setErro(null);\n'
    '      try {\n'
    '        const url = `/api/usuarios?nome=${encodeURIComponent(nome)}&page=1&pageSize=20`;\n'
    '        const res = await fetch(url, { signal: controller.signal });\n'
    '        if (!res.ok) throw new Error("Erro ao buscar usuários.");\n'
    '        const data = await res.json();\n'
    '        setUsuarios(data);\n'
    '      } catch (err) {\n'
    '        if (err.name !== "AbortError") {\n'
    '          setErro("Não foi possível carregar os usuários.");\n'
    '        }\n'
    '      } finally {\n'
    '        setCarregando(false);\n'
    '      }\n'
    '    }, 300);\n\n'
    '    return () => {\n'
    '      clearTimeout(timer);\n'
    '      controller.abort();\n'
    '    };\n'
    '  }, [nome]);\n\n'
    '  return (\n'
    '    <div>\n'
    '      <input\n'
    '        type="text"\n'
    '        placeholder="Buscar por nome..."\n'
    '        value={nome}\n'
    '        onChange={(e) => setNome(e.target.value)}\n'
    '      />\n'
    '      {carregando && <p>Carregando...</p>}\n'
    '      {erro && <p>{erro}</p>}\n'
    '      {!carregando && !erro && usuarios.length === 0 && <p>Nenhum usuário encontrado.</p>}\n'
    '      <ul>\n'
    '        {usuarios.map((u) => (\n'
    '          <li key={u.id}>{u.nome}</li>\n'
    '        ))}\n'
    '      </ul>\n'
    '    </div>\n'
    '  );\n'
    '}'
)

add_sub_heading("Back-end (ASP.NET Core - UsuariosController.cs)")
add_code_block(
    '[HttpGet("api/usuarios")]\n'
    'public async Task<IActionResult> BuscarUsuarios(\n'
    '    [FromQuery] string? nome,\n'
    '    [FromQuery] int page = 1,\n'
    '    [FromQuery] int pageSize = 20,\n'
    '    CancellationToken ct = default)\n'
    '{\n'
    '    if (page < 1 || pageSize is < 1 or > 100)\n'
    '        return BadRequest("Parâmetros de paginação inválidos.");\n\n'
    '    var termo = nome?.Trim();\n'
    '    var query = _context.Usuarios.AsNoTracking();\n\n'
    '    if (!string.IsNullOrEmpty(termo))\n'
    '        query = query.Where(u => u.Nome.Contains(termo));\n\n'
    '    var resultado = await query\n'
    '        .OrderBy(u => u.Nome)\n'
    '        .Skip((page - 1) * pageSize)\n'
    '        .Take(pageSize)\n'
    '        .Select(u => new { u.Id, u.Nome })\n'
    '        .ToListAsync(ct);\n\n'
    '    return Ok(resultado);\n'
    '}'
)

add_section_heading("Parte 8 - Desafio prático: cadastro de clientes com consulta de CEP (avaliado à parte, 100 pontos)")
add_note("Esta parte é realizada fora da prova escrita, em prazo combinado com o avaliador (sugestão: 3 dias corridos). A nota dela é independente da nota das partes 1 a 7.")

add_sub_heading("Enunciado")
p_enun = doc.add_paragraph("Desenvolva uma aplicação composta por uma Web API em .NET e uma página web SPA em React para cadastrar clientes. O usuário informa o nome, o telefone e o CEP do cliente, e os dados de endereço são preenchidos automaticamente a partir do CEP.")
p_enun.paragraph_format.space_after = Pt(6)

add_sub_heading("Requisitos funcionais")
add_bullet("Cadastrar um cliente com nome e número de telefone.")
add_bullet("Ao informar o CEP, buscar o endereço e preencher automaticamente os campos de logradouro, bairro, cidade e UF. O usuário deve poder informar o número e o complemento manualmente.")
add_bullet("Salvar o cadastro completo (nome, telefone, CEP, endereço, número e complemento) no banco de dados.")
add_bullet("Listar os clientes cadastrados na própria página.")
add_bullet("Tratar CEP inválido ou não encontrado, e falha do serviço externo, com mensagens claras ao usuário.")

add_sub_heading("Requisitos técnicos")
add_bullet("Back-end: Web API em .NET (versão LTS atual), com endpoints REST.")
add_bullet("Front-end: SPA em React, em projeto separado da API, consumindo a API por HTTP.")
add_bullet("A Web API deve consultar um serviço de CEP na internet (por exemplo ViaCEP ou BrasilAPI) e devolver o endereço ao front-end. O front-end não deve chamar o serviço externo diretamente.")
add_bullet("Banco de dados SQLite. O arquivo do banco, já com as tabelas criadas, deve ser versionado e anexado ao repositório, de modo que, ao baixar o projeto, a estrutura de dados já esteja disponível sem passos manuais de criação.")
add_bullet("Validação dos dados (nome obrigatório, telefone e CEP em formato válido) no back-end e no front-end.")

add_sub_heading("Requisitos de entrega")
add_bullet("O projeto deve estar funcional e publicado em um repositório no GitHub, com acesso liberado ao avaliador (público ou com convite).")
add_bullet("O avaliador baixará o projeto e o executará em uma máquina local. O projeto deve rodar seguindo apenas as instruções do README.")
add_bullet("O README deve informar: pré-requisitos (versões do .NET SDK e do Node), comandos para executar a API e o front-end, portas utilizadas, o serviço de CEP escolhido e as decisões de projeto relevantes.")
add_bullet("O repositório não deve conter arquivos desnecessários (bin, obj, node_modules). O arquivo do banco SQLite deve ser a exceção e estar versionado.")

add_sub_heading("Pontos de atenção para o candidato")
add_bullet("Organização do código em camadas e uso de injeção de dependência.")
add_bullet("Uso de HttpClient com IHttpClientFactory para o serviço externo.")
add_bullet("Histórico de commits com mensagens claras.")
add_bullet("Testes automatizados são opcionais e valorizados.")

PASTA = Path(__file__).resolve().parent
NOME = "Teste_Escrito_Dev_FullStack_NET_React_Resolvido"
caminho_docx = PASTA / f"{NOME}.docx"
caminho_pdf = PASTA / f"{NOME}.pdf"

doc.save(caminho_docx)
print(f"Arquivo gerado: {caminho_docx.name}")

soffice = shutil.which("soffice") or shutil.which("libreoffice")
if soffice is None:
    print("PDF não gerado: instale o LibreOffice com 'sudo apt install libreoffice-writer'.")
else:
    caminho_pdf.unlink(missing_ok=True)
    resultado = subprocess.run(
        [soffice, "--headless", "--convert-to", "pdf", "--outdir", str(PASTA), str(caminho_docx)],
        capture_output=True,
        text=True,
    )
    if caminho_pdf.exists():
        print(f"Arquivo gerado: {caminho_pdf.name}")
    else:
        print("Falha ao gerar o PDF. Feche o LibreOffice, se estiver aberto, e tente de novo.")
        print(resultado.stderr or resultado.stdout)
