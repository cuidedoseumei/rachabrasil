using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Selo de estágio da peça, igual para a loja inteira: diz em que nível de preparação ela entra,
    /// seja qual for o componente. O <see cref="PartData.tier"/> continua sendo a ordem dentro do componente.
    /// </summary>
    public enum PartStage
    {
        /// <summary>Peça de fábrica (ou "sem"): não tem selo.</summary>
        Original = 0,
        /// <summary>Aspirado leve: o primeiro passo, barato.</summary>
        Rua = 1,
        /// <summary>Aspirado forte ou turbo de rua (pressão baixa, turbina de bucha).</summary>
        Forte = 2,
        /// <summary>Turbo forte de radial.</summary>
        Pista = 3,
        /// <summary>Turbo de pista: miolo de competição, turbina grande, drag radial ou slick.</summary>
        Competicao = 4,
        /// <summary>O topo: bólido, billet e o que só se vê na Livre.</summary>
        Pro = 5
    }

    /// <summary>
    /// Tabela do selo de estágio e da linha "Precisa de" de cada peça. Fica fora do catálogo de propósito:
    /// a peça é achada pelo ID (a sob medida e o pneu em outra largura, pela peça de onde saíram). Peça que
    /// não está na tabela (as que entrarem depois) recebe o selo pela regra de reserva, pelo <c>tier</c>.
    /// </summary>
    public static class PartStages
    {
        /// <summary>Os cinco selos, do primeiro ao último (sem o original).</summary>
        public static readonly PartStage[] Shop =
            { PartStage.Rua, PartStage.Forte, PartStage.Pista, PartStage.Competicao, PartStage.Pro };

        private const PartStage R = PartStage.Rua, F = PartStage.Forte, P = PartStage.Pista,
            C = PartStage.Competicao, X = PartStage.Pro;

        /// <summary>Selo por ID. As peças originais (tier 0, preço 0) não precisam estar aqui.</summary>
        private static readonly Dictionary<string, PartStage> Table = new Dictionary<string, PartStage>
        {
            // ---- Motor
            { "pistoes_hipereuteticos", R }, { "pistoes_forjados", F }, { "pistoes_forjados_competicao", C },
            { "pistoes_forjados_pro", X },
            { "bielas_forjadas_i", F }, { "bielas_forjadas_h", C }, { "bielas_billet", X },
            { "virabrequim_nitretado", P }, { "virabrequim_forjado", C }, { "virabrequim_billet", X },
            { "bloco_cinta", P }, { "bloco_encamisado", C }, { "bloco_competicao", X }, { "bloco_billet", X },
            { "junta_mls", F }, { "junta_mls_prisioneiros", C }, { "junta_oring", X },
            // ---- Cabeçote e comando
            { "cabecote_polido", R }, { "cabecote_valvulas_maiores", F }, { "cabecote_cnc", C }, { "cabecote_billet", X },
            { "comando_260", R }, { "comando_272", R }, { "comando_284", F }, { "comando_296", C },
            { "comando_310_roletado", X },
            { "molas_reforcadas", R }, { "molas_duplas", F }, { "molas_titanio", C },
            // ---- Lubrificação e acessórios
            { "carter_defletor", R }, { "carter_arrancada", F }, { "lubrificacao_externa", P }, { "carter_seco", C },
            { "carter_seco_5", X },
            { "polias_aliviadas", R }, { "polias_sem_acessorios", F }, { "polias_bomba_eletrica", P },
            { "volante_aliviado", R }, { "volante_aco_leve", F }, { "volante_aluminio", P },
            // ---- Alimentação e ignição
            { "modulo_corte_2step", R }, { "modulo_corte_pressao", F }, { "modulo_ft300", F }, { "modulo_ft600", P },
            { "bicos_42", R }, { "bicos_60", F }, { "bicos_80", F }, { "bicos_120", P }, { "bicos_160", P },
            { "bicos_225", C }, { "bicos_duplos_200", C }, { "bicos_duplos_350", X }, { "bicos_nitro", X },
            { "bomba_alta", F }, { "bomba_450", F }, { "bomba_dupla", P }, { "bomba_mecanica", C }, { "bomba_mecanica_nitro", X },
            { "ignicao_velas_cabos", R }, { "ignicao_bobinas_individuais", P }, { "ignicao_capacitiva", C },
            // ---- Admissão e escape
            // Carburado e injetado são duas escadas no mesmo componente (o carro carburado só vê a primeira até a
            // conversão): os carburadores vêm antes no tier, mas o selo segue o nível de preparação de cada uma.
            { "admissao_filtro", R },
            { "carburador_corpo_duplo", R }, { "carburador_trio_40", F }, { "carburador_quadrijet", F },
            { "conversao_injecao", R }, { "admissao_borboleta_maior", R }, { "admissao_coletor_alta", F },
            { "admissao_coletor_alta_borboleta", F }, { "admissao_itb", P },
            { "coletor_4x2x1", R }, { "coletor_4x1_inox", F }, { "coletor_turbo_reforcado", F }, { "coletor_turbo_tubular", P },
            { "escape_2_5", R }, { "escape_3", F }, { "escape_aberto", F }, { "escape_dimensionado_3", P },
            // ---- Turbo
            { "turbina_pequena", F }, { "turbina_048", F }, { "turbina_media", F },
            { "turbina_047_roletada", P }, { "turbina_057", P }, { "turbina_054_roletada", P },
            { "turbina_060_bucha", C }, { "turbina_063_roletada", C }, { "turbina_068_bucha", C },
            { "turbina_grande_roletada", X }, { "turbina_078_bucha", X }, { "turbina_082_roletada", X },
            { "turbina_096_roletada", X }, { "biturbo_082_roletado", X },
            { "wastegate_38", F }, { "wastegate_44", P }, { "wastegate_60", C },
            { "intercooler_ar_ar", F }, { "intercooler_ar_ar_grande", P }, { "intercooler_ar_agua", P }, { "intercooler_gelo", C },
            { "blowoff_simples", F }, { "blowoff_dupla", P }, { "blowoff_eletronica", C },
            // ---- Nitro e água-metanol
            { "nitro_seco_75", P }, { "nitro_molhado_150", C }, { "nitro_placa_250", X }, { "nitro_fogger_400", X },
            { "agua_metanol_simples", F }, { "agua_metanol_progressivo", P }, { "agua_metanol_competicao", C },
            // ---- Transmissão
            { "cambio_forjado", F }, { "cambio_dentes_retos", P }, { "cambio_pauerglaide", P },
            { "cambio_turbo_hidra", P }, { "cambio_powershift", C }, { "cambio_sequencial", X },
            { "cambio_pro_mod", X }, { "cambio_pauerglaide_pro", X },
            { "conversor_3500", F }, { "conversor_4500", P }, { "conversor_5500", C }, { "conversor_6500", X },
            { "embreagem_reforcada", R }, { "embreagem_ceramica", F }, { "embreagem_bidisco", P }, { "embreagem_multidisco", P },
            { "embreagem_multidisco_pro", X },
            { "cardan_reforcado", F }, { "cardan_aluminio", P }, { "cardan_carbono", X },
            { "diferencial_reforcado", F }, { "diferencial_autoblocante", P }, { "diferencial_blocado", C }, { "diferencial_pro_mod", X },
            // ---- Suspensão e pneus
            { "suspensao_molas_esportivas", R }, { "suspensao_rosca", R }, { "suspensao_rosca_arrancada", P },
            { "suspensao_drag", C },
            { "amortecedores_esportivos", R }, { "amortecedores_arrancada", P }, { "amortecedores_duplo", C },
            { "barras_tracao", F }, { "four_link", P }, { "four_link_competicao", C },
            { "rodas_liga_leve", F }, { "rodas_forjadas", P }, { "rodas_beadlock", C },
            { "pneu_esportivo", R }, { "pneu_radial", R }, { "pneu_radial_largo", F }, { "pneu_drag_radial", P },
            { "pneu_slick_estreito", C }, { "pneu_slick", C }, { "pneu_slick_pro", X },
            { "pneu_dianteiro_estreito", P }, { "pneu_dianteiro_competicao", C },
            // ---- Carroceria e segurança
            { "alivio_estagio1", R }, { "alivio_estagio2", P }, { "alivio_estagio3", C },
            { "bateria_traseira", R }, { "lastro_25", F }, { "lastro_50", P }, { "lastro_100", C },
            { "santo_antonio", F }, { "gaiola_6_pontos", P }, { "gaiola_completa_aco", C },
            { "gaiola_completa_cromo", X },
            { "paraquedas_arrancada", P }
        };

        /// <summary>IDs que a tabela conhece (para os testes conferirem com o catálogo).</summary>
        public static IEnumerable<string> TableIds
        {
            get { return Table.Keys; }
        }

        /// <summary>A peça está na tabela (e não no selo de reserva)?</summary>
        public static bool InTable(PartData part)
        {
            return part != null && Table.ContainsKey(part.BasePart.id);
        }

        /// <summary>
        /// Selo da peça: o do campo <see cref="PartData.stage"/>, se alguém preencheu; senão o da tabela;
        /// senão o de reserva (<see cref="ByTier"/>). A sob medida e o pneu em outra largura levam o da peça de onde saíram.
        /// </summary>
        public static PartStage Of(PartData part)
        {
            if (part == null) return PartStage.Original;
            if (part.stage != PartStage.Original) return part.stage;
            PartData basePart = part.BasePart;
            if (basePart != part && basePart.stage != PartStage.Original) return basePart.stage;
            PartStage stage;
            if (Table.TryGetValue(basePart.id, out stage)) return stage;
            return ByTier(basePart);
        }

        /// <summary>
        /// Regra de reserva, para peça fora da tabela: a de fábrica não tem selo; billet é Pro; o resto vai
        /// pelo nível dentro do componente (1 = Rua ... 5 ou mais = Pro).
        /// </summary>
        public static PartStage ByTier(PartData part)
        {
            if (part == null || part.tier <= 0 || part.basePriceBRL <= 0) return PartStage.Original;
            if (part.isBillet) return PartStage.Pro;
            return (PartStage)Mathf.Clamp(part.tier, (int)PartStage.Rua, (int)PartStage.Pro);
        }

        public static string ToLabel(this PartStage stage)
        {
            switch (stage)
            {
                case PartStage.Rua: return "Rua";
                case PartStage.Forte: return "Forte";
                case PartStage.Pista: return "Pista";
                case PartStage.Competicao: return "Competição";
                case PartStage.Pro: return "Pro";
                default: return "Original";
            }
        }

        // =====================================================================
        //  "PRECISA DE": peças que só rendem em conjunto
        // =====================================================================

        /// <summary>
        /// O que a peça precisa para render (a linha "Precisa de" da loja), ou null. Vai pelos números da peça,
        /// então vale também para as que entrarem depois.
        /// </summary>
        public static string Needs(PartData part)
        {
            if (part == null) return null;
            PartData p = part.BasePart;
            if (p.tier <= 0 && p.basePriceBRL <= 0) return null;
            var needs = new List<string>();
            switch (p.slot)
            {
                case PartSlot.Turbina:
                    if (p.isFactoryMatchedTurbo) break;
                    needs.Add("módulo com controle de pressão (sem ele a turbina fica na pressão da mola)");
                    needs.Add("bicos e bomba maiores, junta de aço e pistões forjados (passa de 0,5 bar)");
                    needs.Add("acima de 1 bar, ignição, embreagem e pneu melhores");
                    break;
                case PartSlot.Wastegate:
                case PartSlot.Intercooler:
                case PartSlot.BlowOff:
                    needs.Add("turbina");
                    break;
                case PartSlot.AguaMetanol:
                    needs.Add("turbina (ela segura a detonação de cada bar de pressão)");
                    break;
                case PartSlot.Comando:
                    if (p.camDurationDeg >= 284f)
                        needs.Add("molas melhores que as de fábrica (para o giro) e, com o corte bem acima do original, " +
                                  "bomba de óleo de alto volume");
                    break;
                case PartSlot.Cambio:
                    if (p.isAutomatic) needs.Add("conversor de estol mais alto (o de fábrica estola baixo para arrancada)");
                    break;
                case PartSlot.Conversor:
                    needs.Add("câmbio automático");
                    break;
                case PartSlot.Nitro:
                    if (p.nitroShotCv > 0f && !p.nitroWet)
                        needs.Add("bicos com vazão sobrando (no nitro seco o combustível a mais vem dos bicos)");
                    break;
                case PartSlot.Pneus:
                    if (p.tireType == TireType.Slick) needs.Add("burnout mais longo e calibragem baixa");
                    break;
                case PartSlot.Bicos:
                case PartSlot.Bomba:
                    if (p.id.Contains("nitro"))
                        needs.Add("injeção programável acertada e a outra peça de nitrometano (bicos ou bomba)");
                    break;
            }

            // As peças do topo: o piso de torque e o de pressão só valem quando as quatro estão montadas.
            if (p.torqueFloorKgfmAtOneLiter > 0f)
                needs.Add("as quatro do topo no miolo (pistões Pro e bielas, virabrequim e bloco billet): o torque do topo só vale com todas");
            if (p.boostFloorBar > 0f)
                needs.Add("as quatro do topo na pressão (junta com o-ring, pistões Pro, bloco e cabeçote billet): " +
                          "a pressão do topo só vale com todas");

            if (needs.Count == 0) return null;
            string text = string.Join("; ", needs.ToArray());
            return char.ToUpperInvariant(text[0]) + text.Substring(1) + ".";
        }
    }
}
