"""
Cabeçalho "HAVAN labs" para documentos .docx gerados com python-docx.

Uso no seu script:

    from cabecalho_havan import adicionar_cabecalho

    doc = Document()
    adicionar_cabecalho(doc)            # aplica em todas as seções
    ... (resto do seu documento) ...
    doc.save("prova.docx")

Requer: pip install python-docx
O arquivo havan-labs-logo.png deve ficar na mesma pasta deste módulo
(ou informe outro caminho em `caminho_logo`).
"""

from pathlib import Path

from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

AZUL = RGBColor(0x29, 0x3C, 0x7F)
CINZA = RGBColor(0x7F, 0x7F, 0x7F)
LOGO_PADRAO = Path(__file__).with_name("havan-labs-logo.png")


def adicionar_cabecalho(
    doc,
    titulo="Área de negócios Logística - CDH",
    subtitulo="Teste Técnico - Desenvolvedor(a) Full Stack Pleno (.NET e React)",
    caminho_logo=LOGO_PADRAO,
    largura_logo=Cm(3.6),
):
    """Adiciona o cabeçalho (logo à esquerda, textos à direita e linha azul) em todas as seções."""
    for secao in doc.sections:
        cabecalho = secao.header
        cabecalho.is_linked_to_previous = False

        # Remove o parágrafo vazio que todo cabeçalho novo já traz.
        for p in list(cabecalho.paragraphs):
            if not p.text.strip():
                p._element.getparent().remove(p._element)

        largura_util = secao.page_width - secao.left_margin - secao.right_margin
        largura_esq = Cm(4.5)

        tabela = cabecalho.add_table(rows=1, cols=2, width=largura_util)
        tabela.alignment = WD_TABLE_ALIGNMENT.CENTER
        tabela.autofit = False
        _sem_bordas(tabela)

        # A largura precisa ir na grade da tabela E em cada célula (Word e LibreOffice leem lugares diferentes).
        tabela.columns[0].width = largura_esq
        tabela.columns[1].width = largura_util - largura_esq
        cel_logo, cel_texto = tabela.rows[0].cells
        cel_logo.width = largura_esq
        cel_texto.width = largura_util - largura_esq
        _sem_recuo(tabela)
        cel_logo.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.BOTTOM
        cel_texto.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.BOTTOM

        # Logo
        p_logo = cel_logo.paragraphs[0]
        _sem_espaco(p_logo)
        p_logo.add_run().add_picture(str(caminho_logo), width=largura_logo)

        # Título (azul, negrito)
        p_titulo = cel_texto.paragraphs[0]
        p_titulo.alignment = WD_ALIGN_PARAGRAPH.RIGHT
        _sem_espaco(p_titulo)
        r = p_titulo.add_run(titulo)
        _fonte(r, tamanho=12, cor=AZUL, negrito=True)

        # Subtítulo (cinza)
        p_sub = cel_texto.add_paragraph()
        p_sub.alignment = WD_ALIGN_PARAGRAPH.RIGHT
        _sem_espaco(p_sub)
        r = p_sub.add_run(subtitulo)
        _fonte(r, tamanho=9, cor=CINZA)

        # Linha azul abaixo de tudo (borda inferior de um parágrafo, não uma tabela).
        p_linha = cabecalho.add_paragraph()
        _sem_espaco(p_linha)
        p_linha.paragraph_format.space_after = Pt(6)
        _fonte(p_linha.add_run(), tamanho=2)
        _borda_inferior(p_linha, cor="293C7F", espessura_oitavos_pt=8)


# ---------- auxiliares ----------

def _fonte(run, tamanho, cor=None, negrito=False):
    run.font.name = "Calibri"
    run.font.size = Pt(tamanho)
    run.font.bold = negrito
    if cor is not None:
        run.font.color.rgb = cor


def _sem_espaco(paragrafo):
    fmt = paragrafo.paragraph_format
    fmt.space_before = Pt(0)
    fmt.space_after = Pt(0)


def _borda_inferior(paragrafo, cor, espessura_oitavos_pt):
    pPr = paragrafo._p.get_or_add_pPr()
    pBdr = OxmlElement("w:pBdr")
    bottom = OxmlElement("w:bottom")
    bottom.set(qn("w:val"), "single")
    bottom.set(qn("w:sz"), str(espessura_oitavos_pt))
    bottom.set(qn("w:space"), "1")
    bottom.set(qn("w:color"), cor)
    pBdr.append(bottom)
    pPr.append(pBdr)


def _sem_recuo(tabela):
    """Zera as margens laterais das células, para o logo e o texto encostarem nas margens da página."""
    tblPr = tabela._tbl.tblPr
    margens = OxmlElement("w:tblCellMar")
    for lado in ("left", "right"):
        el = OxmlElement(f"w:{lado}")
        el.set(qn("w:w"), "0")
        el.set(qn("w:type"), "dxa")
        margens.append(el)
    tblPr.append(margens)


def _sem_bordas(tabela):
    tblPr = tabela._tbl.tblPr
    bordas = OxmlElement("w:tblBorders")
    for lado in ("top", "left", "bottom", "right", "insideH", "insideV"):
        el = OxmlElement(f"w:{lado}")
        el.set(qn("w:val"), "nil")
        bordas.append(el)
    tblPr.append(bordas)


if __name__ == "__main__":
    # Demonstração: python3 cabecalho_havan.py  -> gera exemplo-cabecalho.docx
    from docx import Document

    doc = Document()
    adicionar_cabecalho(doc)
    doc.add_heading("Parte 1", level=1)
    doc.add_paragraph("Texto de exemplo do documento.")
    doc.save("exemplo-cabecalho.docx")
    print("Gerado: exemplo-cabecalho.docx")
