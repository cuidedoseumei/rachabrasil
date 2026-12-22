#!/usr/bin/env python3
"""Refaz o acervo de docs/divulgacao/midia inteiro ou por partes.

    python3 Tools/MidiaStudio/acervo.py [--kit PASTA] [--saida PASTA] [carros] [cenarios] [composicoes] [videos]
"""
import argparse, csv, json, os, shutil, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor

from PIL import Image

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "../.."))
H, V, Q = (1920, 1080), (1080, 1920), (1080, 1080)
NOME = {H: "1920x1080", V: "1080x1920", Q: "1080x1080"}
PISTAS = ["velopark", "curitiba_aic", "interlagos", "ecpa_piracicaba", "londrina", "reta_011", "aeroporto_abandonado"]
POSTOS = ["posto_noite", "posto_fimdetarde", "posto_dia"]
# Liberados depois, com a troca de apelido. Ficam no fim da fila para os outros não mudarem de pista de fundo.
DEPOIS = ["dodjao_charger", "voyageira_gl", "kadettao_gsi", "civiczao_vti", "golfao_gti", "civiczao_si", "dusterzao_4x4", "upzinho_tsi",
          "virtusao_tsi", "corcelao_gt", "passatao_ts", "landauzao_v8", "corcelao_dois_gt", "ogginho_css", "passatao_gts", "escortao_xr3",
          "opalao_diplomata", "paratizona_gls", "pointerzao_gti", "paliozinho_16v", "paratizona_gti"]
# (arquivo, pedido): todos no estilo B, escolhido pelo dono para os vídeos.
VIDEOS = [
    ("largada_golzera-x-mavericao", dict(car="golzera_quadrado_ap", rival="mavericao_v8", cena="velopark")),
    ("largada_fusqueta-x-chevettao", dict(car="fusqueta_1600", rival="chevettao_tubarao", cena="londrina")),
    ("largada-noturna_calibrao-x-monzao", dict(car="calibrao_16v", rival="monzao_sr", cena="aeroporto_abandonado")),
    ("desfile_classicos", dict(roteiro="desfile", cena="interlagos", carros=["fusqueta_1600", "chevettao_tubarao", "brasilinha_1600", "puminha_gte", "opalao_4100"])),
    ("desfile_anos-80-e-90", dict(roteiro="desfile", cena="velopark", carros=["uninho_turbo", "monzao_sr", "golzera_quadrado_ap", "corsinha_gsi", "calibrao_16v"])),
    ("posto_noite", dict(roteiro="posto", cena="posto_noite")),
    ("posto_fim-de-tarde", dict(roteiro="posto", cena="posto_fimdetarde")),
]


def enxuga(arq):
    Image.open(arq).convert("RGB").save(arq, optimize=True)


def pedidos(partes, carros):
    lista = []
    if "cenarios" in partes:
        for cena, pontos in [(p, ["largada", "meio", "chegada"]) for p in PISTAS] + [(p, ["geral", "loja", "totem", "oleo", "vaga"]) for p in POSTOS]:
            for ponto in pontos:
                for w, h in (H, V):
                    if ponto == "geral" and h > w:
                        continue  # na vertical, o geral é igual à vaga com o carro
                    lista.append(dict(tipo="imagem", arquivo=f"cenarios/{cena}_{ponto}_{NOME[(w, h)]}.png", cena=cena, ponto=ponto, W=w, H=h))
    if "composicoes" in partes:
        livres = [x for x in carros if x["divulgacao"] == "livre"]
        for i, c in enumerate(sorted(livres, key=lambda x: x["id"] in DEPOIS)):
            for w, h in (H, V, Q):
                lista.append(dict(tipo="imagem", arquivo=f"composicoes/{c['id']}_{NOME[(w, h)]}.jpg", estilo="C", car=c["id"], cena=PISTAS[i % 5], W=w, H=h))
    if "videos" in partes:
        for nome, p in VIDEOS:
            for w, h in (H, V):
                lista.append(dict(p, tipo="video", arquivo=f"videos/{nome}_{NOME[(w, h)]}.mp4", estilo="B", crf=26, W=w, H=h))
    return lista


def main():
    a = argparse.ArgumentParser()
    a.add_argument("--kit"), a.add_argument("--saida", default=os.path.join(RAIZ, "docs/divulgacao/midia"))
    a.add_argument("--so", help="só os arquivos cujo nome contém este texto")
    a.add_argument("--em", help="vídeos: só estes instantes, em segundos (ex.: 1,4.5), para conferir")
    a.add_argument("partes", nargs="*")
    a = a.parse_args()
    partes = a.partes or ["carros", "cenarios", "composicoes", "videos"]
    kit = a.kit or tempfile.mkdtemp(prefix="midia-kit-")
    if not os.path.exists(os.path.join(kit, "carros.json")):
        subprocess.run(["dotnet", "run", "-c", "Release", "--project", os.path.join(RAIZ, "Tools/MidiaStudio"), "--", kit], check=True)
    carros = json.load(open(os.path.join(kit, "carros.json")))
    if "carros" in partes:
        pasta = os.path.join(a.saida, "carros")
        os.makedirs(pasta, exist_ok=True)
        campos = ["id", "nome", "ano", "nomeComAno", "divulgacao", "motivo", "arquivo", "largura", "altura", "comprimentoM", "alturaM"]
        linhas = []
        for c in carros:
            shutil.copy(os.path.join(kit, "recortes", c["id"] + ".png"), pasta)
            linhas.append(dict({k: c[k] for k in campos if k in c}, arquivo=c["id"] + ".png", largura=c["recorte"][0], altura=c["recorte"][1]))
        json.dump(linhas, open(os.path.join(pasta, "carros.json"), "w"), ensure_ascii=False, indent=2)
        with open(os.path.join(pasta, "carros.csv"), "w", newline="", encoding="utf-8-sig") as f:
            w = csv.DictWriter(f, campos, delimiter=";")
            w.writeheader(), w.writerows(linhas)
    lista = [p for p in pedidos(partes, carros) if not a.so or a.so in p["arquivo"]]
    if a.em:
        for p in lista:
            p["em"] = [float(x) for x in a.em.split(",")]
    if lista:
        arq = os.path.join(kit, f"pedidos-{os.getpid()}.json")
        json.dump(lista, open(arq, "w"))
        r = subprocess.run(["node", os.path.join(RAIZ, "Tools/MidiaStudio/gerar.mjs"), kit, a.saida, arq])
        if r.returncode:
            sys.exit(r.returncode)
        # PNG do navegador comprime mal: regrava sem perda, com cerca de metade do tamanho.
        with ThreadPoolExecutor(3) as ex:
            list(ex.map(enxuga, [os.path.join(a.saida, p["arquivo"]) for p in lista if p["arquivo"].endswith(".png")]))


main()
