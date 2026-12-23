#!/usr/bin/env python3
"""Converte a saída do `lista-pecas` (BalanceSim) na tabela em Markdown de docs/analise-pecas.

Uso: tsv2md.py entrada.tsv saida.md fwd|rwd NomeCurto carburado(0|1)

  fwd|rwd     tração do carro (muda os textos de cardã, conversor, barras e pneus da frente)
  NomeCurto   como o carro aparece nos textos ("Astrinha", "Opalão")
  carburado   1 se o carro sai carburado de fábrica (CarData.carbureted)

Exemplo, de dentro de Tools/BalanceSim:
  dotnet run -c Release --no-build -- lista-pecas opalao_4100 lista_opala.tsv
  python3 tsv2md.py lista_opala.tsv ../../docs/analise-pecas/tabela_opalao_4100.md rwd Opalão 1

Os comentários de cada componente ficam em comment(); os números saem todos do .tsv.
"""
import sys

src, dst, drive, short, carb = sys.argv[1], sys.argv[2], sys.argv[3], sys.argv[4], sys.argv[5] == "1"
fwd = drive == "fwd"
rows = [l.rstrip("\n").split("\t") for l in open(src, encoding="utf-8") if l.strip()]

MINUS = "\u2212"


def num(text):
    return float(text.replace(MINUS, "-").replace("+", "").replace(",", "."))


def signed(value, decimals):
    if decimals == 0:
        body = str(int(round(abs(value))))
    else:
        body = ("%." + str(decimals) + "f") % abs(value)
        body = body.replace(".", ",")
    return (MINUS if value < 0 else "+") + body


NITRO = {"nitro_seco_75": 75, "nitro_molhado_150": 150, "nitro_placa_250": 250, "nitro_fogger_400": 400}


def cell(text, part_id=""):
    if text == "montada":
        return "na base"
    if text.startswith("não monta"):
        return "não monta"
    head = text.split(" | ")[0]
    tokens = head.split(" · ")
    cv = int(round(num(tokens[0].split()[0])))
    seconds = num(tokens[2].split()[0])
    risk = [t for t in tokens[3:] if t.startswith("risco")]
    out = []
    if part_id in NITRO:
        out.append("jato de %d cv" % NITRO[part_id])
    elif cv == 0:
        out.append("0 cv")
    else:
        out.append("**" + signed(cv, 0) + " cv**")
    if round(abs(seconds), 2) >= 0.01:
        out.append(signed(seconds, 2) + " s")
    out.extend(risk)
    return " · ".join(out)


def price(text):
    value = int(text) if text else 0
    return "fábrica" if value == 0 else "R$ " + format(value, ",").replace(",", ".")


def hold(text):
    return text.replace(", ", " · ")


def first(slot_rows, part_id):
    for r in slot_rows:
        if r[2] == part_id:
            return r
    return None


def lost_cv(slot_rows, part_id):
    """cv que a peça (a original) tira do Turbo de Rua."""
    r = first(slot_rows, part_id)
    if r is None or not r[7] or r[7] == "montada" or r[7].startswith("não"):
        return None
    return -int(round(num(r[7].split(" · ")[0].split()[0])))


def lost_sec(slot_rows, part_id):
    r = first(slot_rows, part_id)
    if r is None or not r[7] or r[7] == "montada" or r[7].startswith("não"):
        return None
    return num(r[7].split(" · ")[2].split()[0])


def comment(label, slot_rows):
    if label == "Pistões":
        return "Não dão cv: aumentam o torque, a pressão e o giro que o motor aguenta."
    if label == "Bielas":
        return "Não dão cv: aumentam o torque e o giro que o motor aguenta."
    if label == "Virabrequim":
        return "Não dá cv: aumenta o torque e o giro que o motor aguenta. O nitretado é o degrau barato antes do forjado."
    if label == "Bloco":
        return ("Não dá cv: aumenta o torque e a pressão que o motor aguenta. O cintado só sobe o torque; a pressão "
                "segura é a do original.")
    if label == "Volante do motor":
        return "Não dá cv: o motor sobe de giro mais rápido."
    if label == "Lubrificação":
        return ("Cárter e bomba de óleo num componente só. Segura o óleo no pescador na largada; as bombas externas "
                "com estágios de retorno fazem vácuo no cárter (rendem um pouco) e liberam giro.")
    if label == "Cabeçote":
        return "Dá cv; o billet também segura mais pressão."
    if label == "Comando":
        return "Só sobe a faixa de potência até onde cabeçote, admissão e escape respiram."
    if label == "Molas e válvulas":
        return "Não dão cv: liberam giro para o comando bravo."
    if label == "Junta e prisioneiros":
        return "Não dá cv: segura mais pressão de turbo."
    if label == "Módulo de injeção":
        text = ("A programável sai com o mapa padrão (no máximo 80% do acertado): perde cv até acertarem o mapa. "
                "Acertada, libera pressão, ponto, two-step e combustível forte.")
        if carb:
            text += (" No " + short + ", carburado de fábrica, a programável só monta depois da Conversão para Injeção "
                     "(o 2-step e o controlador de pressão funcionam no carburador).")
        return text
    if label == "Bicos":
        cv = lost_cv(slot_rows, "bicos_originais")
        text = "Não dão cv: só tiram quando falta combustível"
        text += " (no Turbo de Rua, os originais tiram %d cv)." % cv if cv else "."
        if carb:
            text += " No carburado, só depois da Conversão para Injeção: antes dela quem dá o combustível é o carburador."
        return text
    if label == "Bomba de combustível":
        cv = lost_cv(slot_rows, "bomba_original")
        text = "Não dá cv: só tira quando falta vazão"
        return text + (" (no Turbo de Rua, a original tira %d cv)." % cv if cv else ".")
    if label == "Ignição":
        cv = lost_cv(slot_rows, "ignicao_original")
        text = "Não dá cv: a original falha acima de 1 bar"
        return text + (" (no Turbo de Rua, voltar a ela tira %d cv)." % cv if cv else ".")
    if label == "Nitro":
        return "O dinamômetro mede sem nitro: o ganho é o jato do kit enquanto está aberto (75, 150, 250 ou 400 cv)."
    if label == "Água-metanol":
        return "Só rende com turbo: esfria a mistura e deixa mais ponto sem detonar."
    if label == "Coletor e borboleta":
        if carb:
            return ("No " + short + ", carburado de fábrica, a admissão é o carburador (o filtro serve no de fábrica). "
                    "A Conversão para Injeção libera os bicos, a programável e as admissões de injeção: na coluna "
                    "Original elas aparecem como \"não monta\"; no Turbo de Rua, já convertido, são os carburadores que "
                    "não montam junto com a injeção.")
        return "Cinco degraus de injeção. Os carburadores e a conversão só aparecem no carro carburado de fábrica."
    if label == "Coletor de escape":
        return ("O do aspirado (4×2×1, 4×1 de inox) não rende com turbina, que traz o coletor dela; o da turbina "
                "(reforçado, tubular) só rende com ela e a faz encher antes.")
    if label == "Escapamento":
        return "Com o coletor, o escape completo chega a uns +6,5%. O aberto é barato, mas perde em baixa."
    if label == "Turbina":
        r = first(slot_rows, "turbina_pequena")
        cv = int(round(num(r[6].split(" · ")[0].split()[0]))) if r else 0
        return ("No original, sem módulo para regular, toda turbina fica na pressão da mola (+%d cv). No Turbo de Rua "
                "a pressão é a do acerto dele, por isso as grandes enchem tarde e perdem." % cv)
    if label == "Wastegate":
        return "Não dá cv: segura a pressão estável na turbina grande."
    if label == "Intercooler":
        return "Só rende com turbo: ar mais frio e denso (ar-ar 55% e 65%, ar-água 78%, gelo 92%)."
    if label == "Blow-off":
        return "Não dá cv: mantém a turbina cheia na troca."
    if label == "Câmbio":
        return "Não dá cv: troca mais rápida e aguenta mais torque. Automáticos só em tração traseira."
    if label == "Conversor de torque":
        if fwd:
            return "Só com câmbio automático (não monta no " + short + ", de tração dianteira)."
        return "Só com câmbio automático."
    if label == "Embreagem":
        sec = lost_sec(slot_rows, "embreagem_original")
        text = "Não dá cv: segura o torque na largada"
        if sec and sec > 0.05:
            text += " (no Turbo de Rua, a original patina e perde %s s)" % ("%.1f" % sec).replace(".", ",")
        return text + ". O bi-disco segura 3,4× sem ser deslizante."
    if label == "Cardã":
        return "Tração dianteira não tem cardã." if fwd else "Não dá cv: aguenta mais torque e gira mais leve."
    if label == "Diferencial e semieixos":
        return "Não dá cv: aguenta mais torque na roda."
    if label == "Suspensão":
        return "Não dá cv: transferência de peso e tração na largada."
    if label == "Amortecedores":
        return "Não dão cv: seguram a transferência de peso (reguláveis no Acerto)."
    if label == "Barras de tração":
        if fwd:
            return "Não dão cv: seguram o motor na largada (o four-link é só de tração traseira e integral)."
        return "Não dão cv: seguram o eixo na largada; o four-link tem anti-squat regulável."
    if label == "Rodas":
        return "Não dão cv: menos peso girando. O beadlock deixa rodar com menos pressão."
    if label == "Pneus":
        return ("Não dão cv: tração. Um composto por degrau; a largura se escolhe na compra, de 10 em 10 mm até a "
                "caixa de roda (o slick vai até 10 polegadas). Aqui cada um está na largura padrão dele.")
    if label == "Pneus da frente":
        return "Só em tração traseira." if fwd else "Não dão cv: menos atrito e menos peso girando."
    if label == "Paraquedas":
        return "Não dá cv: obrigatório acima de certa velocidade nas pistas oficiais."
    if label == "Alívio de peso":
        return "Não dá cv: tira peso (há também o sob medida por painel). Respeita o peso mínimo da categoria."
    if label == "Gaiola":
        return "Não dá cv: pesa, mas é obrigatória nas pistas oficiais conforme o tempo do carro."
    if label == "Lastro e bateria":
        return "Não dá cv: põe peso no eixo de tração."
    return ""


out = []
base = rows[0]
out.append("**Bases:** original %s · Turbo de Rua %s (402 m no Velopark)." % (base[1], base[2]))
out.append("")

parts = [r for r in rows[1:] if r[0] not in ("Combustível", "Potencial")]
group = None
i = 0
while i < len(parts):
    g, label = parts[i][0], parts[i][1]
    slot_rows = []
    while i < len(parts) and parts[i][0] == g and parts[i][1] == label:
        slot_rows.append(parts[i])
        i += 1
    if g != group:
        out.append("")
        out.append("### " + g)
        out.append("")
        group = g
    text = comment(label, slot_rows)
    out.append("**" + label + "**" + (" — " + text if text else ""))
    out.append("")
    with_hold = any(len(r) > 8 and r[8] for r in slot_rows)
    if with_hold:
        out.append("| Peça | Preço | Original | Turbo de Rua | Limite do motor com ela |")
        out.append("|---|---|---|---|---|")
    else:
        out.append("| Peça | Preço | Original | Turbo de Rua |")
        out.append("|---|---|---|---|")
    for r in slot_rows:
        name = r[3] + (" (billet)" if r[5] == "billet" else "")
        line = "| %s | %s | %s | %s |" % (name, price(r[4]), cell(r[6], r[2]), cell(r[7], r[2]))
        if with_hold:
            line += " %s |" % hold(r[8] if len(r) > 8 else "")
        out.append(line)
    out.append("")

FUELS = {"GasolinaPremium": "Gasolina premium", "Etanol": "Etanol", "Metanol": "Metanol", "Nitrometano": "Nitrometano"}
out.append("### Combustível")
out.append("")
out.append("| Combustível | Original | Turbo de Rua |")
out.append("|---|---|---|")
for r in rows:
    if r[0] != "Combustível":
        continue
    na = cell(r[6])
    tr = cell(r[7])
    out.append("| %s | %s | %s |" % (FUELS.get(r[2], r[2]), na, tr))
out.append("")

out.append("### Até onde cada turbina leva (motor no topo, metanol, máximo de combustível; o motor segura 5,5 bar)")
out.append("")
out.append("| Turbina | Pressão | Potência | Torque |")
out.append("|---|---|---|---|")
for r in rows:
    if r[0] != "Potencial":
        continue
    if len(r) < 5:
        out.append("| %s | não monta | | |" % r[1])
        continue
    pressure = " ".join(r[2].split()[:2])
    torque = " ".join(r[4].split()[:2])
    out.append("| %s | %s | %s | %s |" % (r[1], pressure, r[3], torque))

open(dst, "w", encoding="utf-8").write("\n".join(out).rstrip() + "\n")
print("ok", dst)
